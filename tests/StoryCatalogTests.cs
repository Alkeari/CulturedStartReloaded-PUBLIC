using System.Linq;
using CulturedStartReloaded.CharacterCreation.Catalog;
using FluentAssertions;
using Xunit;

namespace CulturedStartReloaded.Tests
{
    public class StoryCatalogTests
    {
        private static readonly int[] StartTypes = Enumerable.Range(0, 8).ToArray();
        private static readonly bool[] Sea = { false, true };

        [Fact]
        public void EveryScenarioHasSixToEightScenes()
        {
            foreach (var t in StartTypes)
            foreach (var w in Sea)
                StoryCatalog.For(t, w).Count.Should().BeInRange(6, 8, $"start type {t}, War Sails {w}");
        }

        [Fact]
        public void EveryAnswerGrantsSomething()
        {
            foreach (var a in StoryCatalog.All.SelectMany(s => s.Answers))
                a.Grants.Should().Contain(g => g.Amount > 0, a.Id);
        }

        [Fact]
        public void NoLossWithoutGain()
        {
            foreach (var a in StoryCatalog.All.SelectMany(s => s.Answers).Where(a => a.Grants.Any(g => g.Amount < 0)))
                a.Grants.Should().Contain(g => g.Amount > 0 && g.Worth > 0, a.Id);
        }

        [Fact]
        public void EveryPathHasTheSameWorth()
        {
            foreach (var s in StoryCatalog.All)
                s.Answers.Select(a => a.Worth).Distinct().Should().HaveCount(1, s.Id);
            foreach (var t in StartTypes)
                StoryCatalog.For(t, false).Sum(s => s.Answers[0].Worth)
                    .Should().Be(StoryCatalog.For(0, false).Sum(s => s.Answers[0].Worth), $"start type {t}");
        }

        [Fact]
        public void AnswerIdsAreUnique()
        {
            var ids = StoryCatalog.All.SelectMany(s => s.Answers).Select(a => a.Id).ToList();
            ids.Should().OnlyHaveUniqueItems();
        }

        [Fact]
        public void SeaScenesOnlyWithWarSails()
        {
            foreach (var t in StartTypes)
                StoryCatalog.For(t, false).Should().NotContain(s => s.Sea);
        }
    }
}
