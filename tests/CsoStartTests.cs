using CulturedStartReloaded.Helpers;
using FluentAssertions;
using Xunit;

namespace CulturedStartReloaded.Tests
{
    public class CsoStartTests
    {
        [Fact]
        public void GladiatorTurnsCaravanKingOff() =>
            CsoStart.Flags(CsoStart.Gladiator).Should().Be((true, false));

        [Fact]
        public void CaravanKingTurnsGladiatorOff() =>
            CsoStart.Flags(CsoStart.CaravanKing).Should().Be((false, true));

        [Fact]
        public void NoPickLeavesItsOwnSettings() =>
            CsoStart.Flags(null).Should().BeNull();
    }
}
