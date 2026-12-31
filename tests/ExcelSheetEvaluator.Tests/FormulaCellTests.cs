namespace ExcelSheetEvaluator.Tests;

public class FormulaCellTests
{
    // Counts how many times its value was requested
    private class CountingCell(int value) : Cell
    {
        public int EvaluationCount { get; private set; }

        public override int evaluate()
        {
            EvaluationCount++;
            return value;
        }
    }

    private static FormulaCell AddFormula(List<List<Cell>> table, string formula)
    {
        var cell = new FormulaCell(table, formula);
        table.Add([cell]);
        return cell;
    }

    [Theory]
    [InlineData("A1+B1", 9)]
    [InlineData("A1-B1", 5)]
    [InlineData("B1-A1", -5)]
    [InlineData("A1*B1", 14)]
    [InlineData("A1/B1", 3)]
    [InlineData("A1", 7)]
    [InlineData("A1+C1", 7)]
    [InlineData("A1+Z1", 7)]
    [InlineData("A1+A99", 7)]
    public void Evaluate_ValidFormula_ReturnsResult(string formula, int expected)
    {
        List<List<Cell>> table = [[new ValueCell(7), new ValueCell(2), new EmptyCell()]];

        Assert.Equal(expected, new FormulaCell(table, formula).evaluate());
    }

    [Fact]
    public void Evaluate_CalledTwice_ComputesFormulaOnce()
    {
        var source = new CountingCell(5);
        List<List<Cell>> table = [[source, new ValueCell(1)]];
        FormulaCell formula = AddFormula(table, "A1+B1");

        Assert.Equal(6, formula.evaluate());
        Assert.Equal(6, formula.evaluate());
        Assert.Equal(1, source.EvaluationCount);
    }

    [Fact]
    public void Evaluate_FormulaSharedByOtherFormulas_ComputesItOnce()
    {
        var source = new CountingCell(5);
        List<List<Cell>> table = [[source, new ValueCell(1)]];
        AddFormula(table, "A1+B1");
        FormulaCell doubled = AddFormula(table, "A2+A2");
        FormulaCell difference = AddFormula(table, "A3-A2");

        Assert.Equal(12, doubled.evaluate());
        Assert.Equal(6, difference.evaluate());
        Assert.Equal(1, source.EvaluationCount);
    }

    [Theory]
    [InlineData("")]
    [InlineData("A1+")]
    [InlineData("A1+A1+A1")]
    public void Evaluate_InvalidFormula_ThrowsFormatException(string formula)
    {
        List<List<Cell>> table = [[new ValueCell(1)]];

        Assert.Throws<FormatException>(() => new FormulaCell(table, formula).evaluate());
    }
}
