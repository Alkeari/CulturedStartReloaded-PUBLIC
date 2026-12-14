using System;
using System.Linq;
using CulturedStartReloaded.Helpers;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;

namespace CulturedStartReloaded.Services.Application.Steps
{
    /// <summary>
    ///     The Point-Buy Start's drawbacks that act on the world. What was bought is read by the
    ///     steps that already own gold, troops, gear, companions and workshops, and Worn Gear
    ///     through the gear tier; the two below need a clan or a realm to act on, so they run
    ///     once the start is placed. Worn Gear needs nothing here.
    /// </summary>
    public sealed class PointBuyStep : IStartStep
    {
        internal const int FeudRelation = -50;
        internal const float WantedRating = 30f;

        public string Name => "Point-Buy drawbacks";

        // Every route runs this step, and a start without drawbacks is not a problem to report
        public string? Validate(StartContext context) => null;

        public void Apply(StartContext context)
        {
            var budget = context.Session.PointBuy?.Budget;
            if (budget == null) return;

            if (budget.Has(PointBuyDrawback.BloodFeud)) TryRun("Blood Feud", () => BloodFeud(context));
            if (budget.Has(PointBuyDrawback.Wanted)) TryRun("Wanted", () => Wanted(context));
            if (budget.Has(PointBuyDrawback.Debt)) TryRun("Debt", () => Debt(context));
            if (budget.Steps(PointBuyItem.Land) > 0) TryRun("Land", () => Land(context));
            if (budget.Has(PointBuyDrawback.WornGear))
                CSLogger.Info("PointBuyStep: Worn Gear takes one tier off the gear, applied by the gear step.");
        }

        private static void TryRun(string name, Action action)
        {
            try { action(); }
            catch (Exception ex) { CSLogger.Error($"PointBuyStep: {name} failed; the start goes on without it.", ex); }
        }

        private static void Debt(StartContext context)
        {
            var behavior = Campaign.Current?.GetCampaignBehavior<Behaviors.PointBuyDebtBehavior>();
            if (behavior == null)
            {
                CSLogger.Warn("PointBuyStep: the debt behavior is not in this campaign; the debt is not taken.");
                return;
            }

            int amount = context.Session.PointBuy!.DebtAmount;
            behavior.Owe(amount);
            CSLogger.Info($"PointBuyStep: Debt, the clan owes {amount}.");
        }

        private static void Land(StartContext context)
        {
            var hero = context.Hero;
            var kingdom = hero.Clan?.Kingdom ?? context.Session.SelectedKingdom;
            if (hero.Clan == null || kingdom == null)
            {
                CSLogger.Warn("PointBuyStep: Land needs a realm and the player has none.");
                return;
            }

            var castle = kingdom.Settlements
                .Where(s => s.IsCastle && s.OwnerClan != null && s.OwnerClan != hero.Clan)
                .OrderBy(s => s.StringId, StringComparer.Ordinal)
                .FirstOrDefault();
            if (castle == null)
            {
                CSLogger.Warn($"PointBuyStep: {kingdom.Name} has no castle to give.");
                return;
            }

            ChangeOwnerOfSettlementAction.ApplyByKingDecision(hero, castle);
            CSLogger.Info($"PointBuyStep: Land, {castle.Name} granted.");
        }

        private static void BloodFeud(StartContext context)
        {
            var own = context.Hero.Clan;
            if (own == null) return;

            var rivals = Clan.All
                .Where(c => c != own && !c.IsEliminated && c.Leader != null && c.Leader.IsAlive && c.Kingdom != null
                            && c.Kingdom != own.Kingdom)
                .OrderBy(c => c.StringId, StringComparer.Ordinal)
                .ToList();
            if (rivals.Count == 0)
            {
                CSLogger.Warn("PointBuyStep: Blood Feud found no clan of another realm to turn against the player.");
                return;
            }

            var chosen = rivals.FirstOrDefault(c => FactionManager.IsAtWarAgainstFaction(own, c.Kingdom)) ?? rivals[0];
            ChangeRelationAction.ApplyPlayerRelation(chosen.Leader, FeudRelation);
            CSLogger.Info($"PointBuyStep: Blood Feud, relation with {chosen.Name} ({chosen.Kingdom?.Name}) moved by {FeudRelation}.");
        }

        private static void Wanted(StartContext context)
        {
            var own = context.Hero.Clan;
            var realms = Kingdom.All
                .Where(k => !k.IsEliminated && k != own?.Kingdom)
                .OrderBy(k => k.StringId, StringComparer.Ordinal)
                .ToList();
            if (realms.Count == 0)
            {
                CSLogger.Warn("PointBuyStep: Wanted found no realm other than the player's own.");
                return;
            }

            var chosen = own == null
                ? realms[0]
                : realms.FirstOrDefault(k => FactionManager.IsAtWarAgainstFaction(own, k)) ?? realms[0];
            ChangeCrimeRatingAction.Apply(chosen, WantedRating);
            CSLogger.Info($"PointBuyStep: Wanted, crime rating with {chosen.Name} raised by {WantedRating}.");
        }
    }
}
