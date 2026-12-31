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
    [InlineData("", "#MISSOP")]
    [InlineData("A1", "#MISSOP")]
    [InlineData("error", "#MISSOP")]
    [InlineData("+", "#FORMULA")]
    [InlineData("A1+", "#FORMULA")]
    [InlineData("+A1", "#FORMULA")]
    [InlineData("A1+A1+A1", "#FORMULA")]
    [InlineData("A1+bus", "#FORMULA")]
    [InlineData("A1+5", "#FORMULA")]
    [InlineData("A2+bus", "#FORMULA")] // A2 is the formula itself, but it has a syntax error
    [InlineData("A1/B1", "#DIV0")]
    [InlineData("A1/Z99", "#DIV0")]
    [InlineData("A1+C1", "#ERROR")]
    [InlineData("C1/B1", "#ERROR")]
    public void Evaluate_WrongFormula_SetsError(string formula, string expectedError)
    {
        List<List<Cell>> table = [[new ValueCell(1), new EmptyCell(), new InvalidCell()]];
        FormulaCell cell = AddFormula(table, formula);

        cell.evaluate();

        Assert.Equal(expectedError, cell.Error);
    }

    [Fact]
    public void Evaluate_SmallestIntDividedByMinusOne_DoesNotThrow()
    {
        List<List<Cell>> table = [[new ValueCell(int.MinValue), new ValueCell(-1)]];

        Assert.Equal(int.MinValue, new FormulaCell(table, "A1/B1").evaluate());
    }

    [Fact]
    public void Evaluate_VeryLongChain_DoesNotOverflowStack()
    {
        const int LENGTH = 200000;
        List<List<Cell>> table = [];
        for (int row = 1; row <= LENGTH; row++)
        {
            AddFormula(table, $"A{row + 1}+B{LENGTH + 1}");
        }
        table.Add([new ValueCell(0), new ValueCell(1)]);

        Assert.Equal(LENGTH, table[0][0].evaluate());
    }
}
