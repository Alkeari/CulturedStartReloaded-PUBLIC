using System;
using TaleWorlds.CampaignSystem;

namespace CulturedStartReloaded.Behaviors
{
    /// <summary>
    ///     The Point-Buy Start's Debt drawback: the clan owes a sum and pays it off in daily
    ///     instalments, taken as an expense line by PointBuyDebtFinanceModel, until it is cleared. The remaining amount is saved
    ///     under its own key, so no existing save key moves.
    /// </summary>
    public sealed class PointBuyDebtBehavior : CampaignBehaviorBase
    {
        private const int Days = 30;
        private int _owed;
        private int _instalment;

        public int Owed => _owed;

        /// <summary>Starts the debt; the instalment clears it in thirty days.</summary>
        public void Owe(int amount)
        {
            if (amount <= 0) return;
            _owed = amount;
            _instalment = Math.Max(1, (amount + Days - 1) / Days);
        }

        public override void RegisterEvents() { }

        /// <summary>The daily amount the finance model charges.</summary>
        public int Instalment => _instalment;

        /// <summary>Lowers the debt by what the finance model really took today.</summary>
        public void Charged(int amount)
        {
            if (amount > 0) _owed = Math.Max(0, _owed - amount);
        }

        public override void SyncData(IDataStore dataStore)
        {
            dataStore.SyncData("_csrPointBuyDebtOwed", ref _owed);
            dataStore.SyncData("_csrPointBuyDebtInstalment", ref _instalment);
        }
    }
}
