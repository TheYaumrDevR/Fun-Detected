using System.Collections.Generic;

using Org.Ethasia.Fundetected.Core.Equipment;
using Org.Ethasia.Fundetected.Core.Equipment.Affixes;
using Org.Ethasia.Fundetected.Core.Items;
using Org.Ethasia.Fundetected.Core.Items.Potions;
using Org.Ethasia.Fundetected.Core.Map;

namespace Org.Ethasia.Fundetected.Interactors.Persistence
{
    public class PlayerCharacterPersistenceContextConverter
    {
        internal const string AFFIX_TYPE_IMPLICIT = "IMPLICIT";
        private const string AFFIX_TYPE_PREFIX = "PREFIX";
        private const string AFFIX_TYPE_SUFFIX = "SUFFIX";

        public PlayerCharacterPersistenceContext Convert(PlayerCharacter player, Area area)
        {
            PlayerCharacterPersistenceContext result = new PlayerCharacterPersistenceContext();

            result.Id = player.Id;
            result.Name = player.Name;
            result.CharacterClass = player.CharacterClass.ToString();
            result.FacingDirection = player.FacingDirection.ToString();
            result.Level = player.BaseStats.LevelingSystem.Level;
            result.ExperiencePoints = player.BaseStats.LevelingSystem.ExperiencePoints;
            result.CurrentLife = player.TotalStats.CurrentLife;
            result.CurrentMana = player.TotalStats.CurrentMana;
            result.BaseStats = ConvertBaseStats(player.BaseStats);
            result.AreaPosition = ConvertAreaPosition(area);
            result.EquippedItems = ConvertEquippedItems(player.ItemInventory.EquippedItems);
            result.InventoryItems = ConvertInventoryItems(player.ItemInventory.InventoryGrid);

            return result;
        }

        private PlayerBaseStatsPersistenceContext ConvertBaseStats(PlayerCharacterBaseStats baseStats)
        {
            PlayerBaseStatsPersistenceContext result = new PlayerBaseStatsPersistenceContext();

            result.Intelligence = baseStats.Intelligence;
            result.Agility = baseStats.Agility;
            result.Strength = baseStats.Strength;
            result.MaximumLife = baseStats.MaximumLife;
            result.MaximumMana = baseStats.MaximumMana;
            result.AccuracyRating = baseStats.AccuracyRating;
            result.EvasionRating = baseStats.EvasionRating;
            result.AttacksPerSecond = baseStats.AttacksPerSecond;
            result.MovementSpeed = baseStats.MovementSpeed;
            result.RightHandMinDamage = baseStats.RightHandPhysicalDamageWithMeleeAttacks.MinDamage;
            result.RightHandMaxDamage = baseStats.RightHandPhysicalDamageWithMeleeAttacks.MaxDamage;
            result.LeftHandMinDamage = baseStats.LeftHandPhysicalDamageWithMeleeAttacks.MinDamage;
            result.LeftHandMaxDamage = baseStats.LeftHandPhysicalDamageWithMeleeAttacks.MaxDamage;

            return result;
        }

        private AreaPositionPersistenceContext ConvertAreaPosition(Area area)
        {
            AreaPositionPersistenceContext result = new AreaPositionPersistenceContext();

            result.AreaId = area.Name;
            result.PosX = area.GetPlayerPositionX();
            result.PosY = area.GetPlayerPositionY();

            return result;
        }

        private List<EquippedItemPersistenceContext> ConvertEquippedItems(PlayerEquipmentSlots slots)
        {
            List<EquippedItemPersistenceContext> result = new List<EquippedItemPersistenceContext>();

            EquippedItemPersistenceContext? mainHand = CreateEquippedItem(EquipmentSlotPositions.MAIN_HAND, slots.AcceptMainHandVisitor);
            EquippedItemPersistenceContext? offHand = CreateEquippedItem(EquipmentSlotPositions.OFF_HAND, slots.AcceptOffHandVisitor);
            EquippedItemPersistenceContext? leftRing = CreateEquippedItem(EquipmentSlotPositions.LEFT_RING, slots.AcceptLeftRingVisitor);
            EquippedItemPersistenceContext? rightRing = CreateEquippedItem(EquipmentSlotPositions.RIGHT_RING, slots.AcceptRightRingVisitor);
            EquippedItemPersistenceContext? belt = CreateEquippedItem(EquipmentSlotPositions.BELT, slots.AcceptBeltVisitor);

            AddIfPresent(result, mainHand);
            AddIfPresent(result, offHand);
            AddIfPresent(result, leftRing);
            AddIfPresent(result, rightRing);
            AddIfPresent(result, belt);

            return result;
        }

        private EquippedItemPersistenceContext? CreateEquippedItem(EquipmentSlotPositions slotPosition, System.Action<ItemVisitor> accept)
        {
            ItemCollectingVisitor visitor = new ItemCollectingVisitor();
            accept(visitor);

            if (visitor.CollectedItem == null)
            {
                return null;
            }

            EquippedItemPersistenceContext entry = new EquippedItemPersistenceContext();
            entry.SlotPosition = slotPosition.ToString();
            entry.Item = ConvertItem(visitor.CollectedItem);

            return entry;
        }

        private void AddIfPresent(List<EquippedItemPersistenceContext> list, EquippedItemPersistenceContext? entry)
        {
            if (entry.HasValue)
            {
                list.Add(entry.Value);
            }
        }

        private List<InventoryItemPersistenceContext> ConvertInventoryItems(ItemInventoryGrid grid)
        {
            List<InventoryItemPersistenceContext> result = new List<InventoryItemPersistenceContext>();

            foreach (ItemInInventoryShape shape in grid.GetItems())
            {
                if (!shape.TopLeftCornerPosInItemGrid.HasValue)
                {
                    continue;
                }

                InventoryItemPersistenceContext entry = new InventoryItemPersistenceContext();
                entry.GridX = shape.TopLeftCornerPosInItemGrid.Value.X;
                entry.GridY = shape.TopLeftCornerPosInItemGrid.Value.Y;
                entry.Item = ConvertItem(shape.Item);

                result.Add(entry);
            }

            return result;
        }

        private ItemPersistenceContext ConvertItem(Item item)
        {
            ItemPersistenceContext result = new ItemPersistenceContext();

            result.UniqueId = item.UniqueId;
            result.MasterDataId = item.MasterDataId;
            result.Name = item.Name;
            result.ItemPotential = item.Potential.ToString();
            result.ItemLevel = item.ItemLevel;
            result.Affixes = new List<AffixPersistenceContext>();

            result.Affixes = ConvertAffixes(item as Equipment);

            return result;
        }

        private List<AffixPersistenceContext> ConvertAffixes(Equipment equipment)
        {
            List<AffixPersistenceContext> result = new List<AffixPersistenceContext>();

            if (equipment == null)
            {
                return result;
            }

            foreach (RollableEquipmentAffix prefix in equipment.Prefixes)
            {
                result.Add(ConvertAffix(prefix, AFFIX_TYPE_PREFIX));
            }

            foreach (RollableEquipmentAffix suffix in equipment.Suffixes)
            {
                result.Add(ConvertAffix(suffix, AFFIX_TYPE_SUFFIX));
            }

            if (equipment.FirstImplicit != null)
            {
                result.Add(ConvertAffix(equipment.FirstImplicit, AFFIX_TYPE_IMPLICIT));
            }

            return result;
        }

        private AffixPersistenceContext ConvertAffix(RollableEquipmentAffix rollable, string affixType)
        {
            AffixValueCollectingVisitor visitor = new AffixValueCollectingVisitor();
            rollable.RerolledAffix.Accept(visitor);

            AffixPersistenceContext result = new AffixPersistenceContext();
            result.AffixType = affixType;
            result.UniqueId = rollable.UniqueId;
            result.Values = visitor.Values;
            result.FloatValues = visitor.FloatValues;

            return result;
        }

        private class AffixValueCollectingVisitor : IAffixVisitor
        {
            public List<int> Values { get; } = new List<int>();
            public List<float> FloatValues { get; } = new List<float>();

            public void Visit(IAffixWithOneFloat affix)
            {
                FloatValues.Add(affix.Value);
            }

            public void Visit(IAffixWithOneInteger affix)
            {
                Values.Add(affix.Value);
            }

            public void Visit(IAffixWithTwoIntegers affix)
            {
                Values.Add(affix.ValueOne);
                Values.Add(affix.ValueTwo);
            }
        }

        private class ItemCollectingVisitor : ItemVisitor
        {
            public Item CollectedItem
            {
                get;
                private set;
            }

            public override void Visit(Weapon weapon)
            {
                CollectedItem = weapon;
            }

            public override void Visit(Armor armour)
            {
                CollectedItem = armour;
            }

            public override void Visit(Jewelry jewelry)
            {
                CollectedItem = jewelry;
            }

            public override void Visit(RecoveryPotion recoveryPotion)
            {
                CollectedItem = recoveryPotion;
            }

            public override void Visit()
            {
                CollectedItem = null;
            }
        }
    }
}