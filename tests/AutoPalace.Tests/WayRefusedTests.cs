using System.Numerics;
using AutoPalace.Engine;
using Xunit;

namespace AutoPalace.Tests;

public class WayRefusedTests
{
    private static readonly Vector3 Goal = new(60, 0, 0), Sleeper = new(50, 0, 0);

    private static WayRefused Refused(float tooLongBy, bool wakes)
    {
        var ways = new WayRefused();
        ways.Add(Goal, Vector3.Zero, tooLongBy, wakes ? [(7ul, Sleeper)] : []);
        return ways;
    }

    [Theory]
    [InlineData(10, 50f, true)]   // ten yalms on, the same one still asleep there
    [InlineData(29, 50f, true)]
    [InlineData(30, 50f, false)]  // far enough for another way
    [InlineData(10, 54f, false)]  // it has walked off
    [InlineData(10, null, false)] // dead, or in the fight
    public void Stands_while_the_same_monster_is_in_the_way(float x, float? asleep, bool stands)
        => Assert.Equal(stands, Refused(-20, true).Stands(Goal, new(x, 0, 0), _ => asleep is { } a ? new Vector3(a, 0, 0) : null));

    [Theory]
    [InlineData(10, true)]
    [InlineData(16, false)]
    public void Too_long_stands_until_we_are_that_much_closer(float x, bool stands)
        => Assert.Equal(stands, Refused(15, false).Stands(Goal, new(x, 0, 0), _ => null));

    [Fact]
    public void Only_for_that_goal_and_floor()
    {
        var ways = Refused(-20, true);
        Assert.False(ways.Stands(Sleeper, Vector3.Zero, _ => Sleeper));
        ways.Clear();
        Assert.False(ways.Stands(Goal, Vector3.Zero, _ => Sleeper));
    }
}
