using System.Collections.Generic;
using System.Linq;
using CulturedStartReloaded.CharacterCreation.Catalog;
using CulturedStartReloaded.Models;
using CulturedStartReloaded.Helpers;
using FluentAssertions;
using Xunit;

namespace CulturedStartReloaded.Tests
{
    public class SkillHoneTests
    {
        [Fact]
        public void TheBestSkillRisesAndTheRestDropALittle()
        {
            var sheet = new Dictionary<string, int> { ["Trade"] = 100, ["Charm"] = 60, ["Riding"] = 40 };
            var honed = SkillHone.Apply(sheet, 2, 330);
            honed["Trade"].Should().BeGreaterThan(100);
            honed["Charm"].Should().BeLessThan(60).And.BeGreaterThan(45);
            honed["Riding"].Should().BeLessThan(40).And.BeGreaterThan(30);
        }

        [Fact]
        public void OnlyPracticedMyBestSkillHonesTheSheet()
        {
            int Honed(string id) => SceneCatalog.All.SelectMany(s => s.Options).Single(o => o.Id == id)
                .Consequences.Where(c => c.Kind == ConsequenceKind.Honed).Sum(c => c.Amount);
            Honed("cs_opt_one_thing_until_it_was_right").Should().BeGreaterThan(0);
            Honed("cs_opt_whatever_work_came").Should().Be(0);

            // Lost years never shrink the sheet, so the honing decides it: the best skill ends higher
            var sheet = new Dictionary<string, int> { ["Trade"] = 100, ["Charm"] = 60 };
            SkillHone.Apply(sheet, Honed("cs_opt_one_thing_until_it_was_right"), 330)["Trade"]
                .Should().BeGreaterThan(SkillHone.Apply(sheet, Honed("cs_opt_whatever_work_came"), 330)["Trade"]);
        }

        [Fact]
        public void ALowSkillStillDrops()
        {
            var sheet = new Dictionary<string, int> { ["Trade"] = 100, ["Charm"] = 3, ["Riding"] = 0 };
            var honed = SkillHone.Apply(sheet, 2, 330);
            honed["Charm"].Should().Be(2);
            honed["Riding"].Should().Be(0);
        }

        [Fact]
        public void NoSeasonsLeavesTheSheetAlone()
        {
            var sheet = new Dictionary<string, int> { ["Trade"] = 100 };
            SkillHone.Apply(sheet, 0, 330).Should().BeSameAs(sheet);
        }

        [Fact]
        public void TheBestSkillNeverPassesTheCap()
        {
            var sheet = new Dictionary<string, int> { ["Trade"] = 300, ["Charm"] = 10 };
            SkillHone.Apply(sheet, 2, 330)["Trade"].Should().Be(330);
        }
    }
}
