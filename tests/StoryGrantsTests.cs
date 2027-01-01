using System.Linq;
using CulturedStartReloaded.CharacterCreation.Catalog;
using FluentAssertions;
using Xunit;

namespace CulturedStartReloaded.Tests
{
    public class StoryGrantsTests
    {
        private static StoryAnswer A(params StoryGrant[] g) => new("x", "x", "x", g);

        [Fact]
        public void SumAddsPerTarget()
        {
            var t = StoryGrants.Sum(new[] { A(new StoryGrant(GrantKind.Skill, "Bow", 15)), A(new StoryGrant(GrantKind.Skill, "Bow", 10)) }, (_, _) => 999);
            t[(GrantKind.Skill, "Bow")].Should().Be(25);
        }

        [Fact]
        public void SumClampsToCap()
        {
            var t = StoryGrants.Sum(new[] { A(new StoryGrant(GrantKind.Gold, null, 1500)), A(new StoryGrant(GrantKind.Gold, null, 1500)) }, (_, _) => 2000);
            t[(GrantKind.Gold, null)].Should().Be(2000);
        }

        [Fact]
        public void ChangedAnswerDropsOldGrants()
        {
            var ids = new System.Collections.Generic.List<string> { "birth_smiths", "child_horses" };
            ids.RemoveRange(0, ids.Count);
            ids.Add("birth_hunters");
            var t = StoryGrants.Sum(StoryGrants.Chosen(ids), (_, _) => 999);
            t.Keys.Should().NotContain((GrantKind.Skill, "Crafting"));
            t[(GrantKind.Skill, "Bow")].Should().Be(10);
        }

        [Fact]
        public void ChosenSkipsUnknownIds()
        {
            StoryGrants.Chosen(new[] { "gone", "birth_smiths" }).Select(a => a.Id).Should().Equal("birth_smiths");
        }
    }
}
