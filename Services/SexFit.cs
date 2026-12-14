using System;
using System.Collections.Generic;

namespace CulturedStartReloaded.Services
{
    /// <summary>
    ///     Whether clothing suits its wearer's sex, and which worn pieces do not.
    ///
    ///     Free of engine types so the rule is testable without a running game. The preview draws
    ///     its outfits while the character is still being made and keeps them, so a sex changed
    ///     afterward (in the Start Editor, say) left the earlier draw on the character: a man in
    ///     the dress a woman's draw had picked. Whatever holds a draw asks this before showing it.
    /// </summary>
    public static class SexFit
    {
        /// <summary>
        ///     True when a wearer of this sex may put the item on. An item no sex is barred from fits
        ///     everyone; null asks for no check.
        /// </summary>
        public static bool Fits(bool notUsableByMale, bool notUsableByFemale, bool? isFemale)
        {
            if (isFemale == null) return true;
            return !(isFemale.Value ? notUsableByFemale : notUsableByMale);
        }

        /// <summary>
        ///     The base game's pieces that game v1.5.7 flags for one sex. Older games carry the same
        ///     items without the flag (v1.3.4's `empire_dress` has no `NotUsableByMale`), which
        ///     dressed men in them there, so an item with one of these ids is read as flagged.
        /// </summary>
        private static readonly HashSet<string> WomenOnly = new HashSet<string>(StringComparer.Ordinal)
        {
            "aserai_female_civil_a", "aserai_female_civil_b", "aserai_tunic_waistcoat", "aserai_villager_female_dress",
            "battania_dress_a", "battania_dress_b", "battania_dress_c", "battania_female_civil_a", "battania_female_civil_b",
            "cut_dress", "cut_dress_with_pouch", "dress_norse_lady", "dress_with_overall", "empire_dress", "empire_dress_b",
            "fine_southern_dress", "khuzait_dress", "khuzait_dress_b", "laced_dress", "nordic_civilian_dress",
            "nordic_civilian_dress_plaid", "northern_dress", "plain_dress", "steppe_dress", "vlandian_corset_dress",
            "vlandian_dress", "vlandian_noble_woman_dress", "vlandian_woman_dress",
        };

        /// <summary>
        ///     Men's pieces the game leaves unflagged on every version up to v1.5.7: `bandit_fur_a`
        ///     ("Old Fur Armor") shows its wearer's skin and draws nothing on a woman, so a woman
        ///     dressed in it stood naked.
        /// </summary>
        private static readonly HashSet<string> MenOnly = new HashSet<string>(StringComparer.Ordinal)
        {
            "bandit_fur_a", "battanian_savage_armor",
        };

        /// <summary>
        ///     True when a body piece that leaves the skin showing has no woman's mesh of its own,
        ///     so a woman wearing it shows bare skin where the piece should be.
        /// </summary>
        public static bool BareOnWomen(bool showsSkin, bool hasGenderVariations, bool femaleMeshExists) =>
            showsSkin && hasGenderVariations && !femaleMeshExists;

        /// <summary>True when the item's own flag or the base game's later flag bars men from it.</summary>
        public static bool NotUsableByMale(string? id, bool flagged) => flagged || id != null && WomenOnly.Contains(id);

        /// <summary>True when the item's own flag or the base game's later flag bars women from it.</summary>
        public static bool NotUsableByFemale(string? id, bool flagged) => flagged || id != null && MenOnly.Contains(id);

        /// <summary>
        ///     The slots whose worn piece does not fit. An empty slot is never one.
        /// </summary>
        public static List<TSlot> Unfit<TSlot, TItem>(IEnumerable<TSlot> slots, Func<TSlot, TItem?> worn,
            Func<TItem, bool> fits) where TItem : class
        {
            var unfit = new List<TSlot>();
            foreach (var slot in slots)
            {
                var item = worn(slot);
                if (item != null && !fits(item)) unfit.Add(slot);
            }

            return unfit;
        }
    }
}
