using Pith.Domain.World;

namespace Pith.Tests.World;

public sealed class ClockTests
{
    [Fact]
    public void Constructor_ShouldStartAtZero()
    {
        Clock clock = new();

        Assert.Equal(Tick.Zero, clock.CurrentTick);
        Assert.Equal(0, clock.TotalSeconds);
        Assert.Equal(0, clock.Day);
        Assert.Equal(0, clock.Hour);
        Assert.Equal(0, clock.Minute);
        Assert.Equal(0, clock.Second);
    }

    [Fact]
    public void Advance_ShouldIncrementCurrentTick()
    {
        Clock clock = new();

        clock.Advance();

        Assert.Equal(1, clock.CurrentTick.Value);
    }

    [Fact]
    public void Advance_ShouldNotIncrementSecondBeforeTickRateIsReached()
    {
        Clock clock = new();

        Advance(clock, Clock.TickRate - 1);

        Assert.Equal(0, clock.TotalSeconds);
        Assert.Equal(0, clock.Second);
    }

    [Fact]
    public void Advance_ShouldIncrementSecondAfterOneHundredTwentyTicks()
    {
        Clock clock = new();

        Advance(clock, Clock.TickRate);

        Assert.Equal(1, clock.TotalSeconds);
        Assert.Equal(1, clock.Second);
    }

    [Fact]
    public void Advance_ShouldRollSecondIntoMinute()
    {
        Clock clock = new();

        Advance(
            clock,
            Clock.TickRate * Clock.SecondsPerMinute);

        Assert.Equal(0, clock.Second);
        Assert.Equal(1, clock.Minute);
        Assert.Equal(0, clock.Hour);
    }

    [Fact]
    public void Advance_ShouldRollMinuteIntoHour()
    {
        Clock clock = new();

        Advance(
            clock,
            Clock.TickRate * Clock.SecondsPerHour);

        Assert.Equal(0, clock.Second);
        Assert.Equal(0, clock.Minute);
        Assert.Equal(1, clock.Hour);
    }

    [Fact]
    public void Advance_ShouldRollHourIntoDay()
    {
        Clock clock = new();

        Advance(
            clock,
            Clock.TickRate * Clock.SecondsPerDay);

        Assert.Equal(0, clock.Second);
        Assert.Equal(0, clock.Minute);
        Assert.Equal(0, clock.Hour);
        Assert.Equal(1, clock.Day);
    }

    [Fact]
    public void ToString_ShouldFormatCurrentTime()
    {
        Clock clock = new();

        Advance(
            clock,
            Clock.TickRate
            * (Clock.SecondsPerHour + Clock.SecondsPerMinute + 1));

        Assert.Equal(
            "Day 0000 01:01:01",
            clock.ToString());
    }

    [Fact]
    public void TimeConstants_ShouldBeConsistent()
    {
        Assert.Equal(3_600, Clock.SecondsPerHour);
        Assert.Equal(86_400, Clock.SecondsPerDay);
        Assert.Equal(604_800, Clock.SecondsPerWeek);
        Assert.Equal(2_592_000, Clock.SecondsPerMonth);
        Assert.Equal(31_104_000, Clock.SecondsPerYear);
    }

    private static void Advance(Clock clock, int ticks)
    {
        for (int i = 0; i < ticks; i++)
            clock.Advance();
    }
}