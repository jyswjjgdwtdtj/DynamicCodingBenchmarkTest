namespace ConsoleApp2.TupperInterval.Compiler;

public struct Token
{
    public TokenType Type;
    public string NameOrValue;

    public override string ToString()
    {
        return Type + " " + NameOrValue;
    }
}