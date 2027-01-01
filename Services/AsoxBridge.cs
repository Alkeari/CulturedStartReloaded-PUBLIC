using System;
using System.Collections.Generic;
using System.Reflection;
using CulturedStartReloaded.Helpers;
using CulturedStartReloaded.Services.Application;
using HarmonyLib;
using TaleWorlds.CampaignSystem;

namespace CulturedStartReloaded.Services
{
    /// <summary>
    ///     The seam with Advanced Starting Options Expanded. Its types are named as strings, so
    ///     without it every lookup finds nothing and this stands down. That mod reads its on/off
    ///     switches from the campaign's own start options (asox_*) and its figures from its MCM
    ///     settings, both at the end of creation, and sets the totals on the map a moment later.
    ///     The figures are lent to it for that read and put back, so the player's saved MCM
    ///     values are never changed.
    /// </summary>
    public static class AsoxBridge
    {
        private const string SettingsType = "AdvancedStartingOptionsExtended.StartingSettings";

        private static readonly List<(object Settings, PropertyInfo Property, object? Old)> Lent = new();

        public static bool IsLoaded => Settings() != null;

        /// <summary>Offered only where the game's start options exist for the mod to read.</summary>
        public static bool Offered =>
            IsLoaded && GameCompat.HasAdvancedStartOptions && !CSGameModeService.IsStoryMode();

        public static void Apply(StartContext context)
        {
            var bundle = context.Session.AsoxPick;
            if (bundle == AsoxBundle.None || !IsLoaded) return;

            try
            {
                var hero = context.Hero;
                var roster = TaleWorlds.CampaignSystem.Party.MobileParty.MainParty?.MemberRoster;
                var plan = AsoxOffer.For(bundle, hero.Gold, hero.Clan?.Tier ?? 0,
                    (int)(hero.Clan?.Influence ?? 0f), roster?.TotalRegulars ?? 0);
                if (plan.IsEmpty)
                {
                    CSLogger.Info("AsoxBridge: the start already gives more than the pick asks; nothing set.");
                    return;
                }

#pragma warning disable BHA0001
                var data = AccessTools.Property(typeof(Campaign), "AdvancedStartData")?.GetValue(Campaign.Current);
#pragma warning restore BHA0001
                var settings = Settings();
                if (data == null || settings == null)
                {
                    CSLogger.Warn("AsoxBridge: the campaign has no start options or the mod has no settings; nothing set.");
                    context.Report.AddProblem("Advanced Starting Options Expanded: its options were not available");
                    return;
                }

                bool done = true;
                if (plan.Children > 0) done &= Set(data, settings, "FamilyEnabled", true, ("ChildCount", plan.Children));
                if (plan.SkillLevel > 0)
                    done &= Set(data, settings, "PlayerSkillsEnabled", true,
                        ("PlayerSkillMin", plan.SkillLevel), ("PlayerSkillMax", plan.SkillLevel));
                if (plan.Gold is int gold) done &= Set(data, settings, "GoldEnabled", true, ("GoldTotal", gold));
                if (plan.ClanTier is int tier) done &= Set(data, settings, "ClanTierEnabled", true, ("ClanTierTotal", tier));
                if (plan.Influence is int influence) done &= Set(data, settings, "InfluenceEnabled", true, ("InfluenceTotal", influence));
                if (plan.Troops is int troops) done &= Set(data, settings, "TroopsEnabled", true, ("TroopTotal", troops));

                if (!done) context.Report.AddProblem("Advanced Starting Options Expanded: part of the pick could not be set");
                CSLogger.Info($"AsoxBridge: {bundle} handed to Advanced Starting Options Expanded.");
            }
            catch (Exception ex)
            {
                CSLogger.Error("AsoxBridge: setting Advanced Starting Options Expanded failed.", ex);
                context.Report.AddProblem("Advanced Starting Options Expanded: its options could not be set");
            }
        }

        /// <summary>Puts every lent figure back. Safe to call every tick.</summary>
        public static void Restore()
        {
            if (Lent.Count == 0) return;

            foreach (var (settings, property, old) in Lent)
            {
                try { property.SetValue(settings, old); }
                catch (Exception ex) { CSLogger.Error($"AsoxBridge: putting back {property.Name} failed.", ex); }
            }

            Lent.Clear();
        }

        private static bool Set(object data, object settings, string flag, bool on, params (string Name, int Value)[] figures)
        {
            var option = data.GetType().GetMethod("GetOption")?.Invoke(data, new object[] { "asox_" + flag });
            var value = option?.GetType().GetField("Value");
            if (value == null || value.FieldType != typeof(bool))
            {
                CSLogger.Warn($"AsoxBridge: the campaign holds no asox_{flag} option; skipped.");
                return false;
            }

            foreach (var (name, figure) in figures)
            {
                var property = AccessTools.Property(settings.GetType(), name);
                if (property == null || property.PropertyType != typeof(int))
                {
                    CSLogger.Warn($"AsoxBridge: the mod has no {name} setting; skipped.");
                    return false;
                }

                Lent.Add((settings, property, property.GetValue(settings)));
                property.SetValue(settings, figure);
            }

            value.SetValue(option, on);
            return true;
        }

        private static object? Settings()
        {
            try
            {
#pragma warning disable BHA0003
                var type = AccessTools.TypeByName(SettingsType);
#pragma warning restore BHA0003
                if (type == null) return null;
                return (AccessTools.Property(type, "Instance") ?? AccessTools.Property(type, "Current"))?.GetValue(null);
            }
            catch
            {
                return null;
            }
        }
    }
}
