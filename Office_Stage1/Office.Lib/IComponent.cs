namespace Office.Lib;

public interface IComponent
{
    static abstract int Id { get; }
}

// Przykładowe komponenty do demonstracji i testów.
public sealed record Name(string Value) : IComponent
{
    public static int Id => 1;
    public override string ToString() => Value;
}

public sealed record Department(string Value) : IComponent
{
    public static int Id => 3;
    public override string ToString() => Value;
}
