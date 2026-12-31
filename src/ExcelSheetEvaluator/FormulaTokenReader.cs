class FormulaTokenReader(StringReader reader) : ITokenReader {
    const char NULL_OPERATOR = '_'; 
    public TextReader Reader { get; } = reader;
    private char pendingOperator = NULL_OPERATOR;
    private string currentOperand = "";
    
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
                string tempOperand = currentOperand;
                currentOperand = string.Empty;
                pendingOperator = ch;

                return new Token(tempOperand, TokenType.OPERATOR);
            }

            currentOperand += ch;
        }

        return new Token("", TokenType.END_OF_READER);
    }

    static bool IsOperator(char c) {
        return c == '+' || c == '-' || c == '*' || c == '/';
    }
}