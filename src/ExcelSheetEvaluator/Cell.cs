enum CellType
{
    EMPTY,
    UINT,
    FORMULA,
    INVALID
}

abstract class Cell
{
    public CellType Type { get; protected set; }

    // Null if the cell has a valid value. Formulas only know their error after evaluate() is called.
    public string? Error { get; protected set; }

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

class InvalidCell : Cell
{
    public InvalidCell()
    {
        Type = CellType.INVALID;
        Error = CellErrors.INVALID_VALUE;
    }

    public override int evaluate() => 0;
}
