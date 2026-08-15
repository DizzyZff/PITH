using Pith.Domain.World;
using Pith.Simulation;

World world = new("Night City");
SimulationRunner runner = new(world);

using CancellationTokenSource cancellation = new();

Console.CancelKeyPress += (_, eventArgs) =>
{
    eventArgs.Cancel = true;
    cancellation.Cancel();
};

Task simulationTask = Task.Run(
    () => runner.Run(cancellation.Token));

long lastDisplayedSecond = -1;

while (!cancellation.IsCancellationRequested)
{
    long currentSecond = world.Clock.TotalSeconds;

    if (currentSecond != lastDisplayedSecond)
    {
        lastDisplayedSecond = currentSecond;
        Console.WriteLine(
            $"{world.Clock} | Tick {world.Clock.CurrentTick}");
    }

    Thread.Sleep(10);
}

await simulationTask;