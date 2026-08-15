namespace Pith.Domain.World;

public readonly record struct Tick(long Value)
{
    public static Tick Zero => new(0);

    public Tick Advance()
    {
        return new Tick(checked(Value + 1));
    }

    public override string ToString()
    {
        return Value.ToString();
    }
}