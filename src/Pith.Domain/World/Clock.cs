namespace Pith.Domain.World;

public sealed class Clock
{
    public const int TickRate = 120;

    public const int SecondsPerMinute = 60;
    public const int MinutesPerHour = 60;
    public const int HoursPerDay = 24;
    public const int DaysPerWeek = 7;
    public const int DaysPerYear = 360;
    public const int DaysPerMonth = 30;

    public const int SecondsPerHour = SecondsPerMinute * MinutesPerHour;
    public const int SecondsPerDay = SecondsPerHour * HoursPerDay;
    public const int SecondsPerWeek = SecondsPerDay * DaysPerWeek;
    public const int SecondsPerYear = SecondsPerDay * DaysPerYear;
    public const int SecondsPerMonth = SecondsPerDay * DaysPerMonth;

    public long TotalSeconds => CurrentTick.Value / TickRate;

    public long Day => TotalSeconds / SecondsPerDay;

    public int Hour => (int)(TotalSeconds % SecondsPerDay / SecondsPerHour);

    public int Minute => (int)(TotalSeconds % SecondsPerHour / SecondsPerMinute);

    public int Second => (int)(TotalSeconds % SecondsPerMinute);

    public Tick CurrentTick { get; private set; }

    public Clock()
    {
        CurrentTick = Tick.Zero;
    }

    public void Advance()
    {
        CurrentTick = checked(CurrentTick.Advance());
    }

    public override string ToString()
    {
        return $"Day {Day:D4} {Hour:D2}:{Minute:D2}:{Second:D2}";
    }
}