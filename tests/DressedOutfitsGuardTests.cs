using System.IO;
using FluentAssertions;
using Xunit;

namespace CulturedStartReloaded.Tests
{
    /// <summary>
    ///     DressedOutfits puts back gear another mod changed on generated heroes. Run over the player
    ///     or their party, it put the start outfit back after a map conversation and deleted the gear
    ///     the player picked (Nexus report, fixed in 4.1.3). The file names engine types, so it is read
    ///     as text: the guard must sit inside Restore, before any slot is written.
    /// </summary>
    public class DressedOutfitsGuardTests
    {
        [Fact]
        public void Restore_skips_the_player_and_their_party_before_writing_any_slot()
        {
            var src = File.ReadAllText(ModSource.Path("Services", "DressedOutfits.cs"));
            int restore = src.IndexOf("internal static int Restore()");
            restore.Should().BeGreaterThan(0);
            int guard = src.IndexOf("hero == Hero.MainHero || hero.PartyBelongedTo == MobileParty.MainParty", restore);
            int write = src.IndexOf("battle[slot] = pair.Value[i];", restore);
            guard.Should().BeGreaterThan(restore, "Restore must skip the player and their party");
            write.Should().BeGreaterThan(guard, "the skip must come before any slot is put back");
            src.Substring(guard, 120).Should().Contain("continue;");
        }
    }
}
