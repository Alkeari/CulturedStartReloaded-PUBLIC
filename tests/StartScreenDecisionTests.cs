using CulturedStartReloaded.Models;
using CulturedStartReloaded.Services;
using FluentAssertions;
using Xunit;

namespace CulturedStartReloaded.Tests
{
    /// <summary>
    ///     Realm of Thrones 8.2 on v1.5.x has no Advanced Starting Options, so the mod's own first
    ///     menu has to be what offers Cultured Start, Point-Buy Start, Cultured Start Revamped and the Start Editor.
    /// </summary>
    public class StartScreenDecisionTests
    {
        private const string C = "csr_cultured", R = "csr_revamped", X = "csr_revamped_experimental", E = "csr_editor", S = "csr_story";

        [Fact]
        public void A_conversion_start_is_never_taken_as_asked_even_with_a_note_left_over()
        {
            StartScreenDecision.Asked(screenBuilt: true, gameHasScreen: true, storyMode: false,
                conversionActive: true).Should().BeFalse();
        }

        [Fact]
        public void A_sandbox_start_whose_screen_was_built_is_asked()
        {
            StartScreenDecision.Asked(true, true, false, false).Should().BeTrue();
        }

        [Theory]
        [InlineData(false, true, false, false)] // screen never built: the first menu asks
        [InlineData(true, false, false, false)] // older game
        [InlineData(true, true, true, false)] // Story Mode
        public void Anything_else_leaves_the_first_menu_to_ask(bool built, bool has, bool story, bool conversion)
        {
            StartScreenDecision.Asked(built, has, story, conversion).Should().BeFalse();
        }

        [Fact]
        public void No_screen_and_no_choice_leaves_the_first_menu_to_ask()
        {
            StartScreenDecision.Route(false, null, C, R, X, E, S).Should().BeNull();
        }

        [Fact]
        public void A_screen_that_asked_and_recorded_nothing_is_vanilla()
        {
            StartScreenDecision.Route(true, null, C, R, X, E, S).Should().Be(SetupMode.Vanilla);
        }

        [Theory]
        [InlineData(C, SetupMode.LifePath)]
        [InlineData(R, SetupMode.Narrative)]
        [InlineData(X, SetupMode.Revamped)]
        [InlineData(E, SetupMode.Custom)]
        [InlineData(S, SetupMode.Story)]
        [InlineData("something_else", SetupMode.Vanilla)]
        public void A_chosen_type_names_its_route(string chosen, SetupMode expected)
        {
            StartScreenDecision.Route(false, chosen, C, R, X, E, S).Should().Be(expected);
        }
    }
}
