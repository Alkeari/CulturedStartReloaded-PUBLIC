using System;
using System.Collections.Generic;

namespace CulturedStartReloaded.Services
{
    /// <summary>
    ///     Whether a glove or boot can be worn with a given body armor, decided from the pieces
    ///     themselves and free of engine types so it can be measured without a running game.
    ///
    ///     The inputs are what the game hands over at runtime for any item, whichever mod it comes
    ///     from: each piece's mesh bounding box (heights z, metres, over its LOD0 meshes)
    ///     and the body armor's own arm armor value. No source mod, family or item id is read, so
    ///     an armor mod nobody has seen is judged the same way as the base game.
    ///     Thresholds and accuracy: the offline glove and boot fit measurement.
    /// </summary>
    public static class GearPairing
    {
        /// <summary>One glove or boot the swap may choose, carrying only what the ranking reads.</summary>
        public readonly struct Piece<T> where T : class
        {
            public Piece(T item, string id, int tier, string? cultureId, int value)
            {
                Item = item;
                Id = id;
                Tier = tier;
                CultureId = cultureId;
                Value = value;
            }

            public T Item { get; }
            public string Id { get; }
            public int Tier { get; }
            public string? CultureId { get; }
            public int Value { get; }
        }

        /// <summary>
        ///     The piece to wear instead of <paramref name="current" />, or null when it already fits
        ///     or nothing in the pool does (a clipping glove is better than a bare hand).
        ///     Nearest tier first, then the hero's culture, then the dearer piece, then the id, so
        ///     the answer never depends on list order.
        /// </summary>
        public static Piece<T>? Replacement<T>(Piece<T> current, IReadOnlyList<Piece<T>> pool,
            string? heroCultureId, Func<Piece<T>, bool> fits) where T : class
        {
            if (fits(current)) return null;

            Piece<T>? best = null;
            foreach (var candidate in pool)
            {
                if (!fits(candidate)) continue;
                if (best == null || Better(candidate, best.Value, current.Tier, heroCultureId))
                    best = candidate;
            }

            return best;
        }

        /// <summary>
        ///     The glove or boot a draw hands out beside a body armor: one that fits and matches the outfit, then
        ///     any that fits, then one that only leaves no gap, matching first, then such a piece of any tier.
        ///     Null when every piece leaves a gap: none of them is ever handed out.
        ///     <paramref name="draw" /> takes the test a piece must pass and whether any tier will do.
        /// </summary>
        public static T? Choose<T>(Func<Func<T, bool>, bool, T?> draw, Func<T, bool> same, Func<T, bool> fits,
            Func<T, bool> covers) where T : class =>
            draw(i => fits(i) && same(i), false)
            ?? draw(fits, false)
            ?? draw(i => covers(i) && same(i), false)
            ?? draw(covers, false)
            ?? draw(covers, true);

        /// <summary>
        ///     What a slot already wearing <paramref name="worn" /> ends up with: the worn piece if it fits, else a
        ///     fitting one, else the worn piece if it at least leaves no gap, else one that leaves none,
        ///     else null, an empty slot. A bare hand is drawn whole; bare feet are not always
        ///     (<see cref="BootCovers" />), so the caller judges an empty boot slot itself.
        /// </summary>
        public static Piece<T>? Settle<T>(Piece<T> worn, IReadOnlyList<Piece<T>> pool, string? heroCultureId,
            Func<Piece<T>, bool> fits, Func<Piece<T>, bool> covers) where T : class
        {
            if (fits(worn)) return worn;
            return Replacement(worn, pool, heroCultureId, fits)
                   ?? (covers(worn) ? worn : Replacement(worn, pool, heroCultureId, covers));
        }

        private static bool Better<T>(Piece<T> a, Piece<T> b, int tier, string? culture) where T : class
        {
            int da = Math.Abs(a.Tier - tier), db = Math.Abs(b.Tier - tier);
            if (da != db) return da < db;

            bool ha = SameCulture(a.CultureId, culture), hb = SameCulture(b.CultureId, culture);
            if (ha != hb) return ha;

            if (a.Value != b.Value) return a.Value > b.Value;
            return string.CompareOrdinal(a.Id, b.Id) < 0;
        }

        private static bool SameCulture(string? piece, string? hero) =>
            !string.IsNullOrEmpty(piece) && string.Equals(piece, hero, StringComparison.Ordinal);

        /// <summary>
        ///     Whether a glove can be worn over a body armor's full-width sleeve; a slim sleeve is made to sit
        ///     inside any glove and is not judged here. Any one of three reasons is enough:
        ///     the body has no armored sleeve (arm armor at most <see cref="SleevelessArmArmor" />) and
        ///     does not reach up past <see cref="SleevelessBodyTop" />, so there is no cuff to collide with;
        ///     the glove is short (top at most <see cref="GloveTopLimit" />) and starts no more than
        ///     <see cref="GloveBottomAboveBodyLimit" /> above the body's lower edge; or it is short and
        ///     ends no more than <see cref="GloveTopAboveBodyLimit" /> above that edge.
        /// </summary>
        public static bool GloveFits(float bodyBottom, float bodyTop, float bodyArmArmor,
            float gloveTop, float gloveBottom) =>
            (bodyArmArmor <= SleevelessArmArmor && bodyTop <= SleevelessBodyTop)
            || (gloveTop <= GloveTopLimit
                && (gloveBottom - bodyBottom <= GloveBottomAboveBodyLimit
                    || gloveTop - bodyBottom <= GloveTopAboveBodyLimit));

        /// <summary>
        ///     Whether a boot, or bare feet (<paramref name="bootTop" /> 0), leaves no leg missing below the body
        ///     armor. The game's "legs" skin is a feet mesh that ends at the knee (<see cref="FeetTop" />); the
        ///     thighs belong to the body skin. So the boot, or the feet mesh where it is still drawn, must run at
        ///     least <see cref="BootOverlap" /> up under the body's lower edge. Only where both skins stay
        ///     visible does a gap show legs, not air, and any boot answers true.
        /// </summary>
        public static bool BootCovers(float bodyBottom, float bootTop, bool legsHidden, bool bodyHidden) =>
            (!legsHidden && !bodyHidden)
            || (legsHidden ? bootTop : Math.Max(bootTop, FeetTop)) - bodyBottom >= BootOverlap;

        /// <summary>
        ///     Whether a glove leaves no bare gap up the arm. Most gloves hide the character's own
        ///     hands and forearms, so the glove must run up under the sleeve by <see cref="GloveOverlap" />, or to
        ///     the elbow (<see cref="ElbowEnd" />), where the body's own skin begins. Where the armor hides that
        ///     skin (<paramref name="bodyHidden" />) only the sleeve counts. A box spans both hands and so
        ///     cannot say where a glove starts; its top height can, since the arms slope down to the hands
        ///     (fitted on 119 glove meshes, at most 4 cm out). <paramref name="sleeveEnd" /> is how far out
        ///     from the middle the body armor's sleeve reaches. A slim sleeve (<paramref name="slimSleeve" />)
        ///     shrinks to a cord 2 cm wide past the elbow, so only a glove that runs to the elbow hides it.
        /// </summary>
        public static bool GloveReaches(float sleeveEnd, float gloveTop, bool slimSleeve, bool bodyHidden)
        {
            float start = GloveStartAtZero - GloveStartPerTop * gloveTop;
            return start <= (slimSleeve ? ElbowEnd : Math.Max(sleeveEnd - GloveOverlap, ElbowEnd))
                   && (!bodyHidden || start <= sleeveEnd - GloveOverlap);
        }

        /// <summary>
        ///     Whether a glove or boot reads as part of the same outfit as the body armor: the same
        ///     people (a body of no people takes a piece of no people), and a tier at most
        ///     <see cref="OutfitTierSpread" /> from the body's. A preference only: the draw falls back
        ///     to any fitting piece when none matches, so a slot is never left bare for it.
        /// </summary>
        public static bool SameOutfit(string? bodyCulture, int bodyTier, string? pieceCulture, int pieceTier) =>
            string.Equals(bodyCulture, pieceCulture, StringComparison.Ordinal)
            && Math.Abs(bodyTier - pieceTier) <= OutfitTierSpread;

        public const int OutfitTierSpread = 1;
        public const float BootOverlap = 0.02f;
        /// <summary>Top of the game's feet_male_a (0.399) and feet_female_a (0.397).</summary>
        public const float FeetTop = 0.397f;
        public const float GloveStartAtZero = 2.144f;
        public const float GloveStartPerTop = 1.322f;
        public const float GloveOverlap = 0.03f;
        public const float ElbowEnd = 0.47f;
        public const float SleevelessArmArmor = 1f;
        public const float SleevelessBodyTop = 1.56f;
        public const float GloveTopLimit = 1.28f;
        public const float GloveBottomAboveBodyLimit = 0.69f;
        public const float GloveTopAboveBodyLimit = 0.78f;
    }
}
