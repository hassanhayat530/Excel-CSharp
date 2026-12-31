using System.Collections;

enum CellType
{
    EMPTY,
    UINT,
    FORMULA
}

abstract class Cell
{
    public CellType Type { get; protected set; }
    public abstract int evaluate();
}

class EmptyCell : Cell
{
    public EmptyCell() => Type = CellType.EMPTY;

    public override int evaluate() => 0;
}

class ValueCell : Cell
{
    private readonly int value;
    public ValueCell(int value_)
    {
        Type = CellType.UINT;
        value = value_;
    }

    public override int evaluate() => value;
}

class FormulaCell : Cell
{
    private readonly List<List<Cell>> sheetTableReference;
    private readonly string formula;

    // Null until the formula is evaluated for the first time
    private int? cachedValue;

    public FormulaCell(List<List<Cell>> sheetTable, string formula_)
    {
        Type = CellType.FORMULA;
        sheetTableReference = sheetTable;
        formula = formula_;
    }

    public override int evaluate()
    {
        if (cachedValue == null)
        {
            cachedValue = EvaluateFormula();
        }
        return cachedValue.Value;
    }

    private int EvaluateFormula()
    {
        var operandValues = new List<int>();
        var operators = new List<string>();
        var reader = new FormulaTokenReader(new StringReader(formula));
        Token formulaToken;
        while ((formulaToken = reader.Read()).Type != TokenType.END_OF_READER)
        {
            var tokenType = formulaToken.Type;
            switch (tokenType)
            {
                case TokenType.OPERAND:
                    operandValues.Add(EvaluateOperand(formulaToken.Content));
                    break;
                case TokenType.OPERATOR:
                    operators.Add(formulaToken.Content);
                    break;
            }
        }

        if (operandValues.Count == 1 && operators.Count == 0)
        {
            return operandValues[0];
        }
        if (operandValues.Count == 2 && operators.Count == 1)
        {
            return ApplyOperator(operators[0], operandValues[0], operandValues[1]);
        }
        throw new FormatException($"Invalid formula: '{formula}'");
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
                return left / right;
            default:
                throw new FormatException($"Unknown operator: '{operatorSymbol}'");
        }
    }

    private int EvaluateOperand(string operand)
    {
        CellReference reference = OperandParser.Parse(operand);

        // Cells outside of the table count as empty, so their value is 0
        if (!IsInsideTable(reference))
        {
            return 0;
        }

        return sheetTableReference[reference.Row][reference.Column].evaluate();
    }

    private bool IsInsideTable(CellReference reference)
    {
        return reference.Row < sheetTableReference.Count
            && reference.Column < sheetTableReference[reference.Row].Count;
    }
}