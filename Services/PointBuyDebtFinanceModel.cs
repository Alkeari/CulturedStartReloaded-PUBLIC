using System;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Workshops;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace CulturedStartReloaded.Services
{
    /// <summary>
    ///     Wraps whichever clan finance model was registered before it, so another mod's model
    ///     stays in force. The only change: while the Point-Buy Start's Debt is owed, the player
    ///     clan's daily gold change carries one named expense line for the instalment, and the
    ///     real daily charge (the call that applies withdrawals) lowers the amount owed by exactly
    ///     what the line took. Nothing else charges the debt.
    /// </summary>
    public sealed class PointBuyDebtFinanceModel : ClanFinanceModel
    {
        public override int PartyGoldLowerThreshold => BaseModel.PartyGoldLowerThreshold;

        public override ExplainedNumber CalculateClanGoldChange(Clan clan, bool includeDescriptions = false,
            bool applyWithdrawals = false, bool includeDetails = false)
        {
            var result = BaseModel.CalculateClanGoldChange(clan, includeDescriptions, applyWithdrawals, includeDetails);
            AddDebtLine(clan, ref result, applyWithdrawals);
            return result;
        }

        public override ExplainedNumber CalculateClanIncome(Clan clan, bool includeDescriptions = false,
            bool applyWithdrawals = false, bool includeDetails = false) =>
            BaseModel.CalculateClanIncome(clan, includeDescriptions, applyWithdrawals, includeDetails);

        public override ExplainedNumber CalculateClanExpenses(Clan clan, bool includeDescriptions = false,
            bool applyWithdrawals = false, bool includeDetails = false)
        {
            // Shown here for the finance screen, never charged here: the daily charge is the
            // gold-change call, so the debt is not taken twice.
            var result = BaseModel.CalculateClanExpenses(clan, includeDescriptions, applyWithdrawals, includeDetails);
            AddDebtLine(clan, ref result, false);
            return result;
        }

        public override ExplainedNumber CalculateTownIncomeFromTariffs(Clan clan, Town town,
            bool applyWithdrawals = false) => BaseModel.CalculateTownIncomeFromTariffs(clan, town, applyWithdrawals);

        public override int CalculateTownIncomeFromProjects(Town town) => BaseModel.CalculateTownIncomeFromProjects(town);

        public override int CalculateNotableDailyGoldChange(Hero hero, bool applyWithdrawals) =>
            BaseModel.CalculateNotableDailyGoldChange(hero, applyWithdrawals);

        public override int CalculateVillageIncome(Clan clan, Village village, bool applyWithdrawals = false) =>
            BaseModel.CalculateVillageIncome(clan, village, applyWithdrawals);

        public override int CalculateOwnerIncomeFromCaravan(MobileParty caravan) =>
            BaseModel.CalculateOwnerIncomeFromCaravan(caravan);

        public override int CalculateOwnerIncomeFromWorkshop(Workshop workshop) =>
            BaseModel.CalculateOwnerIncomeFromWorkshop(workshop);

        public override float RevenueSmoothenFraction() => BaseModel.RevenueSmoothenFraction();

        private static void AddDebtLine(Clan clan, ref ExplainedNumber result, bool charge)
        {
            try
            {
                if (clan == null || clan != Clan.PlayerClan) return;
                var debt = Campaign.Current?.GetCampaignBehavior<Behaviors.PointBuyDebtBehavior>();
                if (debt == null || debt.Owed <= 0) return;

                int due = Math.Min(debt.Owed, debt.Instalment);
                if (charge) due = Math.Min(due, Math.Max(0, (int)(clan.Gold + result.ResultNumber)));
                if (due <= 0) return;

                result.Add(-due, new TextObject("{=CSR_PointBuy_DebtLine}Starting debt"));
                if (charge)
                {
                    debt.Charged(due);
                    CSLogger.Info($"PointBuyDebtFinanceModel: charged {due}, {debt.Owed} still owed.");
                }
            }
            catch (Exception ex)
            {
                CSLogger.Error("PointBuyDebtFinanceModel: the debt line failed.", ex);
            }
        }
    }
}
