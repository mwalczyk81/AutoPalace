using AutoPalace.Engine;
using Xunit;

namespace AutoPalace.Tests;

public class IntuitionCarryTests
{
    [Fact]
    public void Goes_on_over_the_floors_until_a_hoard_is_dug_up()
    {
        var carry = new IntuitionCarry();
        Assert.False(carry.AtWork);
        carry.Started();
        carry.NewFloor(46, 47);
        carry.NewFloor(47, 48);
        Assert.True(carry.AtWork);
        carry.HoardDug();
        Assert.False(carry.AtWork);
        carry.NewFloor(48, 49);
        Assert.False(carry.AtWork);
    }

    [Theory]
    [InlineData(50, 51)]  // the next set
    [InlineData(46, 11)]  // another run
    [InlineData(0, 47)]   // a reload: the game's own messages tell
    public void Ends_with_the_set(int from, int to)
    {
        var carry = new IntuitionCarry();
        carry.Started();
        carry.NewFloor(from, to);
        Assert.False(carry.AtWork);
    }
}
