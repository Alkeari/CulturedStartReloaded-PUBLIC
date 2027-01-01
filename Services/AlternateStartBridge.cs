using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CulturedStartReloaded.Helpers;
using CulturedStartReloaded.Services.Application;
using HarmonyLib;
using TaleWorlds.CampaignSystem;

namespace CulturedStartReloaded.Services
{
    /// <summary>
    ///     The seam with Alternate Start. Its types are named as strings and never referenced, so without
    ///     it every lookup finds nothing and this stands down. Its own creation pages are switched off
    ///     (<see cref="PatchPages"/>) and its starts are offered on this mod's menus; the pick is queued
    ///     through its AlternateStartBehavior, which applies it on the first map tick.
    /// </summary>
    public static class AlternateStartBridge
    {
        public sealed record Offer(string Id, string Title, string Description, bool NeedsRealm);

        private const string Ns = "AlternateStart.";

#pragma warning disable BHA0003
        private static Type? Find(string name) => AccessTools.TypeByName(Ns + name);
#pragma warning restore BHA0003

        public static bool IsLoaded => Find("AlternateStartBehavior") != null;

        /// <summary>Whether its route has anything to show: loaded, allowed in this campaign mode, and a start enabled.</summary>
        public static bool IsOffered => Offers().Count > 0;

        /// <summary>Its enabled starts, read fresh from its settings, or none when it is absent or unreadable.</summary>
        public static IReadOnlyList<Offer> Offers()
        {
            try
            {
                var starts = Find("Starts");
                var settings = Find("StartSettings");
                if (starts == null || settings == null) return Array.Empty<Offer>();

                AccessTools.Method(settings, "Reload")?.Invoke(null, null);
                var current = AccessTools.Property(settings, "Current")?.GetValue(null) ?? AccessTools.Field(settings, "Current")?.GetValue(null);
                // Its own pages stay out of a story campaign unless its settings allow one.
                if (CSGameModeService.IsStoryMode() && current != null && Get(current.GetType(), current, "AllowStoryMode") is false)
                    return Array.Empty<Offer>();

                AccessTools.Method(starts, "Build")?.Invoke(null, new[] { current });

                var all = (System.Collections.IEnumerable?)AccessTools.Field(starts, "All")?.GetValue(null);
                if (all == null) return Array.Empty<Offer>();

                var offers = new List<Offer>();
                foreach (var def in all)
                {
                    var t = def.GetType();
                    if (!(bool)(AccessTools.Property(t, "Enabled")?.GetValue(def) ?? AccessTools.Field(t, "Enabled")?.GetValue(def) ?? false)) continue;
                    offers.Add(new Offer(
                        (string)Get(t, def, "Id")!,
                        Get(t, def, "Title")?.ToString() ?? "",
                        Get(t, def, "Description")?.ToString() ?? "",
                        (bool)(Get(t, def, "NeedsRealm") ?? false)));
                }
                return offers;
            }
            catch (Exception ex)
            {
                CSLogger.Error("AlternateStartBridge: reading Alternate Start's starts failed; none are offered.", ex is TargetInvocationException i ? i.InnerException ?? ex : ex);
                return Array.Empty<Offer>();
            }
        }

        private static object? Get(Type t, object o, string name) =>
            AccessTools.Property(t, name)?.GetValue(o) ?? AccessTools.Field(t, name)?.GetValue(o);

        /// <summary>Whether Alternate Start allows this realm for this start (it is open when the check cannot be made).</summary>
        public static bool RealmSuits(Kingdom kingdom, string startId)
        {
            try
            {
                var suits = AccessTools.Method(Find("CreationPages"), "RealmSuits");
                var def = AccessTools.Method(Find("Starts"), "Find")?.Invoke(null, new object[] { startId });
                return suits == null || def == null || (bool)suits.Invoke(null, new[] { kingdom, def })!;
            }
            catch (Exception ex)
            {
                CSLogger.Error("AlternateStartBridge: asking whether a realm suits a start failed; it is offered.", ex);
                return true;
            }
        }

        /// <summary>Queues the player's pick, as its own finish page does.</summary>
        public static void Queue(StartContext? context, string startId, string? realmId)
        {
            try
            {
                var behavior = AccessTools.Property(Find("AlternateStartBehavior"), "Instance")?.GetValue(null);
                var queue = behavior == null ? null : AccessTools.Method(behavior.GetType(), "QueueStart");
                if (queue == null)
                {
                    CSLogger.Warn("AlternateStartBridge: Alternate Start is loaded but its QueueStart is missing; the start was not queued.");
                    return;
                }
                queue.Invoke(behavior, new object?[] { startId, realmId });
                CSLogger.Info($"AlternateStartBridge: queued '{startId}' in '{realmId ?? "homeland"}'.");
            }
            catch (Exception ex)
            {
                CSLogger.Error("AlternateStartBridge: queueing the start failed.", ex is TargetInvocationException t ? t.InnerException ?? ex : ex);
                context?.Report.AddProblem("Alternate Start: the chosen start could not be queued");
            }
        }

        /// <summary>Switches off Alternate Start's own creation pages and its own queueing, so the player sees one start menu.</summary>
        public static void PatchPages(Harmony harmony, Type patchHost)
        {
            var pages = Find("CreationPages");
            if (pages == null) return;
            try
            {
                var skip = new HarmonyMethod(AccessTools.Method(patchHost, "Skip"));
                var added = 0;
                foreach (var name in new[] { "AfterInitializeContent", "OnCharacterCreationFinalize" })
                {
                    var target = AccessTools.Method(pages, name);
                    if (target == null)
                    {
                        CSLogger.Warn($"AlternateStartBridge: Alternate Start's {name} is missing; its pages may still show.");
                        continue;
                    }
                    harmony.Patch(target, prefix: skip);
                    added++;
                }
                CSLogger.Info($"AlternateStartBridge: {added} of Alternate Start's page hooks switched off.");
            }
            catch (Exception ex)
            {
                CSLogger.Error("AlternateStartBridge: switching off Alternate Start's pages failed.", ex);
            }
        }
    }
}
