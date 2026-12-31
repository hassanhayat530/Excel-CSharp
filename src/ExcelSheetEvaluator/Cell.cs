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

    public FormulaCell(List<List<Cell>> sheetTable, string formula_)
    {
        Type = CellType.FORMULA;
        sheetTableReference = sheetTable;
        formula = formula_;
    }

    public override int evaluate()
    {
        var operandValues = new List<int>();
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
            }
        }

        // TODO: handle TokenType.OPERATOR and combine operandValues into the result
        throw new NotImplementedException();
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