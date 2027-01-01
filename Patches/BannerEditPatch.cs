using System;
using System.Linq;
using System.Reflection;
using CulturedStartReloaded.Services;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace CulturedStartReloaded.Patches
{
    /// <summary>
    ///     Once the player rules, <see cref="Clan.Banner"/> answers with the realm banner, and the
    ///     game's banner editor writes that object in place. Its Done then stores colors only, and
    ///     for a clan that already has a kingdom it stores the clan's old background color rather
    ///     than the one just painted. The realm's banner colors stay whatever was written when the
    ///     crown was taken, which is the character's colors, and the next refresh paints both
    ///     banners back to those. The clan's own banner is a separate copy from that moment, so an
    ///     edit of one leaves the other showing the previous design.
    ///
    ///     A confirmed edit is copied onto both, and the realm's banner colors become the colors
    ///     just painted, so a later refresh has nothing older to put back.
    /// </summary>
    [HarmonyPatch(typeof(Clan), nameof(Clan.UpdateBannerColor))]
    public static class BannerEditPatch
    {
        private static bool _keeping;

        [HarmonyPrefix]
        public static void Prefix(Clan __instance, out uint __state)
        {
            __state = 0;
            try
            {
                __state = __instance.Color;
            }
            catch (Exception)
            {
                // The clan's color is only read to recognize the game's own Done below.
            }
        }

        [HarmonyPostfix]
        public static void Postfix(Clan __instance, uint backgroundColor, uint __state)
        {
            if (_keeping || __instance != PlayerClan()) return;

            // The game's Done passes the clan's old color, or the color just painted. Any other
            // color is another mod setting the banner colors on purpose (Diplomacy; not Heraldry
            // Studio, Banner Color Persistence all call this), and that call is left as made.
            uint painted = __instance.Banner?.GetPrimaryColor() ?? backgroundColor;
            if (backgroundColor != painted && backgroundColor != __state) return;

            _keeping = true;
            try
            {
                KeepTheConfirmedBanner(__instance);
            }
            catch (Exception ex)
            {
                CSLogger.Error("BannerEdit: keeping the edited banner failed.", ex);
            }
            finally
            {
                _keeping = false;
            }
        }

        private static void KeepTheConfirmedBanner(Clan clan)
        {
            var shown = clan.Banner;
            if (shown == null) return;

            // BannerCode and the tableau stay on the key from before the edit unless the
            // banner is deserialized again, so readers keep drawing the previous design.
            string key = shown.Serialize();
            shown.Deserialize(key);

            var own = clan.ClanOriginalBanner;
            if (own != null && !ReferenceEquals(own, shown))
                own.Deserialize(key);

            uint background = shown.GetPrimaryColor();
            uint icon = shown.GetFirstIconColor();
            clan.UpdateBannerColor(background, icon);

            var kingdom = clan.Kingdom;
            if (kingdom == null || kingdom.RulingClan != clan)
            {
                MarkDirty(clan);
                CSLogger.Info("BannerEdit: the clan banner keeps the edit.");
                return;
            }

            if (kingdom.Banner != null && !ReferenceEquals(kingdom.Banner, shown))
                kingdom.Banner.Deserialize(key);

            SetKingdomBannerColor(kingdom, nameof(Kingdom.PrimaryBannerColor), background);
            SetKingdomBannerColor(kingdom, nameof(Kingdom.SecondaryBannerColor), icon);
            clan.Color = background;
            clan.Color2 = icon;

            foreach (var house in kingdom.Clans.ToList())
            {
                if (house == clan) continue;
                house.Banner?.ChangePrimaryColor(background);
                house.Banner?.ChangeIconColors(icon);
                MarkDirty(house);
            }

            MarkDirty(clan);
            CSLogger.Info("BannerEdit: the realm banner keeps the edit.");
        }

        private static void SetKingdomBannerColor(Kingdom kingdom, string property, uint value)
        {
            typeof(Kingdom).GetProperty(property, BindingFlags.Instance | BindingFlags.Public)
                ?.SetValue(kingdom, value);
        }

        private static void MarkDirty(Clan clan)
        {
            foreach (var component in clan.WarPartyComponents)
                component.Party?.SetVisualAsDirty();
        }

        private static Clan? PlayerClan()
        {
            try
            {
                return Campaign.Current != null ? Clan.PlayerClan : null;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }

    /// <summary>
    ///     The refresh that follows a kingdom change, and the one that runs when a save loads,
    ///     paints a ruling clan's banner from the realm's banner colors. Those stay at the
    ///     character's colors from the moment the crown was taken, so a banner edited since
    ///     then is painted back. The ruling player's banner is left as it was saved, and so is
    ///     the banner of a player clan with no realm once its stored colors match it.
    /// </summary>
    [HarmonyPatch(typeof(Clan), "UpdateBannerColorsAccordingToKingdom")]
    public static class RulingBannerRepaintPatch
    {
        // Private to the game, so read by name; a game version without one leaves the repaint alone.
        private static object? StoredColor(Clan clan, string property)
        {
            return AccessTools.Property(typeof(Clan), property)?.GetValue(clan);
        }

        [HarmonyPrefix]
        public static bool Prefix(Clan __instance)
        {
            try
            {
                if (Campaign.Current == null || __instance != Clan.PlayerClan) return true;
                var kingdom = __instance.Kingdom;
                if (kingdom == null)
                {
                    // A clan with no realm is repainted from its stored colors, and the game
                    // writes the one stored background over both background colors, which
                    // flattens a banner painted with two. When the stored colors are already
                    // the painted ones there is nothing to apply, so the banner is left as it is.
                    var own = __instance.Banner;
                    if (own == null
                        || !(StoredColor(__instance, "BannerBackgroundColorPrimary") is uint background)
                        || !(StoredColor(__instance, "BannerIconColor") is uint icon)
                        || background != own.GetPrimaryColor()
                        || icon != own.GetFirstIconColor())
                        return true;

                    foreach (var component in __instance.WarPartyComponents)
                        component.Party?.SetVisualAsDirty();
                    return false;
                }

                if (kingdom.RulingClan != __instance) return true;

                // The realm's banner colors match the banner as painted from the moment an edit is
                // confirmed. When they differ, another mod has changed the realm's colors since
                // (Diplomacy offers that), and the game's repaint is what applies them.
                var banner = __instance.Banner;
                if (banner == null
                    || kingdom.PrimaryBannerColor != banner.GetPrimaryColor()
                    || kingdom.SecondaryBannerColor != banner.GetFirstIconColor())
                    return true;

                foreach (var component in __instance.WarPartyComponents)
                    component.Party?.SetVisualAsDirty();
                return false;
            }
            catch (Exception ex)
            {
                CSLogger.Error("BannerEdit: skipping the realm repaint of the player's banner failed.", ex);
                return true;
            }
        }
    }
}
