using Pith.Domain.World;

namespace Pith.Tests.World;

public sealed class TickTests
{
    [Fact]
    public void Zero_ShouldHaveValueZero()
    {
        Assert.Equal(0, Tick.Zero.Value);
    }

    [Fact]
    public void Advance_ShouldIncrementTickValue()
    {
        Tick initialTick = Tick.Zero;

        Tick advancedTick = initialTick.Advance();

        Assert.Equal(1, advancedTick.Value);
    }

    [Fact]
    public void Advance_ShouldNotModifyOriginalTick()
    {
        Tick initialTick = new(10);

        _ = initialTick.Advance();

        Assert.Equal(10, initialTick.Value);
    }

    [Fact]
    public void Advance_ShouldIncrementSequentially()
    {
        Tick tick = Tick.Zero;

        tick = tick.Advance();
        tick = tick.Advance();
        tick = tick.Advance();

        Assert.Equal(3, tick.Value);
    }

    [Fact]
    public void Advance_ShouldThrowWhenValueOverflows()
    {
        Tick tick = new(long.MaxValue);

        Assert.Throws<OverflowException>(() => tick.Advance());
    }

    [Fact]
    public void TicksWithSameValue_ShouldBeEqual()
    {
        Tick first = new(120);
        Tick second = new(120);

        Assert.Equal(first, second);
    }

    [Fact]
    public void TicksWithDifferentValues_ShouldNotBeEqual()
    {
        Tick first = new(119);
        Tick second = new(120);

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void ToString_ShouldReturnNumericValue()
    {
        Tick tick = new(120);

        Assert.Equal("120", tick.ToString());
    }
}