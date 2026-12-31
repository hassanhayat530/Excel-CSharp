interface ITokenReader {
    public TextReader Reader {get; }
    Token Read();
}