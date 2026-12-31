enum EvaluationState
{
    NOT_STARTED,
    IN_PROGRESS,
    FINISHED
}

class FormulaCell : Cell
{
    private readonly List<List<Cell>> sheetTableReference;
    private readonly string formula;

    private EvaluationState state = EvaluationState.NOT_STARTED;
    private int value;

    // The formula that this cell is waiting for, used to go through the cells of a cycle
    private FormulaCell? currentOperand;

    public FormulaCell(List<List<Cell>> sheetTable, string formula_)
    {
        Type = CellType.FORMULA;
        sheetTableReference = sheetTable;
        formula = formula_;
    }

    public override int evaluate()
    {
        if (state == EvaluationState.NOT_STARTED)
        {
            state = EvaluationState.IN_PROGRESS;
            EvaluateFormula();
            state = EvaluationState.FINISHED;
        }
        return value;
    }

    private void EvaluateFormula()
    {
        var operands = new List<string>();
        var operators = new List<string>();
        var reader = new FormulaTokenReader(new StringReader(formula));
        Token formulaToken;
        while ((formulaToken = reader.Read()).Type != TokenType.END_OF_READER)
        {
            switch (formulaToken.Type)
            {
                case TokenType.OPERAND:
                    operands.Add(formulaToken.Content);
                    break;
                case TokenType.OPERATOR:
                    operators.Add(formulaToken.Content);
                    break;
            }
        }

        if (operators.Count == 0)
        {
            Error = CellErrors.MISSING_OPERATOR;
            return;
        }
        if (operators.Count != 1 || operands.Count != 2)
        {
            Error = CellErrors.INVALID_FORMULA;
            return;
        }

        try
        {
            Cell left = FindCell(operands[0]);
            Cell right = FindCell(operands[1]);
            CalculateResult(operators[0], left, right);
        }
        catch (FormatException)
        {
            Error = CellErrors.INVALID_FORMULA;
        }
    }

    private void CalculateResult(string operatorSymbol, Cell left, Cell right)
    {
        int leftValue = EvaluateOperand(left);
        int rightValue = EvaluateOperand(right);

        if (Error == CellErrors.CYCLE)
        {
            return;
        }

        if (left.Error != null || right.Error != null)
        {
            Error = CellErrors.INVALID_OPERAND;
        }
        else if (operatorSymbol == "/" && rightValue == 0)
        {
            Error = CellErrors.DIVISION_BY_ZERO;
        }
        else
        {
            value = ApplyOperator(operatorSymbol, leftValue, rightValue);
        }
    }

    private int EvaluateOperand(Cell operand)
    {
        if (operand is FormulaCell formulaCell)
        {
            currentOperand = formulaCell;
            if (formulaCell.state == EvaluationState.IN_PROGRESS)
            {
                // The operand is waiting for this cell, so we found a cycle
                MarkCycle();
            }
        }
        return operand.evaluate();
    }

    // Goes from operand to operand until it gets back to this cell
    private void MarkCycle()
    {
        FormulaCell? cell = this;
        do
        {
            cell.Error = CellErrors.CYCLE;
            cell = cell.currentOperand;
        } while (cell != null && cell != this);
    }

    private Cell FindCell(string operand)
    {
        CellReference reference = OperandParser.Parse(operand);

        // Cells outside of the table count as empty
        if (!IsInsideTable(reference))
        {
            return new EmptyCell();
        }
        return sheetTableReference[reference.Row][reference.Column];
    }

    private bool IsInsideTable(CellReference reference)
    {
        return reference.Row < sheetTableReference.Count
            && reference.Column < sheetTableReference[reference.Row].Count;
    }

    private static int ApplyOperator(string operatorSymbol, int left, int right)
    {
        switch (operatorSymbol)
        {
            case "+":
                return left + right;
            case "-":
                return left - right;
            case "*":
                return left * right;
            case "/":
                // Dividing as long, because int.MinValue / -1 throws an exception for int
                return (int)((long)left / right);
            default:
                throw new FormatException($"Unknown operator: '{operatorSymbol}'");
        }
    }
}
