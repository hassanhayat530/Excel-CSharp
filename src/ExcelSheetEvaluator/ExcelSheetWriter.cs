static class ExcelSheetWriter
{
    const char CELL_SEPARATOR = ' ';
    const string EMPTY_CELL = "[]";

    public static void Write(List<List<Cell>> sheet, TextWriter writer)
    {
        foreach (var row in sheet)
        {
            for (int col = 0; col < row.Count; col++)
            {
                if (col > 0)
                {
                    writer.Write(CELL_SEPARATOR);
                }
                WriteCell(row[col], writer);
            }
            writer.WriteLine();
        }
    }

    private static void WriteCell(Cell cell, TextWriter writer)
    {
        if (cell.Type == CellType.EMPTY)
        {
            writer.Write(EMPTY_CELL);
            return;
        }

        int value = cell.evaluate();
        if (cell.Error != null)
        {
            writer.Write(cell.Error);
        }
        else
        {
            writer.Write(value);
        }
    }
}
