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

                Cell cell = row[col];
                if (cell.Type == CellType.EMPTY)
                {
                    writer.Write(EMPTY_CELL);
                }
                else
                {
                    writer.Write(cell.evaluate());
                }
            }
            writer.WriteLine();
        }
    }
}