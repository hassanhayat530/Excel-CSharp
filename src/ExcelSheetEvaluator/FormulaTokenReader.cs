using System.Text;

class FormulaTokenReader(StringReader reader) : ITokenReader {
    const char NULL_OPERATOR = '_'; 
    public TextReader Reader { get; } = reader;
    private char pendingOperator = NULL_OPERATOR;
    private readonly StringBuilder currentOperand = new StringBuilder();
    
    public Token Read() {
        int c;

        if (pendingOperator != NULL_OPERATOR)
        {
            char tempOperator = pendingOperator;
            pendingOperator = NULL_OPERATOR;
            return new Token(tempOperator.ToString(), TokenType.OPERATOR);
        }

        while ((c = Reader.Read()) != -1) {
            char ch = (char)c;

            if (IsOperator(ch)) 
            {
                pendingOperator = ch;
                return ReturnCurrentOperand();
            }

            currentOperand.Append(ch);
        }

        if (currentOperand.Length > 0)
        {
            return ReturnCurrentOperand();
        }
        return new Token("", TokenType.END_OF_READER);
    }

    Token ReturnCurrentOperand()
    {
        string tempOperand = currentOperand.ToString();
        currentOperand.Clear();
        return new Token(tempOperand, TokenType.OPERAND);
    }

    static bool IsOperator(char c) {
        return c == '+' || c == '-' || c == '*' || c == '/';
    }
}