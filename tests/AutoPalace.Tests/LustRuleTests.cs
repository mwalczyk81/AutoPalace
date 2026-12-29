using AutoPalace.Engine;
using Xunit;

namespace AutoPalace.Tests;

public class LustRuleTests
{
    [Theory]
    [InlineData(1f, 0, true)]        // at the pull
    [InlineData(0.247f, 100, true)]  // Gudanna as recorded: due here
    [InlineData(0.16f, 114, true)]
    [InlineData(0.10f, 120, false)]
    [InlineData(0.004f, 131, false)] // where it went off
    [InlineData(0.10f, 400, true)]   // a boss that goes down slowly
    public void Only_while_the_boss_lasts(float bossHp, double seconds, bool worth)
        => Assert.Equal(worth, LustRule.Worth(bossHp, seconds));
}
