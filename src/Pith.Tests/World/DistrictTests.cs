using Pith.Domain.World;

namespace Pith.Tests.World;

public sealed class DistrictTests
{
    [Fact]
    public void Constructor_ShouldSetName()
    {
        District district = new("Lower Manhattan");

        Assert.Equal("Lower Manhattan", district.Name);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    public void Constructor_ShouldRejectEmptyName(string name)
    {
        Assert.Throws<ArgumentException>(
            () => new District(name));
    }

    [Fact]
    public void Constructor_ShouldRejectNullName()
    {
        Assert.Throws<ArgumentNullException>(
            () => new District(null!));
    }
}