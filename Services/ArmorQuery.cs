using System;
using System.Collections.Generic;
using System.Linq;
using CulturedStartReloaded.CharacterCreation.Session;
using CulturedStartReloaded.Models;
using CulturedStartReloaded.Services.Application.Steps;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Core;
using TaleWorlds.ObjectSystem;

namespace CulturedStartReloaded.Services
{
    /// <summary>
    ///     Item lookups for armor, mount, outfit, and banner pickers: live database
    ///     queries so DLC and modded items qualify automatically, sorted highest
    ///     tier first then highest value, mounts gated by actual riding skill.
    /// </summary>
    public static class ArmorQuery
    {
        public static ItemObject.ItemTypeEnum? ItemTypeForSlot(EquipmentIndex slot) => slot switch
        {
            EquipmentIndex.Head => ItemObject.ItemTypeEnum.HeadArmor,
            EquipmentIndex.Body => ItemObject.ItemTypeEnum.BodyArmor,
            EquipmentIndex.Leg => ItemObject.ItemTypeEnum.LegArmor,
            EquipmentIndex.Gloves => ItemObject.ItemTypeEnum.HandArmor,
            EquipmentIndex.Cape => ItemObject.ItemTypeEnum.Cape,
            EquipmentIndex.Horse => ItemObject.ItemTypeEnum.Horse,
            EquipmentIndex.HorseHarness => ItemObject.ItemTypeEnum.HorseHarness,
            _ => null
        };

        /// <summary>
        ///     Every qualifying item for the slot and outfit kind. Stealth prefers
        ///     stealth-flagged items and falls back to civilian ones; mounts are
        ///     limited to what the character's riding skill can actually ride.
        /// </summary>
        /// <summary>True when the outfit kind has this slot at all (stealth has no mounts).</summary>
        public static bool SlotAllowed(EquipmentIndex slot, OutfitKind kind)
        {
            if (kind == OutfitKind.Stealth &&
                slot is EquipmentIndex.Horse or EquipmentIndex.HorseHarness)
                return false;
            return true;
        }

        /// <summary>
        ///     Whether a wearer of this sex may put the item on. The game marks gendered clothing
        ///     NotUsableByMale or NotUsableByFemale (25 SandBoxCore dresses on v1.4.8) and its
        ///     inventory refuses the mismatch, so a draw that ignored the flags put men in dresses.
        ///     Null asks for no check.
        /// </summary>
        public static bool FitsWearer(ItemObject item, bool? isFemale) =>
            SexFit.Fits(SexFit.NotUsableByMale(item.StringId, (item.ItemFlags & ItemFlags.NotUsableByMale) != 0),
                SexFit.NotUsableByFemale(item.StringId, (item.ItemFlags & ItemFlags.NotUsableByFemale) != 0)
                || isFemale == true && BareOnWomen(item), isFemale);

        private static readonly Dictionary<string, bool> BareCache = new();

        /// <summary>
        ///     A body piece that shows the skin and names a woman's variant the engine does not have:
        ///     the game's own flags miss these, and a woman in one renders naked.
        /// </summary>
        private static bool BareOnWomen(ItemObject item)
        {
            var armor = item.ArmorComponent;
            if (armor == null || item.ItemType != ItemObject.ItemTypeEnum.BodyArmor) return false;
            string? name = item.MultiMeshName;
            if (string.IsNullOrEmpty(name)) return false;
            // a piece made for women is never barred from them, whatever its meshes say
            if (SexFit.NotUsableByMale(item.StringId, (item.ItemFlags & ItemFlags.NotUsableByMale) != 0)) return false;
            lock (BareCache)
                if (BareCache.TryGetValue(item.StringId, out var known)) return known;
            bool exists = true;
            try { exists = TaleWorlds.Engine.MetaMesh.GetCopy(name + "_female", false, true) != null; }
            catch (Exception e) { CSLogger.Warn($"ArmorQuery: could not read {name}_female: {e.Message}"); }
            bool bare = SexFit.BareOnWomen((armor.MeshesMask & SkinMask.BodyVisible) != 0,
                armor.MultiMeshHasGenderVariations, exists);
            if (bare) CSLogger.Info($"ArmorQuery: {item.StringId} has no woman's mesh and shows the skin; kept off women.");
            lock (BareCache) BareCache[item.StringId] = bare;
            return bare;
        }

        /// <summary>The player character's sex while it is being created, or null before one exists.</summary>
        public static bool? PlayerIsFemale => CharacterObject.PlayerCharacter?.IsFemale;

        public static List<ItemObject> QualifyingItems(EquipmentIndex slot, CultureObject? culture,
            int targetTier, CharacterCreationSession session, OutfitKind kind = OutfitKind.Battle,
            ItemObject? mount = null, bool? isFemale = null)
        {
            var itemType = ItemTypeForSlot(slot);
            if (itemType == null || !SlotAllowed(slot, kind)) return new List<ItemObject>();

            int ridingSkill = slot == EquipmentIndex.Horse
                ? NarrativeStep.ExpectedSkillValue(session, DefaultSkills.Riding)
                : int.MaxValue;

            var candidates = MBObjectManager.Instance.GetObjectTypeList<ItemObject>()
                .Where(i => i.ItemType == itemType.Value && !GameCompat.IsUniqueItem(i) && !i.IsCraftedByPlayer)
                .Where(i => i.Difficulty <= 0 || slot != EquipmentIndex.Horse || i.Difficulty <= ridingSkill)
                .Where(i => FitsWearer(i, isFemale))
                .ToList();

            // Battle takes anything; civilian takes civilian-flagged items only.
            // Stealth takes stealth-flagged items and civilian-legal ones together:
            // ItemFlags.Stealth is base game, carried by 96 SandBoxCore items on
            // v1.5.2 with 8 more from War Sails, but those 96 lean heavily to armor,
            // so the flag alone left slots with nothing to put in them.
            if (kind == OutfitKind.Civilian)
                candidates = candidates.Where(i => i.IsCivilian).ToList();
            else if (kind == OutfitKind.Stealth)
                candidates = candidates
                    .Where(i => i.IsCivilian || VersionedGameApi.IsStealthGear(i))
                    .ToList();

            // Every picker sorts the same way, best first: highest tier, then highest
            // value within a tier. Stealth briefly sorted by weight instead, which
            // stood the list on its head against every other tab.
            // A harness belongs to one kind of animal, and the game refuses the pairing the
            // moment a player opens the inventory, so the list never offers one that does not fit
            if (slot == EquipmentIndex.HorseHarness && mount != null)
                candidates = MountFit.FittingHarnesses(mount, candidates);

            return OfficialItemRegistry.FilterAllowed(candidates
                .OrderByDescending(i => (int)i.Tier)
                .ThenByDescending(i => i.Value)
                .ThenBy(i => i.Name?.ToString() ?? i.StringId, StringComparer.OrdinalIgnoreCase)
                .ToList());
        }

        /// <summary>
        ///     Whether a glove or boot can be worn with the body armor, judged from the two items themselves. A glove
        ///     must not collide with the sleeve (<see cref="GearPairing.GloveFits"/>) and must leave no gap. A boot
        ///     must leave no gap and not be a greave on one leg only. Boots that meet the hem are not refused: one that
        ///     hides the legs must run up under it, and refusing those left nearly every outfit the same slipper.
        ///     No piece is judged as <see cref="CoversBody"/> judges it.
        ///     Any other slot, or a body armor whose box the engine cannot read, answers true.
        /// </summary>
        public static bool FitsBody(EquipmentIndex slot, ItemObject? body, ItemObject? piece, bool female)
        {
            if (body == null || piece == null || (slot != EquipmentIndex.Gloves && slot != EquipmentIndex.Leg))
                return CoversBody(slot, body, piece, female);
            if (MeshBox(body, female) is not { } b) return true;
            if (MeshBox(piece, female) is not { } p) return false;
            // a greave on one leg only leaves the other leg showing what is under it, whatever the flags say
            if (slot == EquipmentIndex.Leg)
                return BootCovers(body, b, piece, p.LegTop) && p.MaxZ - p.LegTop <= OneSidedBootLimit;
            return (Sleeve(body, female) is { Slim: true }
                    || GearPairing.GloveFits(b.MinZ, b.MaxZ, body.ArmorComponent?.ArmArmor ?? 0, p.MaxZ, p.MinZ))
                   && Reaches(body, p, female);
        }

        /// <summary>
        ///     The second choice when nothing passes <see cref="FitsBody"/>: a glove or boot that leaves no bare
        ///     gap beside the body armor, even if it runs up under the sleeve or hem. A bare gap shows air where
        ///     the arm or leg should be, which is worse than a boot shaft under a coat (vanilla troops wear hosen
        ///     under long coats). An empty boot slot is judged too, since bare feet under a short armor that hides
        ///     the body have no thighs. Any other slot, or a body armor whose box cannot be read, answers true; a
        ///     glove or boot the engine has no mesh for answers false, since it would draw nothing there.
        /// </summary>
        public static bool CoversBody(EquipmentIndex slot, ItemObject? body, ItemObject? piece, bool female)
        {
            if (body == null || (slot != EquipmentIndex.Gloves && slot != EquipmentIndex.Leg)) return true;
            if (MeshBox(body, female) is not { } b) return true;
            if (piece == null) return slot == EquipmentIndex.Gloves || BootCovers(body, b, null, 0f);
            if (MeshBox(piece, female) is not { } p) return false;
            return slot == EquipmentIndex.Gloves ? Reaches(body, p, female) : BootCovers(body, b, piece, p.LegTop);
        }

        /// <summary>
        ///     The last word on gloves and boots once a hero is dressed, over the battle, civilian and stealth sets.
        ///     Any that cannot be worn with the body armor, from a role loadout, a template or a draw that found
        ///     nothing, is swapped for a fitting piece of the nearest tier, the hero's culture preferred, and taken
        ///     off when every piece would leave a gap (<see cref="GearPairing.Settle{T}"/>). Where bare feet would
        ///     leave one too, boots are put on, or the body armor is swapped if none go with it. A slot the player or
        ///     the Start Editor named exactly (<paramref name="chosen"/>) is never changed; where such a glove or
        ///     boot leaves a gap beside a body armor the player did not name, the body armor is swapped instead.
        ///     <paramref name="civilianOnly"/> keeps the battle set to town clothes, for a child.
        ///     Returns how many pieces changed.
        /// </summary>
        public static int PairGlovesAndBootsWithBody(Hero hero,
            ICollection<(OutfitKind Kind, EquipmentIndex Slot)>? chosen = null, bool civilianOnly = false)
        {
            if (hero == null) return 0;
            return PairSet(hero, hero.BattleEquipment, OutfitKind.Battle, chosen, civilianOnly)
                   + PairSet(hero, hero.CivilianEquipment, OutfitKind.Civilian, chosen, true)
                   + PairSet(hero, VersionedGameApi.StealthEquipment(hero), OutfitKind.Stealth, chosen, false);
        }

        // Boots first: they can change the body armor, which the gloves are then judged against
        private static readonly EquipmentIndex[] PairedSlots = { EquipmentIndex.Leg, EquipmentIndex.Gloves };

        private static int PairSet(Hero hero, Equipment? set, OutfitKind kind,
            ICollection<(OutfitKind Kind, EquipmentIndex Slot)>? chosen, bool civilianOnly)
        {
            if (set?[EquipmentIndex.Body].Item is not { } body) return 0;

            bool Chosen(EquipmentIndex slot) => chosen?.Contains((kind, slot)) == true;
            bool female = hero.IsFemale;
            string? culture = hero.Culture?.StringId;
            int changed = 0;

            // Another body armor that leaves no gap beside the slots that must stay as they are
            bool SwapBody(Func<EquipmentIndex, bool> kept)
            {
                if (Chosen(EquipmentIndex.Body)) return false;
                var other = GearPairing.Replacement(Piece(body), PiecesFor(EquipmentIndex.Body, female, kind, civilianOnly), culture,
                    p => MeshBox(p.Item, female) != null
                         && PairedSlots.All(s => !kept(s) || CoversBody(s, p.Item, set[s].Item, female)));
                if (other == null) return false;
                CSLogger.Info($"ArmorQuery: {hero.Name}'s {kind} body {body.StringId} leaves a gap beside the gloves or boots; swapped for {other.Value.Id}.");
                body = other.Value.Item;
                set[EquipmentIndex.Body] = new EquipmentElement(body);
                changed++;
                return true;
            }

            if (PairedSlots.Any(s => Chosen(s) && !CoversBody(s, body, set[s].Item, female))) SwapBody(Chosen);

            foreach (var slot in PairedSlots)
            {
                var worn = set[slot].Item;
                if (Chosen(slot) || FitsBody(slot, body, worn, female)) continue;

                // An empty slot has no tier of its own to match, so the body armor's is used; it is never the pick
                var pick = GearPairing.Settle(Piece(worn ?? body), PiecesFor(slot, female, kind, civilianOnly), culture,
                    p => p.Item != body && FitsBody(slot, body, p.Item, female),
                    p => p.Item != body && CoversBody(slot, body, p.Item, female));
                if (pick != null && pick.Value.Item == worn) continue;

                if (pick == null && !CoversBody(slot, body, null, female))
                {
                    if (!SwapBody(s => s == slot || Chosen(s)))
                        CSLogger.Warn($"ArmorQuery: no boot goes with {body.StringId} and bare feet do not either; {hero.Name}'s {kind} set stays as it is.");
                    continue;
                }

                set[slot] = pick != null ? new EquipmentElement(pick.Value.Item) : default;
                changed++;
                CSLogger.Info($"ArmorQuery: {hero.Name}'s {kind} {slot} {worn?.StringId ?? "empty"} cannot be worn with {body.StringId}; now {pick?.Id ?? "empty"}.");
            }

            return changed;
        }

        private static List<GearPairing.Piece<ItemObject>> PiecesFor(EquipmentIndex slot, bool female,
            OutfitKind kind = OutfitKind.Battle, bool civilianOnly = false)
        {
            var itemType = ItemTypeForSlot(slot)!.Value;
            return OfficialItemRegistry.FilterAllowed(MBObjectManager.Instance.GetObjectTypeList<ItemObject>()
                    .Where(i => i.ItemType == itemType && !GameCompat.IsUniqueItem(i) && !i.IsCraftedByPlayer
                                && FitsWearer(i, female)
                                && (kind == OutfitKind.Stealth
                                    ? i.IsCivilian || VersionedGameApi.IsStealthGear(i)
                                    : !VersionedGameApi.IsStealthGear(i) && (!civilianOnly || i.IsCivilian)))
                    .ToList())
                .Select(Piece).ToList();
        }

        /// <summary>
        ///     Read-only audit of one worn battle slot against the fit rule, for the test driver:
        ///     0 the piece fits the body armor (or the body armor's box could not be read), 1 it does not although a fitting piece
        ///     exists in the pool, 2 it does not and no piece fits, so it stays only if it leaves no gap.
        /// </summary>
        public static int PairingState(Hero hero, EquipmentIndex slot)
        {
            var battle = hero?.BattleEquipment;
            var body = battle?[EquipmentIndex.Body].Item;
            var worn = battle?[slot].Item;
            if (body == null || worn == null || ItemTypeForSlot(slot) == null) return 0;
            if (FitsBody(slot, body, worn, hero!.IsFemale)) return 0;
            return PiecesFor(slot, hero.IsFemale).Any(p => FitsBody(slot, body, p.Item, hero.IsFemale)) ? 1 : 2;
        }

        /// <summary>Whether the glove leaves no bare gap below the body armor's sleeve; true where the sleeve could not be read.</summary>
        private static bool Reaches(ItemObject body, Box glove, bool female) =>
            Sleeve(body, female) is not { } sleeve || GearPairing.GloveReaches(sleeve.End, glove.MaxZ, sleeve.Slim, Hides(body, SkinMask.BodyVisible));

        /// <summary><see cref="GearPairing.BootCovers"/> for these two items; a null boot is bare feet.</summary>
        private static bool BootCovers(ItemObject body, Box bodyBox, ItemObject? boot, float bootTop) =>
            GearPairing.BootCovers(bodyBox.MinZ, bootTop,
                Hides(body, SkinMask.LegsVisible) || Hides(boot, SkinMask.LegsVisible),
                Hides(body, SkinMask.BodyVisible) || Hides(boot, SkinMask.BodyVisible));

        private static readonly Dictionary<string, (float End, bool Slim)?> Sleeves = new();

        /// <summary>
        ///     How far out from the middle the body armor's sleeves reach once gloves are worn, and whether they are
        ///     the slim ones. With gloves on the game draws a slim body mesh where the armor has one, picked in the order
        ///     ItemObjectViewExtensions.GetMultiMeshCopyWithGenderData uses.
        /// </summary>
        private static (float End, bool Slim)? Sleeve(ItemObject body, bool female)
        {
            string? name = body.MultiMeshName;
            if (string.IsNullOrEmpty(name)) return null;
            bool variant = female && body.ArmorComponent?.MultiMeshHasGenderVariations == true;
            string key = name + (variant ? "|f" : "|m");
            if (Sleeves.TryGetValue(key, out var known)) return known;

            float? end = null;
            bool slim = false;
            try
            {
                var meta = TaleWorlds.Engine.MetaMesh.GetCopy(name + (variant ? "_female" : "_male"), false, true);
                if (meta == null)
                {
                    meta = TaleWorlds.Engine.MetaMesh.GetCopy(name + (variant ? "_converted_slim" : "_slim"), false, true);
                    slim = meta != null;
                }
                meta ??= TaleWorlds.Engine.MetaMesh.GetCopy(name, false, true);
                for (int i = 0; meta != null && i < meta.MeshCount; i++)
                {
                    if ((meta.GetLodMaskForMeshAtIndex(i) & 1) == 0) continue;
                    var mesh = meta.GetMeshAtIndex(i);
                    end = Math.Max(end ?? 0f, Math.Max(-mesh.GetBoundingBoxMin().x, mesh.GetBoundingBoxMax().x));
                }
            }
            catch (Exception e)
            {
                CSLogger.Warn($"ArmorQuery: no sleeve length for {body.StringId}: {e.Message}");
            }

            (float End, bool Slim)? sleeve = end is { } e1 ? (e1, slim) : null;
            Sleeves[key] = sleeve;
            return sleeve;
        }

        /// <summary>Whether wearing the item hides that part of the character's own skin (its skin mask drops it).</summary>
        private static bool Hides(ItemObject? item, SkinMask part) =>
            item?.ArmorComponent != null && (item.ArmorComponent.MeshesMask & part) == 0;

        private readonly struct Box
        {
            public Box(float minZ, float maxZ, float legTop) { MinZ = minZ; MaxZ = maxZ; LegTop = legTop; }
            /// <summary>How high the piece reaches on its lower leg: the lower of its left and right tops, so a boot
            ///     with a greave on one leg only reaches no higher than its bare side.</summary>
            public float LegTop { get; }
            public float MinZ { get; }
            public float MaxZ { get; }
        }

        private static readonly Dictionary<string, Box?> Boxes = new();

        /// <summary>
        ///     The box an armor piece's LOD0 meshes fill, the wearer's variant where the item has one;
        ///     null when the engine has no mesh by that name or reading it fails.
        /// </summary>
        private const float SideMargin = 0.02f;
        private const float OneSidedBootLimit = 0.12f;

        private static Box? MeshBox(ItemObject item, bool female)
        {
            string? name = item.MultiMeshName;
            if (string.IsNullOrEmpty(name)) return null;
            if (female && item.ArmorComponent?.MultiMeshHasGenderVariations == true) name += "_female";
            if (Boxes.TryGetValue(name!, out var known)) return known;

            Box? box = null;
            try
            {
                var meta = TaleWorlds.Engine.MetaMesh.GetCopy(name, false, true);
                if (meta == null && female) meta = TaleWorlds.Engine.MetaMesh.GetCopy(item.MultiMeshName, false, true);
                if (meta != null)
                {
                    float minZ = float.MaxValue, maxZ = float.MinValue;
                    float leftTop = float.MinValue, rightTop = float.MinValue;
                    for (int i = 0; i < meta.MeshCount; i++)
                    {
                        if ((meta.GetLodMaskForMeshAtIndex(i) & 1) == 0) continue;
                        var mesh = meta.GetMeshAtIndex(i);
                        var lo = mesh.GetBoundingBoxMin();
                        var hi = mesh.GetBoundingBoxMax();
                        minZ = Math.Min(minZ, lo.z);
                        maxZ = Math.Max(maxZ, hi.z);
                        // a mesh across the middle covers both legs; one to a side covers that leg only
                        bool both = lo.x < -SideMargin && hi.x > SideMargin;
                        if (both || lo.x + hi.x < 0) leftTop = Math.Max(leftTop, hi.z);
                        if (both || lo.x + hi.x >= 0) rightTop = Math.Max(rightTop, hi.z);
                    }
                    if (minZ <= maxZ)
                    {
                        float legTop = Math.Min(leftTop == float.MinValue ? minZ : leftTop, rightTop == float.MinValue ? minZ : rightTop);
                        box = new Box(minZ, maxZ, legTop);
                    }
                }
            }
            catch (Exception e)
            {
                CSLogger.Warn($"ArmorQuery: no mesh box for {item.StringId}: {e.Message}");
            }

            Boxes[name!] = box;
            return box;
        }

        private static GearPairing.Piece<ItemObject> Piece(ItemObject item) =>
            new(item, item.StringId, (int)item.Tier, item.Culture?.StringId, item.Value);

        /// <summary>
        ///     Every mount the inventory can hold: speed horses and the pack
        ///     animals that add carrying capacity, best first.
        /// </summary>
        public static List<ItemObject> MountItems()
        {
            return OfficialItemRegistry.FilterAllowed(MBObjectManager.Instance.GetObjectTypeList<ItemObject>()
                .Where(i => i.ItemType == ItemObject.ItemTypeEnum.Horse && !i.NotMerchandise && !GameCompat.IsUniqueItem(i))
                .OrderByDescending(i => (int)i.Tier)
                .ThenByDescending(i => i.Value)
                .ThenBy(i => i.Name?.ToString() ?? i.StringId, StringComparer.OrdinalIgnoreCase)
                .ToList());
        }

        /// <summary>Every purchasable food item, best first.</summary>
        public static List<ItemObject> FoodItems()
        {
            return OfficialItemRegistry.FilterAllowed(MBObjectManager.Instance.GetObjectTypeList<ItemObject>()
                .Where(i => i.IsFood && !GameCompat.IsUniqueItem(i))
                .OrderByDescending(i => (int)i.Tier)
                .ThenByDescending(i => i.Value)
                .ThenBy(i => i.Name?.ToString() ?? i.StringId, StringComparer.OrdinalIgnoreCase)
                .ToList());
        }

        /// <summary>
        ///     Every good a market will actually trade as cargo, dearest first, and
        ///     the one list everything that names cargo reads: the ledger chapter,
        ///     the wagons the caravan start fills, the editor's trade goods picker
        ///     and the panel that counts the kinds the markets carry.
        ///
        ///     Three kinds of item look like cargo and are not. Food is the
        ///     provisions pool, bought and eaten rather than hauled; an item the
        ///     game marks NotMerchandise is carried by no market at all, which is
        ///     what stolen goods are; and the game's own trash item is a
        ///     placeholder worth a denar that no town has a category for.
        /// </summary>
        public static List<ItemObject> TradeGoodItems()
        {
            var trash = Campaign.Current != null ? DefaultItems.Trash : null;

            return OfficialItemRegistry.FilterAllowed(MBObjectManager.Instance.GetObjectTypeList<ItemObject>()
                .Where(i => i.IsTradeGood && !i.NotMerchandise && !i.IsFood && !GameCompat.IsUniqueItem(i) && i != trash)
                .OrderByDescending(i => i.Value)
                .ThenBy(i => i.Name?.ToString() ?? i.StringId, StringComparer.OrdinalIgnoreCase)
                .ToList());
        }

        /// <summary>Every choosable banner item (campaign-unique banners excluded).</summary>
        public static List<ItemObject> BannerItems(CultureObject? culture)
        {
            return OfficialItemRegistry.FilterAllowedAnyMerchandise(MBObjectManager.Instance.GetObjectTypeList<ItemObject>()
                .Where(i => i.ItemType == ItemObject.ItemTypeEnum.Banner && !GameCompat.IsUniqueItem(i))
                .OrderByDescending(i => (int)i.Tier)
                .ThenByDescending(i => i.Value)
                .ThenBy(i => i.Name?.ToString() ?? i.StringId, StringComparer.OrdinalIgnoreCase)
                .ToList());
        }
    }
}
