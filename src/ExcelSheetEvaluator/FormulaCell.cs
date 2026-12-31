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

    // Filled in when the formula is parsed
    private readonly List<Cell> operands = new List<Cell>();
    private string operatorSymbol = "";

    public FormulaCell(List<List<Cell>> sheetTable, string formula_)
    {
        Type = CellType.FORMULA;
        sheetTableReference = sheetTable;
        formula = formula_;
    }

    // Uses a stack instead of recursion, because a long chain of formulas
    // might be causing a stack overflow in the tests?
    public override int evaluate()
    {
        if (state == EvaluationState.FINISHED)
        {
            return value;
        }

        var waitingCells = new Stack<FormulaCell>();
        waitingCells.Push(this);

        while (waitingCells.Count > 0)
        {
            FormulaCell cell = waitingCells.Peek();
            if (cell.state == EvaluationState.NOT_STARTED)
            {
                cell.state = EvaluationState.IN_PROGRESS;
                cell.ParseFormula();
            }
            if (cell.state == EvaluationState.FINISHED)
            {
                waitingCells.Pop();
                continue;
            }

            FormulaCell? operand = cell.FindUnfinishedOperand();
            if (operand == null)
            {
                cell.CalculateResult();
            }
            else if (operand.state == EvaluationState.NOT_STARTED)
            {
                waitingCells.Push(operand);
            }
            else
            {
                // The operand is already waiting on the stack, so we found a cycle
                MarkCycle(waitingCells, operand);
            }
        }
        return value;
    }

    // The cycle consists of all cells from the top of the stack down to firstCell
    private static void MarkCycle(Stack<FormulaCell> waitingCells, FormulaCell firstCell)
    {
        FormulaCell cell;
        do
        {
            cell = waitingCells.Pop();
            cell.FinishWithError(CellErrors.CYCLE);
        } while (cell != firstCell);
    }

    private void ParseFormula()
    {
        var operandNames = new List<string>();
        var operators = new List<string>();
        var reader = new FormulaTokenReader(new StringReader(formula));
        Token formulaToken;
        while ((formulaToken = reader.Read()).Type != TokenType.END_OF_READER)
        {
            switch (formulaToken.Type)
            {
                case TokenType.OPERAND:
                    operandNames.Add(formulaToken.Content);
                    break;
                case TokenType.OPERATOR:
                    operators.Add(formulaToken.Content);
                    break;
            }
        }

        if (operators.Count == 0)
        {
            FinishWithError(CellErrors.MISSING_OPERATOR);
            return;
        }
        if (operators.Count != 1 || operandNames.Count != 2)
        {
            FinishWithError(CellErrors.INVALID_FORMULA);
            return;
        }

        operatorSymbol = operators[0];
        try
        {
            operands.Add(FindCell(operandNames[0]));
            operands.Add(FindCell(operandNames[1]));
        }
        catch (FormatException)
        {
            FinishWithError(CellErrors.INVALID_FORMULA);
        }
    }

    private Cell FindCell(string operandName)
    {
        CellReference reference = OperandParser.Parse(operandName);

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

    private FormulaCell? FindUnfinishedOperand()
    {
        foreach (Cell operand in operands)
        {
            if (operand is FormulaCell formulaCell && formulaCell.state != EvaluationState.FINISHED)
            {
                return formulaCell;
            }
        }
        return null;
    }

    // Can be called only when both operands are already evaluated
    private void CalculateResult()
    {
        int left = operands[0].evaluate();
        int right = operands[1].evaluate();

        if (operands[0].Error != null || operands[1].Error != null)
        {
            FinishWithError(CellErrors.INVALID_OPERAND);
        }
        else if (operatorSymbol == "/" && right == 0)
        {
            FinishWithError(CellErrors.DIVISION_BY_ZERO);
        }
        else
        {
            value = ApplyOperator(left, right);
            state = EvaluationState.FINISHED;
        }
    }

    private int ApplyOperator(int left, int right)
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

    private void FinishWithError(string error)
    {
        Error = error;
        state = EvaluationState.FINISHED;
    }
}
