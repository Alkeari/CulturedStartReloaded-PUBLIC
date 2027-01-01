using System;
using System.Linq;
using System.Reflection;
using CulturedStartReloaded.Helpers;
using CulturedStartReloaded.Services.Application;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;

namespace CulturedStartReloaded.Services
{
    /// <summary>
    ///     The seam with Warfare - War Overhaul. Its types are named as strings and never referenced,
    ///     so without Warfare every lookup finds nothing and this stands down. Warfare's contracts are
    ///     made for AI mercenary clans a kingdom hires, never for the player's clan, so the bridge takes
    ///     the ruler's side: a new crown starts with mercenary clans under contract, paid from its gold.
    /// </summary>
    public static class WarfareBridge
    {
        public static void HireForCrown(StartContext context, Kingdom? kingdom)
        {
            try
            {
#pragma warning disable BHA0003
                var host = AccessTools.TypeByName("Warfare.SubModule");
                var wages = AccessTools.TypeByName("Warfare.Extensions.ClanExtensions");
#pragma warning restore BHA0003
                if (host == null || kingdom == null) return;

                var behavior = AccessTools.Field(host, "ContractBehavior")?.GetValue(null);
                var sign = behavior == null ? null : AccessTools.Method(behavior.GetType(), "SignContract");
                var wage = wages == null ? null : AccessTools.Method(wages, "GetMercenaryWage");
                if (sign == null || wage == null)
                {
                    CSLogger.Warn("WarfareBridge: Warfare is loaded but its contract hooks are missing; no mercenaries hired.");
                    return;
                }

                var hero = context.Hero;
                var offers = Clan.NonBanditFactions
                    .Where(c => !c.IsEliminated && c.IsMinorFaction && c != Clan.PlayerClan && c.Kingdom == null && c.Leader != null)
                    .Select(c => (c, (int)(wage.Invoke(null, new object[] { c }) ?? 0)));
                foreach (var clan in MercenaryHire.Pick(offers, hero.Gold))
                {
                    int cost = (int)(wage.Invoke(null, new object[] { clan }) ?? 0);
                    sign.Invoke(behavior, new object[] { clan, kingdom });
                    GiveGoldAction.ApplyBetweenCharacters(hero, clan.Leader, cost, true);
                    CSLogger.Info($"WarfareBridge: hired {clan.Name} for {cost} gold.");
                }
            }
            catch (Exception ex)
            {
                CSLogger.Error("WarfareBridge: hiring Warfare mercenaries failed.", ex is TargetInvocationException t ? t.InnerException ?? ex : ex);
                context.Report.AddProblem("Monarch: Warfare mercenaries could not be hired");
            }
        }
    }
}
