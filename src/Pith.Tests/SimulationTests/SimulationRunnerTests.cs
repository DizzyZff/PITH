using Pith.Domain.World;
using Pith.Simulation;
using WorldModel = Pith.Domain.World.World;

namespace Pith.Tests.Simulation;

public sealed class SimulationRunnerTests
{
    private const double FixedDeltaSeconds =
        1.0 / Clock.TickRate;

    [Fact]
    public void Advance_ShouldExecuteOneTick()
    {
        WorldModel world = new("Pith");
        SimulationRunner runner = new(world);

        int executedTicks = runner.Advance(
            FixedDeltaSeconds);

        Assert.Equal(1, executedTicks);
        Assert.Equal(1, world.Clock.CurrentTick.Value);
    }

    [Fact]
    public void Advance_ShouldNotTickWhenElapsedTimeIsInsufficient()
    {
        WorldModel world = new("Pith");
        SimulationRunner runner = new(world);

        int executedTicks = runner.Advance(
            FixedDeltaSeconds / 2);

        Assert.Equal(0, executedTicks);
        Assert.Equal(0, world.Clock.CurrentTick.Value);
    }

    [Fact]
    public void Advance_ShouldAccumulateElapsedTime()
    {
        WorldModel world = new("Pith");
        SimulationRunner runner = new(world);

        runner.Advance(FixedDeltaSeconds / 2);
        int executedTicks = runner.Advance(
            FixedDeltaSeconds / 2);

        Assert.Equal(1, executedTicks);
        Assert.Equal(1, world.Clock.CurrentTick.Value);
    }

    [Fact]
    public void Advance_ShouldExecuteMultipleTicks()
    {
        WorldModel world = new("Pith");
        SimulationRunner runner = new(world);

        int executedTicks = runner.Advance(
            FixedDeltaSeconds * 10);

        Assert.Equal(10, executedTicks);
        Assert.Equal(10, world.Clock.CurrentTick.Value);
    }

    [Fact]
    public void Advance_ShouldPreserveRemainingTime()
    {
        WorldModel world = new("Pith");
        SimulationRunner runner = new(world);

        runner.Advance(FixedDeltaSeconds * 1.5);
        int executedTicks = runner.Advance(
            FixedDeltaSeconds * 0.5);

        Assert.Equal(1, executedTicks);
        Assert.Equal(2, world.Clock.CurrentTick.Value);
    }

    [Fact]
    public void Advance_ShouldLimitLargeElapsedTime()
    {
        WorldModel world = new("Pith");
        SimulationRunner runner = new(world);

        int executedTicks = runner.Advance(10);

        Assert.Equal(30, executedTicks);
        Assert.Equal(30, world.Clock.CurrentTick.Value);
    }

    [Fact]
    public void Advance_ShouldRejectNegativeElapsedTime()
    {
        WorldModel world = new("Pith");
        SimulationRunner runner = new(world);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => runner.Advance(-0.1));
    }

    [Fact]
    public void Run_ShouldExitWhenAlreadyCancelled()
    {
        WorldModel world = new("Pith");
        SimulationRunner runner = new(world);
        using CancellationTokenSource cancellation = new();

        cancellation.Cancel();

        runner.Run(cancellation.Token);

        Assert.Equal(0, world.Clock.CurrentTick.Value);
    }
}