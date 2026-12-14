using System;
using System.Collections.Generic;
using CulturedStartReloaded.CharacterCreation.Session;
using CulturedStartReloaded.Helpers;
using CulturedStartReloaded.Settings;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.CampaignSystem.Extensions;
using TaleWorlds.Core;

namespace CulturedStartReloaded.Services.Application
{
    /// <summary>
    ///     What the Point-Buy Start has bought for one session: the budget, the caps it was
    ///     built with and the scenario's own figures it buys on top of.
    /// </summary>
    public sealed class PointBuyState
    {
        public const int GoldSteps = 10;
        public const int InfluenceSteps = 10;
        public const int InfluenceStep = 50;
        public const int TroopStep = 5;

        public PointBuyState()
        {
            Caps = new Dictionary<PointBuyItem, int>();
            Budget = new PointBudget(Caps);
        }

        public Dictionary<PointBuyItem, int> Caps { get; }
        public PointBudget Budget { get; }

        public int? OriginalGold { get; set; }
        public int? OriginalTroops { get; set; }
        public int? OriginalInfluence { get; set; }
        public int BaseGold { get; set; }
        public int BaseTroops { get; set; }
        public int BaseInfluence { get; set; }
        public int OriginalClanTier { get; set; }
        public int BaseCompanions { get; set; }
        public int BaseWorkshops { get; set; }
        public int GoldStep { get; set; } = 1;

        /// <summary>The three character pools, read off the game's menus on first ask.</summary>
        public CharacterPoints? Points { get; set; }

        /// <summary>Where each stat stood before anything was bought, by pool then stat id.</summary>
        public Dictionary<PointPool, Dictionary<string, int>> Floors { get; } = new()
        {
            [PointPool.Attribute] = new(),
            [PointPool.Focus] = new(),
            [PointPool.SkillLevel] = new()
        };

        /// <summary>What the Debt drawback owes: five gold steps.</summary>
        public int DebtAmount => GoldStep * 5;
    }

    /// <summary>Everything a route had set, held while the Point-Buy Start is the route.</summary>
    public sealed class HeldSetup
    {
        private readonly string _state;
        private readonly bool _provisionsMaterialized;

        public HeldSetup(CharacterCreationSession session)
        {
            _state = StartPresetService.CaptureState(session);
            _provisionsMaterialized = session.ProvisionsMaterialized;
        }

        public void WriteTo(CharacterCreationSession session)
        {
            StartPresetService.RestoreState(_state, session);
            session.ProvisionsMaterialized = _provisionsMaterialized;
        }
    }

    /// <summary>
    ///     Maps the Point-Buy Start's bought steps onto the session, on top of the scenario's own
    ///     package. The budget math is <see cref="PointBudget"/>; this is the part that reads the game.
    /// </summary>
    public static class PointBuyService
    {
        /// <summary>The state for this session, built on first ask from what the scenario already holds.</summary>
        public static PointBuyState For(CharacterCreationSession session, CSSettings? settings)
        {
            if (session.PointBuy != null)
            {
                RefreshCaps(session, settings, session.PointBuy);
                // A companion takes a troop's place, so one purchase can lower another's cap
                if (session.PointBuy.Budget.TrimToCaps()) Write(session, settings);
                return session.PointBuy;
            }

            var state = new PointBuyState();

            // The scenario's own package is the free base. A clan tier the player never chose is
            // the start type's floor, so gear and the caps below read a real standing
            state.OriginalClanTier = session.SelectedClanTier;
            if (session.SelectedClanTier <= 0 && settings != null)
                session.SelectedClanTier = Math.Max(0, settings.GetMinClanTier(session.SelectedStartType));

            state.OriginalGold = session.CustomGold;
            state.OriginalTroops = session.CustomTroops;
            state.OriginalInfluence = session.CustomInfluence;
            state.BaseGold = Steps.ResourceStep.EffectiveGold(session, settings);
            state.BaseTroops = Steps.ResourceStep.EffectiveTroops(session, settings);
            state.BaseInfluence = Steps.ResourceStep.EffectiveInfluence(session, settings);
            state.BaseCompanions = session.StartingCompanions;
            state.BaseWorkshops = session.StartingWorkshops;

            var range = settings?.GetGoldRange(session.SelectedStartType) ?? (500, 3000);
            state.GoldStep = Math.Max(1, (range.max - range.min) / PointBuyState.GoldSteps);

            session.PointBuy = state;
            RefreshCaps(session, settings, state);
            return state;
        }

        private static void RefreshCaps(CharacterCreationSession session, CSSettings? settings, PointBuyState state)
        {
            int tier = session.EffectiveClanTier;
            var caps = state.Caps;

            caps[PointBuyItem.Gold] = PointBuyState.GoldSteps;
            caps[PointBuyItem.Troops] = Math.Min(PointBuyState.GoldSteps,
                Math.Max(0, CharacterCreation.Menus.WarbandMenu.Ceiling(session) - state.BaseTroops) / PointBuyState.TroopStep);
            caps[PointBuyItem.Companion] = Math.Max(0, GameCaps.MaxCompanions(tier, session) - state.BaseCompanions);
            caps[PointBuyItem.Workshop] = Math.Max(0, GameCaps.MaxWorkshops(tier) - state.BaseWorkshops);
            caps[PointBuyItem.Influence] = CSSettings.UsesInfluence(session.SelectedStartType)
                ? PointBuyState.InfluenceSteps
                : 0;

            // One castle of the player's realm, only where the start has a realm and holds no fief already
            bool holdsFief = session.SelectedStartType is Models.StartType.Monarch or Models.StartType.LandedVassal
                or Models.StartType.RebelClan;
            caps[PointBuyItem.Land] = session.SelectedKingdom != null && !holdsFief ? 1 : 0;

            var range = settings?.GetEquipmentTierRange(session.SelectedStartType) ?? (0, 2);
            int baseTier = Steps.EquipmentStep.TierFor(session, settings, session.Bearing, includeBought: false);
            caps[PointBuyItem.GearTier] = Math.Max(0, range.max - baseTier);
        }

        /// <summary>Writes every bought step onto the session fields the apply steps already read.</summary>
        public static void Write(CharacterCreationSession session, CSSettings? settings)
        {
            var state = session.PointBuy;
            if (state == null) return;
            var budget = state.Budget;

            int gold = budget.Steps(PointBuyItem.Gold);
            session.CustomGold = gold > 0
                ? Math.Min(GameCaps.MaxGold, state.BaseGold + gold * state.GoldStep)
                : state.OriginalGold;

            int troops = budget.Steps(PointBuyItem.Troops);
            session.CustomTroops = troops > 0
                ? state.BaseTroops + troops * PointBuyState.TroopStep
                : state.OriginalTroops;

            int influence = budget.Steps(PointBuyItem.Influence);
            session.CustomInfluence = influence > 0
                ? Math.Min(GameCaps.MaxInfluence, state.BaseInfluence + influence * PointBuyState.InfluenceStep)
                : state.OriginalInfluence;

            session.StartingCompanions = state.BaseCompanions + budget.Steps(PointBuyItem.Companion);
            session.StartingWorkshops = state.BaseWorkshops + budget.Steps(PointBuyItem.Workshop);
        }

        // ----- The character pools: attribute points, focus points and skill levels -----

        public static IEnumerable<(string id, Func<int> live)> Stats(PointPool pool)
        {
            switch (pool)
            {
                case PointPool.Attribute:
                    return Attributes.All.Select(a => (a.StringId, (Func<int>)(() => Hero.MainHero?.GetAttributeValue(a) ?? 0)));
                case PointPool.Focus:
                    return Skills.All.Select(s => (s.StringId, (Func<int>)(() => Hero.MainHero?.HeroDeveloper?.GetFocus(s) ?? 0)));
                default:
                    return Skills.All.Select(s => (s.StringId, (Func<int>)(() => Hero.MainHero?.GetSkillValue(s) ?? 0)));
            }
        }

        private static Dictionary<string, int> Custom(CharacterCreationSession session, PointPool pool) => pool switch
        {
            PointPool.Attribute => session.CustomAttributes,
            PointPool.Focus => session.CustomFocus,
            _ => session.CustomSkillLevels
        };

        /// <summary>The most one stat of a pool can hold at all: the game's own cap for it.</summary>
        public static int StatCap(PointPool pool) => pool switch
        {
            PointPool.Attribute => GameCaps.MaxAttribute(),
            PointPool.Focus => GameCaps.MaxFocus(),
            _ => GameCaps.MaxSkillLevel()
        };

        public static int PoolTotal(CharacterCreationSession session, CSSettings? settings, PointPool pool)
        {
            var state = For(session, settings);
            state.Points ??= CharacterPointSource.Read();
            return state.Points.Total(pool);
        }

        /// <summary>Where a stat stood before anything was bought, remembered from the first look.</summary>
        public static int Floor(CharacterCreationSession session, CSSettings? settings, PointPool pool, string id,
            Func<int> live)
        {
            var floors = For(session, settings).Floors[pool];
            if (!floors.TryGetValue(id, out int floor)) floors[id] = floor = live();
            return floor;
        }

        public static int Held(CharacterCreationSession session, CSSettings? settings, PointPool pool, string id,
            Func<int> live)
        {
            int floor = Floor(session, settings, pool, id, live);
            return Custom(session, pool).TryGetValue(id, out int value) ? Math.Max(floor, value) : floor;
        }

        public static int PoolLeft(CharacterCreationSession session, CSSettings? settings, PointPool pool)
        {
            int spent = CharacterPoints.Spent(Stats(pool).Select(s =>
                (Floor(session, settings, pool, s.id, s.live), Held(session, settings, pool, s.id, s.live))));
            return CharacterPoints.Left(PoolTotal(session, settings, pool), spent);
        }

        /// <summary>
        ///     Sets one stat to the wanted value as far as its pool reaches and the game's cap
        ///     allows, never below where it started. A stat put back at its floor leaves no entry.
        /// </summary>
        public static void SetStat(CharacterCreationSession session, CSSettings? settings, PointPool pool, string id,
            Func<int> live, int wanted)
        {
            int floor = Floor(session, settings, pool, id, live);
            int current = Held(session, settings, pool, id, live);
            int value = CharacterPoints.Clamp(wanted, floor, current, StatCap(pool), PoolLeft(session, settings, pool));

            var custom = Custom(session, pool);
            if (value <= floor) custom.Remove(id);
            else custom[id] = value;
        }

        /// <summary>Changes what one item has bought to the wanted number of steps, as far as the points reach.</summary>
        public static void SetSteps(CharacterCreationSession session, CSSettings? settings, PointBuyItem item, int wanted)
        {
            var state = For(session, settings);
            while (state.Budget.Steps(item) < wanted && state.Budget.Buy(item)) { }
            while (state.Budget.Steps(item) > wanted && state.Budget.Sell(item)) { }
            Write(session, settings);
            For(session, settings);
        }

        public static void Toggle(CharacterCreationSession session, CSSettings? settings, PointBuyDrawback drawback)
        {
            var state = For(session, settings);
            state.Budget.Toggle(drawback);
            Write(session, settings);
        }

        /// <summary>Gives everything back, restoring the scenario's own figures.</summary>
        public static void Clear(CharacterCreationSession session, CSSettings? settings)
        {
            var state = session.PointBuy;
            if (state == null) return;
            state.Budget.Clear();
            Write(session, settings);
        }

        /// <summary>Forgets the purchases and puts the scenario's figures back, for a scenario change.</summary>
        public static void Abandon(CharacterCreationSession session)
        {
            var state = session.PointBuy;
            if (state == null) return;
            session.SelectedClanTier = state.OriginalClanTier;
            session.CustomGold = state.OriginalGold;
            session.CustomTroops = state.OriginalTroops;
            session.CustomInfluence = state.OriginalInfluence;
            session.StartingCompanions = state.BaseCompanions;
            session.StartingWorkshops = state.BaseWorkshops;
            session.PointBuy = null;
        }

        /// <summary>Sets aside what the other routes set, so the scenario alone is the free base.</summary>
        public static void Enter(CharacterCreationSession session)
        {
            session.HeldForOtherRoutes = new HeldSetup(session);
            new HeldSetup(new CharacterCreationSession()).WriteTo(session);
        }

        /// <summary>Forgets the Point-Buy setup and gives the other routes their own back.</summary>
        public static void Leave(CharacterCreationSession session)
        {
            session.PointBuy = null;
            (session.HeldForOtherRoutes ?? new HeldSetup(new CharacterCreationSession())).WriteTo(session);
            session.HeldForOtherRoutes = null;
        }

        /// <summary>
        ///     Gear tiers moved by what was bought and by the Worn Gear drawback. The caller clamps
        ///     the result to the start type's tier range.
        /// </summary>
        public static int GearTierShift(CharacterCreationSession session)
        {
            var state = session.PointBuy;
            if (state == null) return 0;
            return state.Budget.Steps(PointBuyItem.GearTier) - (state.Budget.Has(PointBuyDrawback.WornGear) ? 1 : 0);
        }
    }
}
