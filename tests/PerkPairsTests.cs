using CulturedStartReloaded.Services;
using FluentAssertions;
using Xunit;

namespace CulturedStartReloaded.Tests
{
    public class PerkPairsTests
    {
        [Fact]
        public void Off_AutomaticTakesOnlyTheModelsPick()
        {
            PerkPairs.AutoPicks(false, "a", "b", "b").Should().Equal("b");
        }

        [Fact]
        public void On_AutomaticTakesBothHalves()
        {
            PerkPairs.AutoPicks(true, "a", "b", "b").Should().Equal("a", "b");
        }

        [Fact]
        public void On_PerkWithoutPartnerStillTakesThePick()
        {
            PerkPairs.AutoPicks(true, "a", null, "a").Should().Equal("a");
        }

        [Theory]
        [InlineData(false, true, true, true)]
        [InlineData(true, true, true, false)]
        [InlineData(false, false, true, false)]
        [InlineData(false, true, false, false)]
        public void PartnerBlocksOnlyWhenOffAndPaired(bool both, bool hasAlt, bool held, bool blocked)
        {
            PerkPairs.BlockedByPartner(both, hasAlt, held).Should().Be(blocked);
        }
    }
}
