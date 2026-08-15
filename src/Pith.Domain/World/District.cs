namespace Pith.Domain.World;

public sealed class District
{
    public string Name { get; }

    public District(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Name = name;
    }
}