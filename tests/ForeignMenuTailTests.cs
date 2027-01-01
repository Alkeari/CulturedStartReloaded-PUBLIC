using System.Collections.Generic;
using CulturedStartReloaded.Helpers;
using FluentAssertions;
using Xunit;

namespace CulturedStartReloaded.Tests
{
    /// <summary>
    ///     Serve as Soldier appends its kingdom and rank menus after the last menu it reaches
    ///     from "start", which with this mod installed is this mod's last declared menu. Those
    ///     menus must open where any route ends, and never twice.
    /// </summary>
    public class ForeignMenuTailTests
    {
        private static readonly List<(string, string)> WithSaS = new()
        {
            ("cs_mode_menu", "start"), ("cs_scenario_menu", "cs_mode_menu"), ("cs_epilogue_menu", "cs_scenario_menu"),
            ("narrative_parent_menu", "start"), ("narrative_childhood_menu", "narrative_parent_menu"),
            ("sas_kingdom_menu", "cs_epilogue_menu"), ("sas_tier_menu", "sas_kingdom_menu"),
        };

        [Fact]
        public void HeadIsTheFirstForeignMenuHungOnOurs() =>
            ForeignMenuTail.Head(WithSaS).Should().Be("sas_kingdom_menu");

        [Fact]
        public void NoForeignTailWithoutAnotherMod() =>
            ForeignMenuTail.Head(WithSaS.GetRange(0, 5)).Should().BeNull();

        [Fact]
        public void VanillaRouteEndHandsOver() =>
            ForeignMenuTail.HandOverFromGameMenu(WithSaS, "narrative_childhood_menu", out _).Should().BeTrue();

        [Fact]
        public void TailEndNeverLoopsBack() =>
            ForeignMenuTail.HandOverFromGameMenu(WithSaS, "sas_tier_menu", out _).Should().BeFalse();

        [Fact]
        public void GameMenuWithANextIsLeftToTheGame() =>
            ForeignMenuTail.HandOverFromGameMenu(WithSaS, "narrative_parent_menu", out _).Should().BeFalse();

        [Fact]
        public void TailHungOnTheGameChainIsLeftToTheGame()
        {
            var vanillaHung = new List<(string, string)>(WithSaS.GetRange(0, 5))
                { ("sas_kingdom_menu", "narrative_childhood_menu"), ("sas_tier_menu", "sas_kingdom_menu") };
            ForeignMenuTail.Head(vanillaHung).Should().BeNull();
            ForeignMenuTail.HandOverFromGameMenu(vanillaHung, "narrative_childhood_menu", out _).Should().BeFalse();
        }
    }
}
