using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using HarmonyLib;
using TaleWorlds.CampaignSystem.ViewModelCollection;
using TaleWorlds.CampaignSystem.ViewModelCollection.CharacterCreation;
using TaleWorlds.Core;

namespace CulturedStartReloaded.Services
{
    /// <summary>
    ///     Gives the game's text table a value from module load until the game sets its own.
    ///     CampaignUIHelper reads GameTexts in its static initializer and declares no static
    ///     constructor, so the runtime may run that initializer as soon as code touching it is
    ///     compiled. A mod that patches one of its methods while modules load (Harvest and
    ///     Production does) has it run then, with no table, and the failure is cached for the
    ///     whole session: every later use rethrows it, and the first is building character
    ///     creation's narrative stage, which leaves the screen ticking a finished face generator
    ///     view. Game.Initialize replaces this table with its own, so a game is never left on it.
    /// </summary>
    internal static class EarlyGameTexts
    {
        public static void EnsureTable()
        {
            try
            {
                var field = typeof(GameTexts).GetField("_gameTextManager",
                    BindingFlags.Static | BindingFlags.NonPublic);
                if (field == null || field.GetValue(null) != null) return;

                var manager = new GameTextManager();
                try
                {
                    manager.LoadGameTexts();
                }
                catch (Exception ex)
                {
                    CSLogger.Warn("EarlyGameTexts: module texts could not be read this early; an empty table stands in. " + ex.Message);
                }

                GameTexts.Initialize(manager);
                CSLogger.Info("EarlyGameTexts: the game text table is set until the game sets its own.");
            }
            catch (Exception ex)
            {
                CSLogger.Error("EarlyGameTexts: setting the early text table failed.", ex);
            }
            InitializeHelper("module load");
        }

        /// <summary>
        ///     Runs CampaignUIHelper's static initializer now, while a text table is set, so no mod
        ///     loading after this one can run it without one. If it already failed, a mod that loaded
        ///     earlier ran it; the log names every mod patching CampaignUIHelper so the cause is read
        ///     from the log rather than guessed.
        /// </summary>
        public static void InitializeHelper(string when)
        {
            try
            {
                RuntimeHelpers.RunClassConstructor(typeof(CampaignUIHelper).TypeHandle);
                CSLogger.Info("EarlyGameTexts: CampaignUIHelper initialized cleanly at " + when + ".");
            }
            catch (Exception ex)
            {
                CSLogger.Error("EarlyGameTexts: CampaignUIHelper was already broken at " + when +
                               "; a mod loaded before this one ran its initializer with no text table. Patch owners: " +
                               PatchOwners(), ex);
                RecoverBrokenHelper();
            }
        }

        private static bool _recovered;

        /// <summary>
        ///     A type whose static initializer threw cannot be initialized again: the runtime caches the
        ///     failure and rethrows it from every static field read. Character creation's stat panel reads
        ///     two comparer fields of CampaignUIHelper in its constructor, so with the type broken the
        ///     whole screen failed. Those two fields hold nothing but a stateless nested comparer, so the
        ///     constructor is rewritten to build its own instead of reading the field; constructing a
        ///     nested type does not touch the broken one. Only runs when the initializer is broken.
        /// </summary>
        private static void RecoverBrokenHelper()
        {
            if (_recovered) return;
            _recovered = true;
            try
            {
                var transpiler = new HarmonyMethod(typeof(EarlyGameTexts).GetMethod(nameof(UseOwnComparers), BindingFlags.Static | BindingFlags.NonPublic));
                var harmony = new Harmony("mod.bannerlord.culturedstartreloaded.helperrecovery");
                var patched = 0;
                foreach (var type in new[] { typeof(CharacterCreationGainedPropertiesVM), typeof(CharacterCreationGainGroupItemVM) })
                {
                    foreach (var ctor in type.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                    {
                        harmony.Patch(ctor, transpiler: transpiler);
                        patched++;
                    }
                }
                if (patched == 0) { CSLogger.Warn("EarlyGameTexts: recovery found no stat panel constructor."); return; }
                CSLogger.Info("EarlyGameTexts: the stat panel now builds its own comparers, so character creation opens despite the broken initializer.");
            }
            catch (Exception ex)
            {
                CSLogger.Error("EarlyGameTexts: recovering from the broken initializer failed.", ex);
            }
        }

        /// <summary>
        ///     Replaces each read of a CampaignUIHelper static field whose type is a nested class with a
        ///     public parameterless constructor by a new instance of that type.
        /// </summary>
        private static IEnumerable<CodeInstruction> UseOwnComparers(IEnumerable<CodeInstruction> instructions)
        {
            foreach (var instruction in instructions)
            {
                if (instruction.opcode == OpCodes.Ldsfld && instruction.operand is FieldInfo field &&
                    field.DeclaringType == typeof(CampaignUIHelper) && field.FieldType.IsNestedPublic)
                {
                    var own = field.FieldType.GetConstructor(Type.EmptyTypes);
                    if (own != null)
                    {
                        yield return new CodeInstruction(OpCodes.Newobj, own) { labels = instruction.labels, blocks = instruction.blocks };
                        continue;
                    }
                }
                if ((instruction.opcode == OpCodes.Call || instruction.opcode == OpCodes.Callvirt) && instruction.operand is MethodInfo method &&
                    method.DeclaringType == typeof(CampaignUIHelper) && method.Name == "GetIsNavalSkill")
                {
                    yield return new CodeInstruction(OpCodes.Call, typeof(EarlyGameTexts).GetMethod(nameof(IsNavalSkill), BindingFlags.Static | BindingFlags.NonPublic))
                        { labels = instruction.labels, blocks = instruction.blocks };
                    continue;
                }
                yield return instruction;
            }
        }

        // CampaignUIHelper.GetIsNavalSkill reads a static list of the broken type, so the group panel calls this instead.
        private static bool IsNavalSkill(SkillObject skill)
        {
            var id = skill?.StringId;
            return string.Equals(id, "Mariner", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(id, "Boatswain", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(id, "Shipmaster", StringComparison.OrdinalIgnoreCase);
        }

        public static string PatchOwners()
        {
            try
            {
                var owners = Harmony.GetAllPatchedMethods()
                    .Where(m => m.DeclaringType == typeof(CampaignUIHelper))
                    .Select(m =>
                    {
                        var info = Harmony.GetPatchInfo(m);
                        return m.Name + "=" + string.Join("+", info?.Owners ?? Enumerable.Empty<string>());
                    })
                    .ToList();
                return owners.Count == 0 ? "none" : string.Join(", ", owners);
            }
            catch (Exception ex)
            {
                return "unreadable (" + ex.Message + ")";
            }
        }

        /// <summary>
        ///     The one initializer field read from the table, set again from the game's own table once
        ///     the game has one, so the early table never leaves a stand-in label behind.
        /// </summary>
        public static void RefreshHelperTexts()
        {
            try
            {
                var field = typeof(CampaignUIHelper).GetField("_partyMoraleStr", BindingFlags.Static | BindingFlags.NonPublic);
                if (field != null)
                    field.SetValue(null, GameTexts.FindText("str_party_morale"));
            }
            catch (Exception ex)
            {
                CSLogger.Warn("EarlyGameTexts: refreshing CampaignUIHelper's text failed. " + ex.Message);
            }
        }
    }
}
