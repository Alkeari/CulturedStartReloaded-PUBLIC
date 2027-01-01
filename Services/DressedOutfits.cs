using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;

namespace CulturedStartReloaded.Services
{
    /// <summary>
    ///     The battle outfit each hero had when this mod finished dressing them, taken after
    ///     the HeroDressed subscribers ran so their changes are part of it. Another mod that
    ///     re-equips generated lords as the campaign starts (Empires at War swapped a vassal
    ///     house's spouses and siblings into armor their gloves and boots clipped through)
    ///     would otherwise undo the mod's own glove and boot pairing; the post-creation fixup
    ///     window puts the recorded outfit back. Held in memory for the start only, never saved.
    /// </summary>
    internal static class DressedOutfits
    {
        private static readonly Dictionary<Hero, EquipmentElement[]> Recorded = new Dictionary<Hero, EquipmentElement[]>();
        private static readonly HashSet<Hero> Reported = new HashSet<Hero>();

        internal static void Record(Hero hero)
        {
            var battle = hero?.BattleEquipment;
            if (hero == null || battle == null) return;
            var slots = new EquipmentElement[(int)EquipmentIndex.NumEquipmentSetSlots];
            for (int i = 0; i < slots.Length; i++)
                slots[i] = battle[(EquipmentIndex)i];
            Recorded[hero] = slots;
        }

        /// <summary>Puts back every recorded slot something else changed; returns how many heroes it touched.</summary>
        internal static int Restore()
        {
            int touched = 0;
            foreach (var pair in Recorded)
            {
                var hero = pair.Key;
                var battle = hero.BattleEquipment;
                if (!hero.IsAlive || battle == null) continue;
                // The player dresses themselves and everyone in their own party through
                // the inventory, so a change there is the player's choice, never another
                // mod's: putting the start outfit back over it deleted the gear they picked
                if (hero == Hero.MainHero || hero.PartyBelongedTo == MobileParty.MainParty) continue;
                var changed = new List<string>();
                for (int i = 0; i < pair.Value.Length; i++)
                {
                    var slot = (EquipmentIndex)i;
                    if (battle[slot].Item == pair.Value[i].Item) continue;
                    changed.Add($"{slot} {battle[slot].Item?.StringId ?? "empty"} back to {pair.Value[i].Item?.StringId ?? "empty"}");
                    battle[slot] = pair.Value[i];
                }
                if (changed.Count == 0) continue;
                touched++;
                if (Reported.Add(hero))
                    CSLogger.Info($"DressedOutfits: another mod re-equipped {hero.Name} after the start; restored {string.Join(", ", changed)}.");
            }
            return touched;
        }

        internal static void Clear()
        {
            Recorded.Clear();
            Reported.Clear();
        }
    }
}
