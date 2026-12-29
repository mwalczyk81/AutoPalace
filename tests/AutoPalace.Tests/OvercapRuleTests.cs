using System.Collections.Generic;
using AutoPalace.Engine;
using AutoPalace.Game;
using Xunit;

namespace AutoPalace.Tests;

public class OvercapRuleTests
{
    [Theory]
    [InlineData(Pomander.Intuition, false, false, false)]
    [InlineData(Pomander.Intuition, true, false, true)]
    [InlineData(Pomander.Intuition, false, true, true)]  // used before a plugin reload
    [InlineData(Pomander.Safety, true, false, true)]
    [InlineData(Pomander.Affluence, true, false, true)]
    [InlineData(Pomander.Affluence, false, true, false)] // last floor's, not the next one's
    [InlineData(Pomander.Steel, true, true, false)]      // gets its full time back
    public void A_second_one_on_the_same_floor_is_a_waste(Pomander p, bool used, bool active, bool waste)
        => Assert.Equal(waste, OvercapRule.AlreadyWorking(p, used ? new HashSet<Pomander> { p } : [], active));
}
