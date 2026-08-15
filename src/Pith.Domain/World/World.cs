namespace Pith.Domain.World;

public sealed class World
{
    public string Name { get; private set; } = string.Empty;

    public Clock Clock { get; private set; } = new Clock();

    public List<District> Districts { get; private set; } = new List<District>();

    public World(string name)
    {
        Name = name;
        Clock = new Clock();
    }

    public void Tick()
    {
        Clock.Advance();
    }
}