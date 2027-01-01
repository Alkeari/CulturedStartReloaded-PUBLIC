using System.IO;
using FluentAssertions;
using Xunit;

namespace CulturedStartReloaded.Tests
{
    /// <summary>
    ///     Two Story Mode behaviors no test can run, read out of the source.
    ///
    ///     The Vanilla route plays as if the mod were absent, so neither patch that
    ///     removes the tutorial may act on it. With War Sails loaded the game keeps
    ///     the sister out of the family rescue and hands her over at the end of its
    ///     own story, so the panel must not promise she joins with the brother.
    /// </summary>
    public class StoryModeRouteTests
    {
        [Theory]
        [InlineData("TutorialSkipPatch.cs")]
        [InlineData("StoryModePatches.cs")]
        public void The_tutorial_patches_stand_down_on_the_Vanilla_route(string file)
        {
            string source = File.ReadAllText(ModSource.Path("Patches", file));

            source.Should().Contain("CreationSession.Current.Mode == Models.SetupMode.Vanilla");
        }

        [Fact]
        public void The_sister_line_and_the_step_agree_under_War_Sails()
        {
            string menu = File.ReadAllText(ModSource.Path("CharacterCreation", "Menus", "YoungerSiblingsMenu.cs"));
            string step = File.ReadAllText(ModSource.Path("Services", "Application", "Steps", "StoryModeStep.cs"));

            menu.Should().Contain("CSR_Panel_YoungerSister_Grown_WarSails");
            menu.Should().Contain("IsNavalDLCLoaded()");
            step.Should().Contain("sibling == StoryModeHeroes.LittleSister && NavalDLCService.IsNavalDLCLoaded()");
        }
    }
}
