using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TaleWorlds.Core;
using TaleWorlds.Core.ImageIdentifiers;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace CulturedStartReloaded.CharacterCreation.Editor
{
    /// <summary>
    ///     The mod's selection surfaces and questions: searchable option lists,
    ///     multi-selection lists, exact-number and free-text prompts, and
    ///     confirmations, all drawn in the mod's own palette. The game's own
    ///     inquiry stands in for each only when the mod's layer could not open,
    ///     so a question is never lost to a UI failure.
    /// </summary>
    public static class EditorPopups
    {
        /// <summary>A searchable list of labeled options; the pick returns its payload.</summary>
        public static void ShowOptions(string title, IReadOnlyList<(string Label, object? Payload)> options,
            Action<object?> onPick) =>
            ShowOptions(title, options.Select(o => new PickerOption(o.Label, o.Payload)).ToList(), onPick);

        /// <summary>A searchable list of options that may each carry a line saying what they are.</summary>
        public static void ShowOptions(string title, IReadOnlyList<PickerOption> options, Action<object?> onPick)
        {
            if (OptionPickerScreen.Open(title, options, false, picked =>
                {
                    if (picked.Count > 0) onPick(picked[0]);
                }, singleSelect: true, searchable: true, requireSelection: true))
                return;

            MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData(
                title,
                string.Empty,
                options.Select(o => new InquiryElement(o.Payload, o.Label, null, true, o.Detail ?? string.Empty))
                    .ToList(),
                true,
                1,
                1,
                new TextObject("{=CSR_CustomAmount_Confirm}Set").ToString(),
                new TextObject("{=CSR_Gear_Picker_Cancel}Never Mind").ToString(),
                selected =>
                {
                    if (selected == null || selected.Count == 0) return;
                    onPick(selected[0].Identifier);
                },
                _ => { },
                isSeachAvailable: true));
        }

        /// <summary>
        ///     A searchable list where several options can be chosen at once;
        ///     the pick returns every selected payload.
        /// </summary>
        public static void ShowMultiOptions(string title, string description,
            IReadOnlyList<(string Label, object? Payload)> options, Action<List<object?>> onPick)
        {
            var rows = options.Select(o => new PickerOption(o.Label, o.Payload)).ToList();
            if (OptionPickerScreen.Open(title, rows, true, picked =>
                {
                    if (picked.Count > 0) onPick(picked);
                }, description, searchable: true, requireSelection: true))
                return;

            var elements = Elements(options);
            MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData(
                title,
                description,
                elements,
                true,
                1,
                elements.Count,
                new TextObject("{=CSR_CustomAmount_Confirm}Set").ToString(),
                new TextObject("{=CSR_Gear_Picker_Cancel}Never Mind").ToString(),
                selected =>
                {
                    if (selected == null || selected.Count == 0) return;
                    onPick(selected.Select(e => (object?)e.Identifier).ToList());
                },
                _ => { },
                isSeachAvailable: true));
        }

        /// <summary>
        ///     The fallback item popup used when the armory picker screen cannot
        ///     open: searchable, with images, tier-tagged names, and stat hints.
        ///     The armory's own layer failing means the mod's layers cannot be
        ///     trusted either, so this one stays the game's.
        /// </summary>
        public static void ShowItems(string title, IReadOnlyList<ItemObject> items,
            Action<ItemPickChoice, ItemObject?> onPick, bool includeAutoOption = true,
            bool includeNoneOption = true)
        {
            var elements = new List<InquiryElement>();
            if (includeAutoOption)
                elements.Add(new InquiryElement("auto",
                    new TextObject("{=CSR_Editor_Quartermaster}Quartermaster's Pick").ToString(), null));
            if (includeNoneOption)
                elements.Add(new InquiryElement("none",
                    new TextObject("{=CSR_Picker_None}None").ToString(), null));

            foreach (var item in items)
                elements.Add(new InquiryElement(item, ItemLabel(item), new ItemImageIdentifier(item),
                    true, ItemHint(item)));

            MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData(
                title,
                new TextObject(
                        "{=CSR_Gear_Picker_Desc}Every qualifying item, highest tier first; search by name, class, or tier.")
                    .ToString(),
                elements,
                true,
                1,
                1,
                new TextObject("{=CSR_Gear_Picker_Confirm}Take It").ToString(),
                new TextObject("{=CSR_Gear_Picker_Cancel}Never Mind").ToString(),
                selected =>
                {
                    if (selected == null || selected.Count == 0) return;
                    switch (selected[0].Identifier)
                    {
                        case ItemObject item:
                            onPick(ItemPickChoice.Item, item);
                            break;
                        case "none":
                            onPick(ItemPickChoice.None, null);
                            break;
                        default:
                            onPick(ItemPickChoice.Auto, null);
                            break;
                    }
                },
                _ => { },
                isSeachAvailable: true));
        }

        /// <summary>An exact-number prompt with range validation.</summary>
        public static void ShowNumber(string title, int min, int max, Action<int> apply)
        {
            var prompt = new TextObject("{=CSR_Editor_NumberPrompt}Enter a whole number between {MIN} and {MAX}.");
            prompt.SetTextVariable("MIN", min);
            prompt.SetTextVariable("MAX", max);

            ShowPrompt(
                title,
                prompt.ToString(),
                null,
                new TextObject("{=CSR_CustomAmount_Confirm}Set").ToString(),
                new TextObject("{=CSR_Gear_Picker_Cancel}Never Mind").ToString(),
                input =>
                {
                    // Out-of-range entries snap to the nearest bound instead of
                    // being rejected; entries past even long range (int.TryParse
                    // FAILS on overflow, it does not clamp) snap by their sign.
                    // Every snap is announced, never silent.
                    var trimmed = input.Trim();
                    if (long.TryParse(trimmed, out long value))
                    {
                        int clamped = (int)Math.Max(min, Math.Min(max, value));
                        apply(clamped);
                        if (clamped != value)
                            AnnounceSnap(clamped, min, max);
                    }
                    else if (trimmed.Length > 0 && trimmed.TrimStart('-').All(char.IsDigit) &&
                             trimmed.TrimStart('-').Length > 0)
                    {
                        int clamped = trimmed.StartsWith("-", StringComparison.Ordinal) ? min : max;
                        apply(clamped);
                        AnnounceSnap(clamped, min, max);
                    }
                    else
                    {
                        InformationManager.DisplayMessage(new InformationMessage(
                            new TextObject("{=CSR_CustomAmount_Invalid}That is not a usable number.").ToString()));
                    }
                });
        }

        /// <summary>
        ///     A free-text name prompt, seeded with whatever is set now. An empty or
        ///     whitespace-only entry is treated as no answer and changes nothing,
        ///     so a stray Enter cannot blank a name.
        /// </summary>
        public static void ShowText(string title, string description, string? seed, Action<string> apply)
        {
            ShowPrompt(
                title,
                description,
                seed,
                new TextObject("{=CSR_Name_Confirm}Take It").ToString(),
                new TextObject("{=CSR_Gear_Picker_Cancel}Never Mind").ToString(),
                input =>
                {
                    var cleaned = Services.HeroNameGenerator.Clean(input);
                    if (cleaned != null) apply(cleaned);
                });
        }

        /// <summary>A text field seeded with <paramref name="seed" />; the affirmative hands back what was typed, never null.</summary>
        public static void ShowPrompt(string title, string description, string? seed, string affirmativeText,
            string negativeText, Action<string> onConfirm)
        {
            if (DialogScreen.Show(DialogVM.Prompt(title, description, seed, affirmativeText, negativeText, onConfirm)))
                return;

            InformationManager.ShowTextInquiry(new TextInquiryData(
                title,
                description,
                true,
                true,
                affirmativeText,
                negativeText,
                input => onConfirm(input ?? string.Empty),
                null,
                false,
                null,
                string.Empty,
                seed ?? string.Empty));
        }

        /// <summary>
        ///     A question with one or two answers. With no <paramref name="negativeText" /> it is a
        ///     notice with a single acknowledgment.
        /// </summary>
        public static void ShowConfirm(string title, string body, string affirmativeText, string? negativeText,
            Action onConfirm, Action? onDecline = null, bool destructive = false)
        {
            if (DialogScreen.Show(DialogVM.Confirm(title, body, affirmativeText, negativeText, onConfirm, onDecline,
                    destructive)))
                return;

            InformationManager.ShowInquiry(new InquiryData(
                title,
                body,
                true,
                negativeText != null,
                affirmativeText,
                negativeText ?? string.Empty,
                onConfirm,
                onDecline));
        }

        private static List<InquiryElement> Elements(IReadOnlyList<(string Label, object? Payload)> options) =>
            options.Select(o => new InquiryElement(o.Payload, o.Label, null)).ToList();

        private static void AnnounceSnap(int clamped, int min, int max)
        {
            var message = new TextObject(
                "{=CSR_CustomAmount_Snapped}Snapped to {VALUE}; the allowed range is {MIN} to {MAX}.");
            message.SetTextVariable("VALUE", clamped);
            message.SetTextVariable("MIN", min);
            message.SetTextVariable("MAX", max);
            InformationManager.DisplayMessage(new InformationMessage(message.ToString()));
        }

        /// <summary>
        ///     The tier number the game shows players: internal tiers run -1 to 5,
        ///     the user-facing scale runs 0 to 6.
        /// </summary>
        public static int DisplayTier(ItemObject item) => (int)item.Tier + 1;

        /// <summary>The player-facing class name of a weapon: usage first, raw class as fallback.</summary>
        public static string WeaponClassName(ItemObject item)
        {
            var choice = Services.GearQuery.ClassifyChoice(item);
            if (choice.HasValue)
                return Menus.WeaponClasses.ClassTitle(choice.Value);
            return SpacedName(item.PrimaryWeapon?.WeaponClass.ToString() ?? string.Empty);
        }

        public static string ItemLabel(ItemObject item)
        {
            if (item.HasWeaponComponent && item.PrimaryWeapon != null)
            {
                var label = new TextObject("{=CSR_Gear_ItemLabelClass}{ITEM_NAME} (Tier {TIER}, {CLASS})");
                label.SetTextVariable("ITEM_NAME", item.Name);
                label.SetTextVariable("TIER", DisplayTier(item));
                label.SetTextVariable("CLASS", WeaponClassName(item));
                return label.ToString();
            }

            var plain = new TextObject("{=CSR_Gear_ItemLabel}{ITEM_NAME} (Tier {TIER})");
            plain.SetTextVariable("ITEM_NAME", item.Name);
            plain.SetTextVariable("TIER", DisplayTier(item));
            return plain.ToString();
        }

        public static string ItemHint(ItemObject item)
        {
            var hint = new TextObject(
                "{=CSR_Gear_ItemHint}Tier {TIER} {TYPE}. Culture: {CULTURE}. Value: {VALUE} gold. Weight: {WEIGHT}.");
            hint.SetTextVariable("TIER", DisplayTier(item));
            hint.SetTextVariable("TYPE", SpacedName(item.ItemType.ToString()));
            hint.SetTextVariable("CULTURE", item.Culture?.Name?.ToString()
                ?? new TextObject("{=CSR_Gear_NoCulture}None").ToString());
            hint.SetTextVariable("VALUE", item.Value);
            hint.SetTextVariable("WEIGHT", item.Weight.ToString("0.#"));
            return hint.ToString();
        }

        /// <summary>
        ///     Everything the item's game data holds for its type, for Inspect (the picker row's
        ///     hover): the summary line, then requirement, armor, every weapon usage and mount stats.
        /// </summary>
        public static string ItemDetails(ItemObject item)
        {
            var lines = new List<string> { ItemHint(item) };

            if (item.Difficulty > 0 && item.RelevantSkill != null)
            {
                var req = new TextObject("{=CSR_Inspect_Requires}Requires {SKILL} {LEVEL}.");
                req.SetTextVariable("SKILL", item.RelevantSkill.Name);
                req.SetTextVariable("LEVEL", item.Difficulty);
                lines.Add(req.ToString());
            }

            var armor = item.ArmorComponent;
            if (armor != null)
            {
                var a = new TextObject(
                    "{=CSR_Inspect_Armor}Armor: head {HEAD}, body {BODY}, arms {ARMS}, legs {LEGS}. Material: {MATERIAL}.");
                a.SetTextVariable("HEAD", armor.HeadArmor);
                a.SetTextVariable("BODY", armor.BodyArmor);
                a.SetTextVariable("ARMS", armor.ArmArmor);
                a.SetTextVariable("LEGS", armor.LegArmor);
                a.SetTextVariable("MATERIAL", SpacedName(armor.MaterialType.ToString()));
                lines.Add(a.ToString());
                if (armor.SpeedBonus != 0 || armor.ManeuverBonus != 0 || armor.ChargeBonus != 0)
                {
                    var b = new TextObject(
                        "{=CSR_Inspect_HarnessBonus}Mount bonus: speed {SPEED}, maneuver {MANEUVER}, charge {CHARGE}.");
                    b.SetTextVariable("SPEED", armor.SpeedBonus);
                    b.SetTextVariable("MANEUVER", armor.ManeuverBonus);
                    b.SetTextVariable("CHARGE", armor.ChargeBonus);
                    lines.Add(b.ToString());
                }
            }

            var horse = item.HorseComponent;
            if (horse != null)
            {
                var h = new TextObject(
                    "{=CSR_Inspect_Mount}Mount: speed {SPEED}, maneuver {MANEUVER}, charge {CHARGE}, hit points {HP}.");
                h.SetTextVariable("SPEED", horse.Speed);
                h.SetTextVariable("MANEUVER", horse.Maneuver);
                h.SetTextVariable("CHARGE", horse.ChargeDamage);
                h.SetTextVariable("HP", horse.HitPoints + horse.HitPointBonus);
                lines.Add(h.ToString());
            }

            var weapons = item.WeaponComponent?.Weapons;
            if (weapons != null)
            {
                foreach (var w in weapons)
                {
                    var head = new TextObject("{=CSR_Inspect_Usage}{CLASS}: length {LENGTH}, handling {HANDLING}.");
                    head.SetTextVariable("CLASS", SpacedName(w.WeaponClass.ToString()));
                    head.SetTextVariable("LENGTH", w.WeaponLength);
                    head.SetTextVariable("HANDLING", w.Handling);
                    var parts = new List<string> { head.ToString() };

                    if (w.SwingDamage > 0)
                    {
                        var s = new TextObject("{=CSR_Inspect_Swing}Swing {DAMAGE} {TYPE}, speed {SPEED}.");
                        s.SetTextVariable("DAMAGE", w.SwingDamage);
                        s.SetTextVariable("TYPE", w.SwingDamageType.ToString());
                        s.SetTextVariable("SPEED", w.SwingSpeed);
                        parts.Add(s.ToString());
                    }
                    if (w.ThrustDamage > 0 && !w.IsRangedWeapon)
                    {
                        var t = new TextObject("{=CSR_Inspect_Thrust}Thrust {DAMAGE} {TYPE}, speed {SPEED}.");
                        t.SetTextVariable("DAMAGE", w.ThrustDamage);
                        t.SetTextVariable("TYPE", w.ThrustDamageType.ToString());
                        t.SetTextVariable("SPEED", w.ThrustSpeed);
                        parts.Add(t.ToString());
                    }
                    if (w.IsRangedWeapon)
                    {
                        var m = new TextObject(
                            "{=CSR_Inspect_Missile}Missile {DAMAGE} {TYPE}, missile speed {SPEED}, draw speed {DRAW}, accuracy {ACCURACY}.");
                        m.SetTextVariable("DRAW", w.ThrustSpeed);
                        m.SetTextVariable("DAMAGE", w.MissileDamage);
                        m.SetTextVariable("TYPE", w.ThrustDamageType.ToString());
                        m.SetTextVariable("SPEED", w.MissileSpeed);
                        m.SetTextVariable("ACCURACY", w.Accuracy);
                        parts.Add(m.ToString());
                    }
                    if (w.BodyArmor > 0)
                    {
                        var ar = new TextObject("{=CSR_Inspect_WeaponArmor}Armor {ARMOR}.");
                        ar.SetTextVariable("ARMOR", w.BodyArmor);
                        parts.Add(ar.ToString());
                    }
                    if (w.MaxDataValue > 0)
                    {
                        var key = w.IsShield
                            ? "{=CSR_Inspect_ShieldHp}Hit points {VALUE}."
                            : w.IsConsumable
                                ? "{=CSR_Inspect_Ammo}Ammo {VALUE}."
                                : "{=CSR_Inspect_DataValue}Capacity {VALUE}.";
                        var d = new TextObject(key);
                        d.SetTextVariable("VALUE", w.MaxDataValue);
                        parts.Add(d.ToString());
                    }
                    if (w.IsShield && w.SwingSpeed > 0)
                    {
                        var sp = new TextObject("{=CSR_Inspect_ShieldSpeed}Speed {SPEED}.");
                        sp.SetTextVariable("SPEED", w.SwingSpeed);
                        parts.Add(sp.ToString());
                    }
                    var properties = WeaponProperties(w);
                    if (properties.Count > 0)
                    {
                        var pr = new TextObject("{=CSR_Inspect_Properties}Properties: {LIST}.");
                        pr.SetTextVariable("LIST", string.Join(", ", properties));
                        parts.Add(pr.ToString());
                    }
                    lines.Add(string.Join(" ", parts));
                }
            }

            return string.Join("\n", lines);
        }

        // The game's own tooltip labels for a weapon's properties (shield bonus, knock down, dismount, hook,
        // crush through, one- or two-handed only), in the player's language. The helper's tuple type has
        // changed across game versions, so it is called and read by reflection; a version without it adds none.
        private static readonly System.Reflection.MethodInfo? FlagDetails =
            HarmonyLib.AccessTools.Method(typeof(TaleWorlds.CampaignSystem.ViewModelCollection.CampaignUIHelper),
                "GetWeaponFlagDetails");

        private static List<string> WeaponProperties(WeaponComponentData w)
        {
            var names = new List<string>();
            try
            {
                if (FlagDetails?.Invoke(null, new object?[] { w.WeaponFlags, null }) is System.Collections.IEnumerable details)
                    foreach (var entry in details)
                    {
                        var text = entry?.GetType().GetField("Item2")?.GetValue(entry)
                                   ?? entry?.GetType().GetProperty("Item2")?.GetValue(entry);
                        var shown = text?.ToString();
                        if (!string.IsNullOrEmpty(shown)) names.Add(shown!);
                    }
                // Couching and bracing are told by the usage's description id, as the game's tooltip tells them.
                var usage = w.WeaponDescriptionId ?? string.Empty;
                if (usage.IndexOf("couch", StringComparison.OrdinalIgnoreCase) >= 0)
                    names.Add(GameTexts.FindText("str_inventory_flag_couchable").ToString());
                if (usage.IndexOf("bracing", StringComparison.OrdinalIgnoreCase) >= 0)
                    names.Add(GameTexts.FindText("str_inventory_flag_braceable").ToString());
            }
            catch (Exception ex)
            {
                Services.CSLogger.Error("Inspect: reading the weapon's properties failed.", ex);
            }
            return names;
        }

        public static string SpacedName(string pascalCase)
        {
            return Regex.Replace(pascalCase, "(?<=[a-z])(?=[A-Z])", " ");
        }
    }
}
