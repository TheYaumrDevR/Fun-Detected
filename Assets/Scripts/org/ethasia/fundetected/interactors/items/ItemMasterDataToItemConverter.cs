using Org.Ethasia.Fundetected.Core.Equipment;
using Org.Ethasia.Fundetected.Core.Items;
using Org.Ethasia.Fundetected.Core.Items.Potions;

namespace Org.Ethasia.Fundetected.Interactors.Items
{

    public class ItemMasterDataToItemConverter
    {
        public static Weapon ConvertWeaponMasterDataToWeapon(WeaponMasterData weaponMasterData)
        {
            return CreateWeaponBuilder(weaponMasterData).Build();
        }

        public static Armor ConvertArmorMasterDataToArmor(ArmorMasterData armorMasterData)
        {
            return CreateArmorBuilder(armorMasterData).Build();
        }

        public static Jewelry ConvertJewelryMasterDataToJewelry(JewelryMasterData jewelryMasterData)
        {
            return CreateJewelryBuilder(jewelryMasterData).Build();
        }

        public static RecoveryPotion ConvertRecoveryPotionMasterDataToPotion(RecoveryPotionMasterData potionMasterData)
        {
            RecoveryPotion.Builder potionBuilder = new RecoveryPotion.Builder()
                .SetRecoveryAmount(potionMasterData.RecoveryAmount);

            ConvertItemFields(potionBuilder, potionMasterData);

            potionBuilder.SetName(potionMasterData.Name);
            potionBuilder.SetUses(potionMasterData.Uses);
            potionBuilder.SetItemClass(potionMasterData.ItemClass);
            potionBuilder.SetMinimumItemLevel(potionMasterData.MinimumItemLevel);

            return potionBuilder.Build();
        }

        public static Weapon.Builder CreateWeaponBuilder(WeaponMasterData weaponMasterData)
        {
            Weapon.Builder result = new Weapon.Builder()
                .SetMinToMaxPhysicalDamage(weaponMasterData.MinToMaxPhysicalDamage)
                .SetMinToMaxSpellDamage(weaponMasterData.MinToMaxSpellDamage)
                .SetSkillsPerSecond(weaponMasterData.SkillsPerSecond)
                .SetCriticalStrikeChance(weaponMasterData.CriticalStrikeChance)
                .SetWeaponRange(weaponMasterData.WeaponRange);

            ConvertEquipmentFields(result, weaponMasterData);
            ConvertItemFields(result, weaponMasterData);

            return result;
        }

        public static Armor.Builder CreateArmorBuilder(ArmorMasterData armorMasterData)
        {
            Armor.Builder result = new Armor.Builder()
                .SetArmorValue(armorMasterData.ArmorValue)
                .SetMovementSpeedAddend(armorMasterData.MovementSpeedAddend);

            ConvertEquipmentFields(result, armorMasterData);
            ConvertItemFields(result, armorMasterData);
            result.SetFirstImplicit(armorMasterData.FirstImplicit?.ToRollableEquipmentAffix());

            return result;
        }

        public static Jewelry.Builder CreateJewelryBuilder(JewelryMasterData jewelryMasterData)
        {
            Jewelry.Builder result = new Jewelry.Builder();

            ConvertEquipmentFields(result, jewelryMasterData);
            ConvertItemFields(result, jewelryMasterData);
            result.SetFirstImplicit(jewelryMasterData.FirstImplicit?.ToRollableEquipmentAffix());

            return result;
        }

        private static void ConvertEquipmentFields<TBuilder>(Equipment.Builder<TBuilder> equipmentBuilder, ItemMasterData itemMasterData)
            where TBuilder : Equipment.Builder<TBuilder>
        {
            equipmentBuilder.SetName(itemMasterData.Name);
            equipmentBuilder.SetStrengthRequirement(itemMasterData.StrengthRequirement);
            equipmentBuilder.SetAgilityRequirement(itemMasterData.AgilityRequirement);
            equipmentBuilder.SetIntelligenceRequirement(itemMasterData.IntelligenceRequirement);
            equipmentBuilder.SetItemClass(itemMasterData.ItemClass);
            equipmentBuilder.SetMinimumItemLevel(itemMasterData.MinimumItemLevel);
        }

        private static void ConvertItemFields<TBuilder>(Item.Builder<TBuilder> itemBuilder, ItemMasterData itemMasterData)
            where TBuilder : Item.Builder<TBuilder>
        {
            itemBuilder.SetMasterDataId(itemMasterData.UniqueId);
            itemBuilder.SetMaterial(itemMasterData.Material);
            itemBuilder.SetCollisionShapeDistanceToLeftEdgeFromCenter(itemMasterData.CollisionShapeDistanceToLeftEdgeFromCenter);
            itemBuilder.SetCollisionShapeDistanceToRightEdgeFromCenter(itemMasterData.CollisionShapeDistanceToRightEdgeFromCenter);
            itemBuilder.SetCollisionShapeDistanceToTopEdgeFromCenter(itemMasterData.CollisionShapeDistanceToTopEdgeFromCenter);
            itemBuilder.SetCollisionShapeDistanceToBottomEdgeFromCenter(itemMasterData.CollisionShapeDistanceToBottomEdgeFromCenter);
        }
    }
}