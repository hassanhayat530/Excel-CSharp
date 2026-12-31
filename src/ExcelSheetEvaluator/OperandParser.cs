using System.Globalization;

static class OperandParser
{
    const int LETTERS_IN_ALPHABET = 26;

    public static CellReference Parse(string operand)
    {
        int letterCount = CountLeadingLetters(operand);
        string columnPart = operand.Substring(0, letterCount);
        string rowPart = operand.Substring(letterCount);

        return new CellReference(ParseRow(rowPart), ParseColumn(columnPart));
    }

    static int CountLeadingLetters(string operand)
    {
        int count = 0;
        while (count < operand.Length && IsColumnLetter(operand[count]))
        {
            count++;
        }
        return count;
    }

    static int ParseRow(string rowPart)
    {
        bool isNumber = int.TryParse(rowPart, NumberStyles.None, null, out int rowNumber);
        if (!isNumber || rowNumber == 0)
        {
            throw new FormatException($"Invalid row: '{rowPart}'");
        }
        return rowNumber - 1;
    }

    static int ParseColumn(string columnPart)
    {
        if (columnPart == "")
        {
            throw new FormatException("Column is missing");
        }

        int columnNumber = 0;
        try
        {
            foreach (char letter in columnPart)
            {
                int letterValue = letter - 'A' + 1;
                columnNumber = checked(columnNumber * LETTERS_IN_ALPHABET + letterValue);
            }
        }
        catch (OverflowException)
        {
            throw new FormatException($"Column is too large: '{columnPart}'");
        }
        return columnNumber - 1;
    }

    static bool IsColumnLetter(char c)
    {
        return c >= 'A' && c <= 'Z';
    }
}
