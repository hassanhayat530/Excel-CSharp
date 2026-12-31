namespace ExcelSheetEvaluator.Tests;

public class OperandParserTests
{
    [Theory]
    [InlineData("A1", 0, 0)]
    [InlineData("B1", 0, 1)]
    [InlineData("A2", 1, 0)]
    [InlineData("Z1", 0, 25)]
    [InlineData("AA1", 0, 26)]
    [InlineData("BC2", 1, 54)]
    [InlineData("ZZ10", 9, 701)]
    [InlineData("AAA1", 0, 702)]
    [InlineData("A2147483647", 2147483646, 0)]
    public void Parse_ValidReference_ReturnsZeroBasedPosition(string operand, int row, int column)
    {
        Assert.Equal(new CellReference(row, column), OperandParser.Parse(operand));
    }

    [Theory]
    [InlineData("")]
    [InlineData("A")]
    [InlineData("1")]
    [InlineData("A0")]
    [InlineData("a1")]
    [InlineData("1A")]
    [InlineData("A1B")]
    [InlineData("A-1")]
    [InlineData("A 1")]
    [InlineData("A2147483648")]
    [InlineData("AAAAAAAAAAAAAAAAAAAAAAAA1")]
    public void Parse_InvalidReference_ThrowsFormatException(string operand)
    {
        Assert.Throws<FormatException>(() => OperandParser.Parse(operand));
    }
}
