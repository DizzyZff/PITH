using System.Diagnostics;
using Pith.Domain.World;

namespace Pith.Simulation;

public sealed class SimulationRunner
{
    private const double FixedDeltaSeconds = 1.0 / Clock.TickRate;
    private const double MaximumFrameTimeSeconds = 0.25;

    private readonly World world;
    private readonly Stopwatch stopwatch = new();

    private double accumulator;
    private double previousTime;

    public SimulationRunner(World world)
    {
        this.world = world;
    }

    public void Run(CancellationToken cancellationToken = default)
    {
        stopwatch.Start();
        previousTime = stopwatch.Elapsed.TotalSeconds;

        while (!cancellationToken.IsCancellationRequested)
        {
            double currentTime = stopwatch.Elapsed.TotalSeconds;
            double elapsedTime = currentTime - previousTime;
            previousTime = currentTime;

            Advance(elapsedTime);

            Thread.Sleep(1);
        }
    }

    public int Advance(double elapsedSeconds)
    {
        if (elapsedSeconds < 0)
            throw new ArgumentOutOfRangeException(
                nameof(elapsedSeconds));

        accumulator += Math.Min(
            elapsedSeconds,
            MaximumFrameTimeSeconds);

        int executedTicks = 0;

        while (accumulator >= FixedDeltaSeconds)
        {
            world.Tick();
            accumulator -= FixedDeltaSeconds;
            executedTicks++;
        }

        return executedTicks;
    }
}