using System.Globalization;

static class ExcelSheetReader
{
    const char CELL_SEPARATOR = ' ';
    const string EMPTY_CELL = "[]";
    const char FORMULA_PREFIX = '=';

    public static List<List<Cell>> Read(string filename)
    {
        var sheetTable = new List<List<Cell>>();
        using (StreamReader reader = new(filename))
        {
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                sheetTable.Add(ParseRow(line, sheetTable));
            }
        }
        return sheetTable;
    }

    private static List<Cell> ParseRow(string line, List<List<Cell>> sheetTable)
    {
        var row = new List<Cell>();
        foreach (string content in line.Split(CELL_SEPARATOR, StringSplitOptions.RemoveEmptyEntries))
        {
            row.Add(ParseCell(content, sheetTable));
        }
        return row;
    }

    private static Cell ParseCell(string content, List<List<Cell>> sheetTable)
    {
        if (content == EMPTY_CELL)
        {
            return new EmptyCell();
        }
        if (content[0] == FORMULA_PREFIX)
        {
            return new FormulaCell(sheetTable, content.Substring(1));
        }
        if (int.TryParse(content, NumberStyles.None, null, out int value))
        {
            return new ValueCell(value);
        }
        throw new FormatException($"Invalid cell: '{content}'");
    }
}
