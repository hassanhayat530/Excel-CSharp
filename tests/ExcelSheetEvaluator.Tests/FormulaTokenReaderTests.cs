namespace ExcelSheetEvaluator.Tests;

public class FormulaTokenReaderTests
{
    private static List<Token> ReadAll(string formula)
    {
        var reader = new FormulaTokenReader(new StringReader(formula));
        var tokens = new List<Token>();

        Token token;
        while ((token = reader.Read()).Type != TokenType.END_OF_READER)
        {
            tokens.Add(token);
        }

        return tokens;
    }

    [Fact]
    public void Read_EmptyInput_ReturnsEndOfReader()
    {
        var reader = new FormulaTokenReader(new StringReader(""));

        Assert.Equal(new Token("", TokenType.END_OF_READER), reader.Read());
    }

    [Theory]
    [InlineData("+")]
    [InlineData("-")]
    [InlineData("*")]
    [InlineData("/")]
    public void Read_BinaryFormula_ReturnsOperandOperatorOperand(string op)
    {
        List<Token> expected =
        [
            new Token("A1", TokenType.OPERAND),
            new Token(op, TokenType.OPERATOR),
            new Token("BC2", TokenType.OPERAND),
        ];

        Assert.Equal(expected, ReadAll($"A1{op}BC2"));
    }

    [Fact]
    public void Read_SingleOperand_ReturnsOperand()
    {
        Assert.Equal([new Token("A1", TokenType.OPERAND)], ReadAll("A1"));
    }
}