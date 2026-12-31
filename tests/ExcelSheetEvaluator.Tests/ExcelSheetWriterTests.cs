namespace ExcelSheetEvaluator.Tests;

public class ExcelSheetWriterTests
{
    // Reads the sheet and returns the lines that would be written to the output file
    private static string[] EvaluateSheet(params string[] lines)
    {
        string filename = Path.GetTempFileName();
        try
        {
            File.WriteAllLines(filename, lines);
            var writer = new StringWriter();
            ExcelSheetWriter.Write(ExcelSheetReader.Read(filename), writer);
            return writer.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        }
        finally
        {
            File.Delete(filename);
        }
    }

    [Fact]
    public void Write_SampleSheet_WritesResultsAndErrors()
    {
        string[] result = EvaluateSheet(
            "[] 3 =B1*A2",
            "19 =C1+C2 42",
            "car",
            "=B2/A1 =A1-B4 =C2+A4",
            "=error =A1+bus");

        string[] expected =
        [
            "[] 3 57",
            "19 99 42",
            "#INVVAL",
            "#DIV0 #CYCLE #ERROR",
            "#MISSOP #FORMULA",
        ];
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("=B1+D1 =C1+D1 =A1+D1 1", "#CYCLE #CYCLE #CYCLE 1")]
    // A1 only leads to the cycle, it is not a part of it
    [InlineData("=B1+D1 =C1+D1 =B1+D1 1", "#ERROR #CYCLE #CYCLE 1")]
    // The same with the cycle evaluated first
    [InlineData("=B1+D1 =A1+D1 =A1+D1 1", "#CYCLE #CYCLE #ERROR 1")]
    // Two separate cycles
    [InlineData("=B1+E1 =A1+E1 =D1+E1 =C1+E1 1", "#CYCLE #CYCLE #CYCLE #CYCLE 1")]
    // Cells of a cycle stay #CYCLE even if their other operand has an error
    [InlineData("=C1+B1 =A1+D1 bus 1", "#CYCLE #CYCLE #INVVAL 1")]
    public void Write_SheetWithCycle_MarksOnlyCellsInCycle(string row, string expected)
    {
        Assert.Equal([expected], EvaluateSheet(row));
    }
}
