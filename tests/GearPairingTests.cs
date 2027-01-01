using System.Collections.Generic;
using CulturedStartReloaded.Services;
using FluentAssertions;
using Xunit;

namespace CulturedStartReloaded.Tests
{
    /// <summary>Which gloves and boots can be worn with a body armor, judged from the items alone, and what replaces one that cannot.</summary>
    public class GearPairingTests
    {
        private static GearPairing.Piece<string> P(string id, int tier, string? culture = null, int value = 100) =>
            new(id, id, tier, culture, value);

        private static bool Fits(GearPairing.Piece<string> p) => p.Id.StartsWith("fit");

        [Fact]
        public void A_piece_that_fits_stays()
        {
            var pool = new List<GearPairing.Piece<string>> { P("fitA", 3) };
            GearPairing.Replacement(P("fitMine", 2), pool, null, Fits).Should().BeNull();
        }

        [Fact]
        public void A_piece_that_does_not_fit_takes_the_nearest_tier_that_does()
        {
            var pool = new List<GearPairing.Piece<string>> { P("fitFar", 6), P("fitNear", 3), P("clipSame", 2) };
            GearPairing.Replacement(P("clip", 2), pool, null, Fits)!.Value.Id.Should().Be("fitNear");
        }

        [Fact]
        public void The_heros_culture_breaks_a_tier_tie()
        {
            var pool = new List<GearPairing.Piece<string>> { P("fitAway", 3, "aserai", 900), P("fitHome", 3, "vlandia", 10) };
            GearPairing.Replacement(P("clip", 3), pool, "vlandia", Fits)!.Value.Id.Should().Be("fitHome");
        }

        [Fact]
        public void With_nothing_that_fits_the_worn_piece_stays()
        {
            var pool = new List<GearPairing.Piece<string>> { P("clipA", 3) };
            GearPairing.Replacement(P("clip", 3), pool, null, Fits).Should().BeNull();
        }

        [Fact]
        public void The_answer_does_not_depend_on_list_order()
        {
            var a = P("fitA", 3); var b = P("fitB", 3);
            GearPairing.Replacement(P("c", 3), new[] { a, b }, null, Fits)!.Value.Id
                .Should().Be(GearPairing.Replacement(P("c", 3), new[] { b, a }, null, Fits)!.Value.Id);
        }

        // Box numbers measured from the LOD0 meshes (E:\Agent Files\Cultured Start Reloaded\armor-set\profiles.pkl), metres;
        // the clip label is the offline vertex truth (the offline glove and boot fit measurement).
        [Fact]
        public void A_low_glove_under_a_short_robe_fits()
        {
            // leather_strips_over_padded_robe (arm armor 7) + eoe_leathergloves1: measured clean
            GearPairing.GloveFits(0.3780f, 1.5735f, 7f, 1.2275f, 0.9941f).Should().BeTrue();
        }

        [Fact]
        public void Any_glove_fits_a_body_with_no_sleeve()
        {
            // battania_light_armor_d (arm armor 0, top 1.15 m) + mail_mitten_h: measured clean
            GearPairing.GloveFits(0.3700f, 1.1531f, 0f, 1.2937f, 0.9713f).Should().BeTrue();
        }

        private static string? FirstOf(string[] pool, System.Func<string, bool> must) => System.Array.Find(pool, i => must(i));

        [Theory]
        [InlineData("fit-same", "fit", "fit-same")]
        [InlineData("cover", "fit", "fit")]
        [InlineData("gap", "cover", "cover")]
        [InlineData("gap", "high-cover", "high-cover")] // only above the tier: still better than a gap
        [InlineData("gap", "gap-same", null)]           // nothing but gaps: never handed out
        public void A_draw_never_hands_out_a_piece_that_leaves_a_gap(string a, string b, string? expected) =>
            GearPairing.Choose<string>(
                    (must, anyTier) => FirstOf(new[] { a, b }, i => (anyTier || !i.StartsWith("high")) && must(i)),
                    i => i.EndsWith("same"), i => i.StartsWith("fit"), i => i.Contains("fit") || i.Contains("cover"))
                .Should().Be(expected);

        [Theory]
        [InlineData("fit-worn", "fit", "fit-worn")]
        [InlineData("cover-worn", "fit", "fit")]
        [InlineData("cover-worn", "cover", "cover-worn")]
        [InlineData("gap-worn", "cover", "cover")]
        [InlineData("gap-worn", "gap", null)]           // taken off rather than worn with a gap
        public void A_worn_piece_that_leaves_a_gap_never_stays(string worn, string other, string? expected)
        {
            GearPairing.Piece<string> P(string id) => new(id, id, 1, null, 1);
            GearPairing.Settle(P(worn), new[] { P(other) }, null,
                    p => p.Id.StartsWith("fit"), p => p.Id.StartsWith("fit") || p.Id.StartsWith("cover"))
                ?.Id.Should().Be(expected);
            if (expected == null)
                GearPairing.Settle(P(worn), new[] { P(other) }, null, _ => false, _ => false).Should().BeNull();
        }

        [Theory]
        [InlineData(0.1186f, 1.5666f, 2f)] // aserai_tunic_waistcoat + mail_mitten_h: measured clipping
        [InlineData(0.3369f, 1.5647f, 1f)] // aserai_villager_female_dress + mail_mitten_h: clean but refused (the rule favours blocking)
        public void A_long_glove_under_a_sleeved_body_is_refused(float bodyBottom, float bodyTop, float bodyArm) =>
            GearPairing.GloveFits(bodyBottom, bodyTop, bodyArm, 1.2937f, 0.9713f).Should().BeFalse();

        [Theory]
        [InlineData(0.55f, 0.30f)]  // short coat, mid-calf boot: a bare gap
        [InlineData(0.70f, 0.20f)]
        [InlineData(0.40f, 0.36f)]  // a strip of air 4 cm high
        public void A_boot_leaving_a_gap_under_the_body_is_refused_where_the_legs_are_hidden(float bodyBottom, float bootTop) =>
            GearPairing.BootCovers(bodyBottom, bootTop, legsHidden: true, bodyHidden: true).Should().BeFalse();

        [Theory]
        [InlineData(0.40f, 0.43f)]
        public void A_boot_reaching_the_body_covers(float bodyBottom, float bootTop) =>
            GearPairing.BootCovers(bodyBottom, bootTop, legsHidden: true, bodyHidden: true).Should().BeTrue();

        [Fact]
        public void Any_boot_covers_where_body_and_legs_stay_visible() =>
            GearPairing.BootCovers(0.9f, 0.1f, legsHidden: false, bodyHidden: false).Should().BeTrue();

        [Theory]
        [InlineData(0.583f, 0.135f, false)] // a short coat + simple_shoes, which leave the feet mesh drawn: no thighs
        [InlineData(0.583f, 0f, false)]     // the same coat barefoot
        [InlineData(0.583f, 0.62f, true)]   // the same coat + a tall boot
        [InlineData(0.350f, 0.135f, true)]  // a coat hanging below the top of the feet mesh
        [InlineData(0.350f, 0f, true)]
        public void The_feet_mesh_stands_in_for_a_boot_only_up_to_the_knee_under_an_armor_that_hides_the_body(
            float bodyBottom, float bootTop, bool expected) =>
            GearPairing.BootCovers(bodyBottom, bootTop, legsHidden: false, bodyHidden: true).Should().Be(expected);

        [Theory]
        [InlineData(0.280f, false)] // no sleeve and no skin: an elbow glove still leaves the upper arm missing
        [InlineData(0.683f, true)]
        public void An_elbow_glove_needs_a_sleeve_where_the_armor_hides_the_body(float sleeveEnd, bool expected) =>
            GearPairing.GloveReaches(sleeveEnd, 1.275f, slimSleeve: false, bodyHidden: true).Should().Be(expected);

        [Fact]
        public void The_reported_civilian_boot_under_a_short_coat_is_refused() =>
            // tim_short_frankish_scale_1 (hem 0.583 m) + leather_cavalier_boots (top 0.423 m): a bare shin in game
            GearPairing.BootCovers(0.583f, 0.423f, legsHidden: true, bodyHidden: true).Should().BeFalse();

        [Fact]
        public void The_reported_short_mitten_beside_a_slim_sleeve_is_refused() =>
            // brass_lamellar_white_converted_slim (sleeve to 0.581 m) + tim_2024_mail_mittens_1 (starts at 0.587 m): a bare forearm in game
            GearPairing.GloveReaches(0.581f, 1.171f, slimSleeve: true, bodyHidden: false).Should().BeFalse();

        [Theory]
        [InlineData(0.581f, 1.300f, true)] // the same body + bandit_hybrid_armor_gloves_b (starts at 0.429 m)
        [InlineData(0.683f, 1.171f, false)] // a full sleeve + tim_2024_mail_mittens_1
        [InlineData(0.280f, 1.275f, false)] // no sleeve + khuzait_leather_armor_hand, which runs to the elbow
        public void A_glove_running_under_the_sleeve_or_to_the_elbow_reaches(float sleeveEnd, float gloveTop, bool slim) =>
            GearPairing.GloveReaches(sleeveEnd, gloveTop, slim, bodyHidden: false).Should().BeTrue();

        [Theory]
        [InlineData(0.581f, 1.213f)] // brass_lamellar_white_converted_slim + bb_leather_gloves: overlaps, but only a 2 cm cord shows above it
        [InlineData(0.700f, 1.171f)] // however far the slim sleeve runs, a mitten leaves it showing
        public void A_short_glove_that_leaves_a_slim_sleeve_showing_is_refused(float sleeveEnd, float gloveTop) =>
            GearPairing.GloveReaches(sleeveEnd, gloveTop, slimSleeve: true, bodyHidden: false).Should().BeFalse();

        [Fact]
        public void A_short_glove_on_a_bare_arm_is_refused() =>
            GearPairing.GloveReaches(0.280f, 1.171f, slimSleeve: false, bodyHidden: false).Should().BeFalse();

        [Fact]
        public void Sweep_no_covering_boot_leaves_the_legs_bare_below_the_body()
        {
            // Every body bottom and boot top from 0 to 1.2 m in 1 cm steps, legs hidden: if the rule says a boot
            // covers, the boot always runs up under the body, and a boot reaching 3 cm under it always covers.
            float worstCoveredGap = float.MinValue;
            for (int b = 0; b <= 120; b++)
                for (int t = 0; t <= 120; t++)
                {
                    float body = b / 100f, top = t / 100f;
                    bool covers = GearPairing.BootCovers(body, top, legsHidden: true, bodyHidden: true);
                    if (t >= b + 3) covers.Should().BeTrue();
                    if (covers) worstCoveredGap = System.Math.Max(worstCoveredGap, body - top);
                }
            worstCoveredGap.Should().BeLessThan(0f);
        }

        [Theory]
        [InlineData("vlandia", 4, "vlandia", 4, true)]
        [InlineData("vlandia", 4, "vlandia", 3, true)]
        [InlineData("vlandia", 4, "vlandia", 5, true)]
        [InlineData("vlandia", 4, "vlandia", 2, false)]
        [InlineData("vlandia", 4, "sturgia", 4, false)]
        [InlineData("vlandia", 4, null, 4, false)]
        [InlineData(null, 2, null, 3, true)]
        [InlineData(null, 2, "aserai", 2, false)]
        public void A_piece_reads_as_the_bodys_outfit_only_in_its_people_and_near_its_tier(string? bodyCulture, int bodyTier, string? pieceCulture, int pieceTier, bool expected) =>
            GearPairing.SameOutfit(bodyCulture, bodyTier, pieceCulture, pieceTier).Should().Be(expected);
    }
}
