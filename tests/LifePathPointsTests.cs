using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using FluentAssertions;
using Xunit;

namespace CulturedStartReloaded.Tests
{
    /// <summary>
    ///     The Cultured Start route must grant at least the base game's attribute and focus points.
    ///     The base game has five choice stages, each +1 attribute, then an age pool of at least
    ///     1 attribute and 2 focus. The route keeps six choice menus, each choice naming an attribute,
    ///     and an age pool no smaller than the game's, so it stays at or above the game's totals.
    /// </summary>
    public class LifePathPointsTests
    {
        private static readonly string Catalog = File.ReadAllText(
            ModSource.Path("CharacterCreation", "Catalog", "LifePathCatalog.cs"));

        private static readonly string[] ChoiceMenus =
            { "FamilyMenu", "ChildhoodMenu", "EducationMenu", "YouthMenu", "TurningMenu", "ReasonMenu" };

        [Fact]
        public void The_route_keeps_six_choice_menus_before_the_age_menu()
        {
            var build = Regex.Match(Catalog, @"BuildMenus\(\)\s*\{\s*return new\[\]\s*\{(?<body>[^}]*)\}").Groups["body"].Value;
            build.Should().NotBeEmpty();
            foreach (var menu in ChoiceMenus) build.Should().Contain(menu + "()");
            build.Should().Contain("AgeMenu()");
        }

        [Fact]
        public void Every_choice_menu_grants_an_attribute_on_every_choice()
        {
            foreach (var menu in ChoiceMenus)
            {
                var start = Catalog.IndexOf("private static LifePathMenuDef " + menu + "()", System.StringComparison.Ordinal);
                start.Should().BeGreaterThan(0, menu + " must exist");
                var end = Catalog.IndexOf("#endregion", start, System.StringComparison.Ordinal);
                var body = Catalog.Substring(start, end - start);
                body.Should().NotContain("() => null", menu + " must not offer a choice with no attribute");
                Regex.Matches(body, @"\(\)\s*=>\s*DefaultCharacterAttributes\.").Count
                    .Should().BeGreaterThan(0, menu + " must name attributes");
            }
        }

        [Fact]
        public void The_youngest_age_grants_at_least_the_games_unspent_points()
        {
            // The game's youngest age leaves 2 focus and 1 attribute unspent.
            var young = Regex.Match(Catalog, @"StartingAge\.Young,\s*(?<focus>\d+),\s*(?<attr>\d+)\)");
            young.Success.Should().BeTrue();
            int.Parse(young.Groups["focus"].Value).Should().BeGreaterOrEqualTo(2);
            int.Parse(young.Groups["attr"].Value).Should().BeGreaterOrEqualTo(1);
        }
    }
}
