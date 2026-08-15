using Pith.Domain.World;
using WorldModel = Pith.Domain.World.World;

namespace Pith.Tests.World;

public sealed class WorldTests
{
    [Fact]
    public void Constructor_ShouldSetName()
    {
        WorldModel world = new("Pith");

        Assert.Equal("Pith", world.Name);
    }

    [Fact]
    public void Constructor_ShouldCreateClockAtZero()
    {
        WorldModel world = new("Pith");

        Assert.NotNull(world.Clock);
        Assert.Equal(Tick.Zero, world.Clock.CurrentTick);
    }

    [Fact]
    public void Constructor_ShouldCreateEmptyDistrictCollection()
    {
        WorldModel world = new("Pith");

        Assert.NotNull(world.Districts);
        Assert.Empty(world.Districts);
    }

    [Fact]
    public void Tick_ShouldAdvanceClock()
    {
        WorldModel world = new("Pith");

        world.Tick();

        Assert.Equal(1, world.Clock.CurrentTick.Value);
    }

    [Fact]
    public void Tick_ShouldAdvanceClockMultipleTimes()
    {
        WorldModel world = new("Pith");

        for (int i = 0; i < Clock.TickRate; i++)
            world.Tick();

        Assert.Equal(
            Clock.TickRate,
            world.Clock.CurrentTick.Value);

        Assert.Equal(1, world.Clock.TotalSeconds);
    }
}