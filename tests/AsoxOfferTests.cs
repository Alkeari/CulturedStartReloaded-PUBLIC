using CulturedStartReloaded.Helpers;
using FluentAssertions;
using Xunit;

namespace CulturedStartReloaded.Tests
{
    public class AsoxOfferTests
    {
        [Fact]
        public void None_asks_for_nothing() =>
            AsoxOffer.For(AsoxBundle.None, 0, 0, 0, 0).IsEmpty.Should().BeTrue();

        [Fact]
        public void Totals_are_raised_to_the_figure()
        {
            AsoxOffer.For(AsoxBundle.Purse, 1000, 0, 0, 0).Gold.Should().Be(AsoxOffer.Gold);
            var standing = AsoxOffer.For(AsoxBundle.Standing, 0, 1, 10, 0);
            standing.ClanTier.Should().Be(AsoxOffer.ClanTier);
            standing.Influence.Should().Be(AsoxOffer.Influence);
            AsoxOffer.For(AsoxBundle.Muster, 0, 0, 0, 20).Troops.Should().Be(AsoxOffer.Troops);
        }

        [Fact]
        public void A_total_the_start_already_beats_is_never_lowered()
        {
            AsoxOffer.For(AsoxBundle.Purse, AsoxOffer.Gold, 0, 0, 0).IsEmpty.Should().BeTrue();
            var standing = AsoxOffer.For(AsoxBundle.Standing, 0, 5, 10, 0);
            standing.ClanTier.Should().BeNull();
            standing.Influence.Should().Be(AsoxOffer.Influence);
            AsoxOffer.For(AsoxBundle.Muster, 0, 0, 0, 500).IsEmpty.Should().BeTrue();
        }

        [Fact]
        public void Household_and_Trained_are_not_gated_on_a_total()
        {
            AsoxOffer.For(AsoxBundle.Household, 99999, 6, 99999, 999).Children.Should().Be(AsoxOffer.Children);
            AsoxOffer.For(AsoxBundle.Trained, 99999, 6, 99999, 999).SkillLevel.Should().Be(AsoxOffer.SkillLevel);
        }
    }
}
