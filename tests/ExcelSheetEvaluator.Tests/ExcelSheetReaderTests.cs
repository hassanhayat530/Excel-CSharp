namespace ExcelSheetEvaluator.Tests;

public class ExcelSheetReaderTests
{
    private static List<List<Cell>> ReadSheet(string content)
    {
        string filename = Path.GetTempFileName();
        try
        {
            File.WriteAllText(filename, content);
            return ExcelSheetReader.Read(filename);
        }
        finally
        {
            File.Delete(filename);
        }
    }

    private static List<List<int>> EvaluateAll(List<List<Cell>> table)
    {
        return table.Select(row => row.Select(cell => cell.evaluate()).ToList()).ToList();
    }

    [Fact]
    public void Read_SampleSheet_ReturnsFilledTable()
    {
        List<List<Cell>> table = ReadSheet("[] 3 =B1*A2\r\n19 =C1+C2 42");

        List<List<CellType>> expectedTypes =
        [
            [CellType.EMPTY, CellType.UINT, CellType.FORMULA],
            [CellType.UINT, CellType.FORMULA, CellType.UINT],
        ];
        List<List<int>> expectedValues = [[0, 3, 57], [19, 99, 42]];

        Assert.Equal(expectedTypes, table.Select(row => row.Select(cell => cell.Type).ToList()));
        Assert.Equal(expectedValues, EvaluateAll(table));
    }

    [Fact]
    public void Read_ExtraSpaces_AreIgnored()
    {
        List<List<int>> expected = [[1, 2, 3]];

        Assert.Equal(expected, EvaluateAll(ReadSheet("  1   2 3  \n")));
    }

    [Fact]
    public void Read_BlankLine_KeepsRowNumbering()
    {
        List<List<int>> expected = [[1], [], [2]];

        Assert.Equal(expected, EvaluateAll(ReadSheet("1\n\n=A1+A1")));
    }

    [Fact]
    public void Read_EmptyFile_ReturnsEmptyTable()
    {
        Assert.Empty(ReadSheet(""));
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("-1")]
    [InlineData("2147483648")]
    public void Read_InvalidCell_ReturnsCellWithError(string content)
    {
        Cell cell = ReadSheet(content)[0][0];

        Assert.Equal(CellType.INVALID, cell.Type);
        Assert.Equal("#INVVAL", cell.Error);
    }
}
