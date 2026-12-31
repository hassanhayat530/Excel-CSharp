enum TokenType
{
    OPERAND,
    OPERATOR,
    END_OF_READER
}

record class Token (string Content, TokenType Type);