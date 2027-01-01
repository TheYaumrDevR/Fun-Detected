using System;
using System.Collections.Generic;

using Org.Ethasia.Fundetected.Core;
using Org.Ethasia.Fundetected.Core.Combat;
using Org.Ethasia.Fundetected.Core.Equipment;
using Org.Ethasia.Fundetected.Core.Equipment.Affixes;
using Org.Ethasia.Fundetected.Core.Items;
using Org.Ethasia.Fundetected.Core.Items.Potions;
using Org.Ethasia.Fundetected.Core.Map;
using Org.Ethasia.Fundetected.Interactors.Items;

namespace Org.Ethasia.Fundetected.Interactors.Persistence
{
    public class PersistenceContextToPlayerCharacterConverter
    {
        private IItemMasterDataProvider itemMasterDataProvider;
        private IRollableAffixesPerItemGroupMasterDataProvider affixMasterDataProvider;

        public PersistenceContextToPlayerCharacterConverter()
        {
            itemMasterDataProvider = IoAdaptersFactoryForInteractors.GetInstance().GetItemMasterDataProviderInstance();
            affixMasterDataProvider = IoAdaptersFactoryForCore.GetInstance().GetRollableAffixesPerItemGroupMasterDataProviderInstance();
        }

        public PlayerCharacter Convert(PlayerCharacterPersistenceContext context, MeleeHitArcProperties meleeHitArcProperties, BoundingBox boundingBox)
        {
            PlayerCharacter result = new PlayerCharacter.PlayerCharacterBuilder()
                .SetId(context.Id)
                .SetName(context.Name)
                .SetCharacterClass((CharacterClasses)Enum.Parse(typeof(CharacterClasses), context.CharacterClass))
                .SetFacingDirection(FacingDirection.RIGHT)
                .SetPlayerCharacterBaseStats(ConvertBaseStats(context))
                .SetMeleeHitArcProperties(meleeHitArcProperties)
                .SetBoundingBox(boundingBox)
                .Build();

            EquipItems(result, context.EquippedItems);
            FillInventory(result, context.InventoryItems);

            result.RecalculateTotalStats();
            result.TotalStats.RestoreLifeAndManaFromLoadedValues(context.CurrentLife, context.CurrentMana);

            return result;
        }

        private PlayerCharacterBaseStats ConvertBaseStats(PlayerCharacterPersistenceContext context)
        {
            PlayerBaseStatsPersistenceContext stats = context.BaseStats;

            return new PlayerCharacterBaseStats.PlayerCharacterBaseStatsBuilder()
                .SetLevelAndExpPoints(context.Level, context.ExperiencePoints)
                .SetIntelligence(stats.Intelligence)
                .SetAgility(stats.Agility)
                .SetStrength(stats.Strength)
                .SetMaxLife(stats.MaximumLife)
                .SetMaxMana(stats.MaximumMana)
                .SetAccuracyRating(stats.AccuracyRating)
                .SetEvasionRating(stats.EvasionRating)
                .SetAttacksPerSecond(stats.AttacksPerSecond)
                .SetMovementSpeed(stats.MovementSpeed)
                .SetRightHandPhysicalDamageWithMeleeAttacks(new DamageRange(stats.RightHandMinDamage, stats.RightHandMaxDamage))
                .SetLeftHandPhysicalDamageWithMeleeAttacks(new DamageRange(stats.LeftHandMinDamage, stats.LeftHandMaxDamage))
                .Build();
        }

        private void EquipItems(PlayerCharacter player, List<EquippedItemPersistenceContext> equippedItems)
        {
            PlayerEquipmentSlots slots = player.ItemInventory.EquippedItems;

            foreach (EquippedItemPersistenceContext entry in equippedItems)
            {
                Equipment equipment = (Equipment)CreateItem(entry.Item);
                Equipment rejected = null;

                switch ((EquipmentSlotPositions)Enum.Parse(typeof(EquipmentSlotPositions), entry.SlotPosition))
                {
                    case EquipmentSlotPositions.MAIN_HAND:
                        rejected = slots.EquipInMainHand(equipment);
                        break;
                    case EquipmentSlotPositions.OFF_HAND:
                        rejected = slots.EquipInOffHand(equipment);
                        break;
                    case EquipmentSlotPositions.LEFT_RING:
                        rejected = slots.EquipInLeftRing(equipment);
                        break;
                    case EquipmentSlotPositions.RIGHT_RING:
                        rejected = slots.EquipInRightRing(equipment);
                        break;
                    case EquipmentSlotPositions.BELT:
                        rejected = slots.EquipInBelt(equipment);
                        break;
                    default:
                        rejected = equipment;
                        break;
                }

                if (rejected == equipment)
                {
                    throw new InvalidOperationException("Cannot equip " + equipment.Name + " in " + entry.SlotPosition);
                }
            }
        }

        private void FillInventory(PlayerCharacter player, List<InventoryItemPersistenceContext> inventoryItems)
        {
            foreach (InventoryItemPersistenceContext entry in inventoryItems)
            {
                Item item = CreateItem(entry.Item);
                PositionImmutable position = new PositionImmutable(entry.GridX, entry.GridY);

                if (!player.ItemInventory.InventoryGrid.ReplaceItemAt(item.CreateInventoryShape(), position).Success)
                {
                    throw new InvalidOperationException("Cannot place " + item.Name + " in the inventory");
                }
            }
        }

        private Item CreateItem(ItemPersistenceContext context)
        {
            switch (itemMasterDataProvider.FindMasterDataByUniqueId(context.MasterDataId))
            {
                case WeaponMasterData weaponMasterData:
                    Weapon.Builder weaponBuilder = ItemMasterDataToItemConverter.CreateWeaponBuilder(weaponMasterData);
                    SetIdentity(weaponBuilder, context);
                    RestoreAffixes(weaponBuilder, weaponMasterData, context.Affixes);
                    return weaponBuilder.Build();
                case ArmorMasterData armorMasterData:
                    Armor.Builder armorBuilder = ItemMasterDataToItemConverter.CreateArmorBuilder(armorMasterData);
                    SetIdentity(armorBuilder, context);
                    RestoreAffixes(armorBuilder, armorMasterData, context.Affixes);
                    return armorBuilder.Build();
                case JewelryMasterData jewelryMasterData:
                    Jewelry.Builder jewelryBuilder = ItemMasterDataToItemConverter.CreateJewelryBuilder(jewelryMasterData);
                    SetIdentity(jewelryBuilder, context);
                    RestoreAffixes(jewelryBuilder, jewelryMasterData, context.Affixes);
                    return jewelryBuilder.Build();
                case RecoveryPotionMasterData potionMasterData:
                    RecoveryPotion.Builder potionBuilder = ItemMasterDataToItemConverter.CreateRecoveryPotionBuilder(potionMasterData);
                    SetIdentity(potionBuilder, context);
                    return potionBuilder.Build();
                default:
                    throw new InvalidOperationException("Unknown item master data: " + context.MasterDataId);
            }
        }

        private void RestoreAffixes<TBuilder>(Equipment.Builder<TBuilder> builder, ItemMasterData masterData, List<AffixPersistenceContext> affixes)
            where TBuilder : Equipment.Builder<TBuilder>
        {
            foreach (AffixPersistenceContext affix in affixes)
            {
                if (affix.AffixType == PlayerCharacterPersistenceContextConverter.AFFIX_TYPE_IMPLICIT)
                {
                    RollableEquipmentAffix implicitAffix = masterData.FirstImplicit?.ToRollableEquipmentAffix()
                        ?? throw new InvalidOperationException("Item has no implicit anymore: " + masterData.Name);

                    RestoreAffixValues(implicitAffix, affix.Values);
                    builder.SetFirstImplicit(implicitAffix);
                }
                else
                {
                    if (!affixMasterDataProvider.TryGetAffixByUniqueId(affix.UniqueId, out AffixRollCalculationTableEntryMasterData entry))
                    {
                        throw new InvalidOperationException("Unknown affix: " + affix.UniqueId);
                    }

                    // The master data instance is shared, so it must not be modified
                    RollableEquipmentAffix rollableAffix = entry.RollableAffix.Clone();
                    RestoreAffixValues(rollableAffix, affix.Values);
                    builder.AddAffix(rollableAffix);
                }
            }
        }

        private static void SetIdentity<TBuilder>(Item.Builder<TBuilder> builder, ItemPersistenceContext context)
            where TBuilder : Item.Builder<TBuilder>
        {
            builder.SetUniqueId(context.UniqueId);
            builder.SetItemLevel(context.ItemLevel);
        }

        // Rerolling within a range where min equals max yields exactly the saved value
        private void RestoreAffixValues(RollableEquipmentAffix affix, List<int> values)
        {
            if (values.Count == 1)
            {
                affix.RerolledAffix.RerollValue(new IntegerMinMaxIncrementRollableEquipmentAffix.Builder()
                    .SetMinValue(values[0])
                    .SetMaxValue(values[0])
                    .Build());
            }
            else if (values.Count == 2)
            {
                affix.RerolledAffix.RerollValue(new IntegerIntervalMinMaxIncrementRollableEquipmentAffix.Builder()
                    .SetLowerBoundMinValue(values[0])
                    .SetLowerBoundMaxValue(values[0])
                    .SetUpperBoundMinValue(values[1])
                    .SetUpperBoundMaxValue(values[1])
                    .Build());
            }
        }
    }
}