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

class FormulaCell(List<List<Cell>> sheetTable, string formula_) : Cell
{
    private readonly List<List<Cell>> sheetTableReference = sheetTable;
    private readonly string formula = formula_;

    public override int evaluate()
    {
        throw new NotImplementedException();
    }
}