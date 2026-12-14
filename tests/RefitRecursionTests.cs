using System.IO;
using FluentAssertions;
using Xunit;

namespace CulturedStartReloaded.Tests
{
    /// <summary>
    ///     RefitToWearer runs inside a render. Asking for a render from there called it again until the
    ///     stack ran out and the game closed on a Monarch start. The file names engine types, so it is
    ///     read as text.
    /// </summary>
    public class RefitRecursionTests
    {
        [Fact]
        public void Refit_never_asks_for_another_render_and_accepts_what_the_draw_settles_for()
        {
            var src = File.ReadAllText(ModSource.Path("Services", "EquipmentPreviewService.cs"));
            int start = src.IndexOf("public void RefitToWearer(");
            int end = src.IndexOf("private void DrawMount(", start);
            start.Should().BeGreaterThan(0);
            end.Should().BeGreaterThan(start);
            var refit = src.Substring(start, end - start);

            refit.Should().Contain("UpdateRoster(restage: false)");
            refit.Should().NotContain("UpdateRoster()").And.NotContain("RefreshMenuCharacters(");
            refit.Should().Contain("item == null || !ArmorQuery.FitsBody(slot, body, item, female.Value)",
                "a piece that only covers gives way only to one that fits");
            src.Should().Contain("if (restage) CharacterCreation.Menus.CharacterPreviewHelper.RefreshMenuCharacters();");
        }

        /// <summary>Judging worn boots by the strict fit put all 32 outfits of a Monarch start in one slipper.</summary>
        [Fact]
        public void Boots_that_meet_the_hem_are_kept_and_one_legged_greaves_are_not()
        {
            var query = File.ReadAllText(ModSource.Path("Services", "ArmorQuery.cs"));
            query.Should().Contain("return BootCovers(body, b, piece, p.LegTop) && p.MaxZ - p.LegTop <= OneSidedBootLimit;",
                "boots that meet the hem are kept and one-legged greaves stay refused");
            query.Should().Contain("? Reaches(body, p, female) : BootCovers(body, b, piece, p.LegTop);",
                "beside a greave the player picked, the body armor can still be swapped for a longer one");
        }
    }
}
