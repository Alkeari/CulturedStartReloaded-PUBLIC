using System.Collections.Generic;
using CulturedStartReloaded.Services;
using FluentAssertions;
using Xunit;

namespace CulturedStartReloaded.Tests
{
    /// <summary>
    ///     Who may wear what, and which pieces of a kept draw no longer suit the character.
    /// </summary>
    public class SexFitTests
    {
        [Theory]
        [InlineData(true, false, false, false)] // a dress (not for men) on a man: does not fit
        [InlineData(true, false, true, true)] // the same dress on a woman: fits
        [InlineData(false, true, true, false)] // a piece barred to women on a woman: does not fit
        [InlineData(false, true, false, true)]
        [InlineData(false, false, false, true)] // unflagged fits everyone
        [InlineData(false, false, true, true)]
        public void FitsFollowsTheFlagForTheWearersSex(bool notMale, bool notFemale, bool female, bool expected)
        {
            SexFit.Fits(notMale, notFemale, female).Should().Be(expected);
        }

        [Fact]
        public void AnOlderGamesUnflaggedDressStillBarsMen()
        {
            // v1.3.4 ships empire_dress without NotUsableByMale; v1.5.7 flags it
            SexFit.Fits(SexFit.NotUsableByMale("empire_dress", false), SexFit.NotUsableByFemale("empire_dress", false), false).Should().BeFalse();
            SexFit.Fits(SexFit.NotUsableByMale("empire_dress", false), SexFit.NotUsableByFemale("empire_dress", false), true).Should().BeTrue();
            SexFit.NotUsableByMale("leather_cap", false).Should().BeFalse();
            SexFit.NotUsableByFemale("battanian_savage_armor", false).Should().BeTrue();
        }

        [Fact]
        public void OldFurArmorNeverGoesToAWoman()
        {
            // bandit_fur_a is unflagged up to v1.5.7 and a woman in it rendered naked
            SexFit.Fits(SexFit.NotUsableByMale("bandit_fur_a", false), SexFit.NotUsableByFemale("bandit_fur_a", false), true).Should().BeFalse();
            SexFit.Fits(SexFit.NotUsableByMale("bandit_fur_a", false), SexFit.NotUsableByFemale("bandit_fur_a", false), false).Should().BeTrue();
        }

        [Fact]
        public void ASkinShowingPieceWithNoWomansMeshIsBareOnWomen()
        {
            SexFit.BareOnWomen(true, true, false).Should().BeTrue();
            SexFit.BareOnWomen(true, true, true).Should().BeFalse();
            SexFit.BareOnWomen(false, true, false).Should().BeFalse();
            SexFit.BareOnWomen(true, false, false).Should().BeFalse();
        }

        [Fact]
        public void NoSexAsksForNoCheck()
        {
            SexFit.Fits(true, true, null).Should().BeTrue();
        }

        [Fact]
        public void ADrawKeptAcrossASexChangeNamesTheDress()
        {
            // The draw was made for a woman, then the editor made the character a man
            var worn = new Dictionary<string, string?>
            {
                ["Head"] = "hood", ["Body"] = "fine_southern_dress", ["Leg"] = null, ["Gloves"] = "gloves"
            };
            var dresses = new HashSet<string> { "fine_southern_dress" };

            var unfit = SexFit.Unfit(worn.Keys, s => worn[s], i => !dresses.Contains(i));

            unfit.Should().Equal("Body");
        }

        [Fact]
        public void NothingUnfitMeansNothingRedrawn()
        {
            var worn = new Dictionary<string, string?> { ["Body"] = "tunic", ["Leg"] = null };
            SexFit.Unfit(worn.Keys, s => worn[s], _ => true).Should().BeEmpty();
        }
    }
}
