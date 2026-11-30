using NUnit.Framework;

using Org.Ethasia.Fundetected.Core.Items;
using Org.Ethasia.Fundetected.Core.Map;

namespace Org.Ethasia.Fundetected.Core.Equipment.Affixes.Tests
{
    public class AffixesTest
    {
        [Test]
        public void TestGlobalAffixesAreAppliedToEquipmentStats()
        {
            PlayerEquipmentSlots equipmentSlots = new PlayerEquipmentSlots();
            Weapon.Builder weaponBuilder = new Weapon.Builder();

            IncreasedMaximumLifeAffix increasedMaximumLifeAffix = new IncreasedMaximumLifeAffix(60);
            IncreasedStunAndBlockRecoveryAffix increasedStunAndBlockRecoveryAffix = new IncreasedStunAndBlockRecoveryAffix(12);
            PhysicalDamagePercentStolenAsLifeAffix physicalDamagePercentStolenAsLifeAffix = new PhysicalDamagePercentStolenAsLifeAffix(5);
            PlusAccuracyAffix plusAccuracyAffix = new PlusAccuracyAffix(120);
            PlusAccuracyAndIncreasedPhysicalDamageAffix plusAccuracyAndIncreasedPhysicalDamageAffix = new PlusAccuracyAndIncreasedPhysicalDamageAffix(123, 15);

            weaponBuilder.AddAffix(increasedMaximumLifeAffix.AsRollable());
            weaponBuilder.AddAffix(increasedStunAndBlockRecoveryAffix.AsRollable());
            weaponBuilder.AddAffix(physicalDamagePercentStolenAsLifeAffix.AsRollable());
            weaponBuilder.AddAffix(plusAccuracyAffix.AsRollable());
            weaponBuilder.AddAffix(plusAccuracyAndIncreasedPhysicalDamageAffix.AsRollable());
            weaponBuilder.SetMinToMaxPhysicalDamage(new DamageRange(1, 1));

            weaponBuilder.SetItemClass(ItemClass.TWO_HANDED_AXE);

            Weapon twoHandedWeapon = weaponBuilder.Build();    

            equipmentSlots.EquipInMainHand(twoHandedWeapon);  

            Assert.That(equipmentSlots.EquipmentStats.IncreasedMaximumLifeInPercent, Is.EqualTo(60));
            Assert.That(equipmentSlots.EquipmentStats.IncreasedStunAndBlockRecoveryInPercent, Is.EqualTo(12));
            Assert.That(equipmentSlots.EquipmentStats.PhysicalDamagePercentStolenAsLife, Is.EqualTo(5));
            Assert.That(equipmentSlots.EquipmentStats.PlusAccuracy, Is.EqualTo(243));
        }

        [Test]
        public void TestThatGlobalEquipmentStatsAreUpdatedWhenEquipmentIsUnequipped()
        {
            PlayerEquipmentSlots equipmentSlots = new PlayerEquipmentSlots();
            Weapon.Builder weaponBuilder = new Weapon.Builder();

            PlusAgilityAffix plusAgilityAffix = new PlusAgilityAffix(53);

            weaponBuilder.AddAffix(plusAgilityAffix.AsRollable());
            weaponBuilder.SetItemClass(ItemClass.FIST_WEAPON);
            weaponBuilder.SetMinToMaxPhysicalDamage(new DamageRange(1, 1));

            Weapon claw = weaponBuilder.Build();

            equipmentSlots.EquipInMainHand(claw);  

            Assert.That(equipmentSlots.EquipmentStats.PlusAgility, Is.EqualTo(53));

            Weapon.Builder newWeaponBuilder = new Weapon.Builder();

            plusAgilityAffix = new PlusAgilityAffix(12);

            newWeaponBuilder.AddAffix(plusAgilityAffix.AsRollable());
            newWeaponBuilder.SetItemClass(ItemClass.ONE_HANDED_SWORD);
            newWeaponBuilder.SetMinToMaxPhysicalDamage(new DamageRange(1, 1));

            Weapon sword = newWeaponBuilder.Build();        

            equipmentSlots.EquipInMainHand(sword);     

            Assert.That(equipmentSlots.EquipmentStats.PlusAgility, Is.EqualTo(12)); 
        }

        [Test]
        public void TestThatOnlyThreePrefixesAndSuffixesCanBeSet()
        {
            PlayerEquipmentSlots equipmentSlots = new PlayerEquipmentSlots();
            Weapon.Builder weaponBuilder = new Weapon.Builder();

            PlusMaximumManaAffix plusMaximumManaAffix = new PlusMaximumManaAffix(34);
            PlusMaximumLifeAffix plusMaximumLifeAffix = new PlusMaximumLifeAffix(99);
            IncreasedMaximumLifeAffix increasedMaximumLifeAffix = new IncreasedMaximumLifeAffix(33);
            PhysicalDamagePercentStolenAsLifeAffix lifeLeechAffix = new PhysicalDamagePercentStolenAsLifeAffix(24);

            PlusFireResistanceAffix plusFireResistanceAffix = new PlusFireResistanceAffix(45);
            PlusColdResistanceAffix plusColdResistanceAffix = new PlusColdResistanceAffix(45);
            PlusLightningResistanceAffix plusLightningResistanceAffix = new PlusLightningResistanceAffix(45);
            PlusMagicResistanceAffix plusMagicResistanceAffix = new PlusMagicResistanceAffix(45);

            weaponBuilder.AddAffix(plusMaximumManaAffix.AsRollable());
            weaponBuilder.AddAffix(plusMaximumLifeAffix.AsRollable());
            weaponBuilder.AddAffix(increasedMaximumLifeAffix.AsRollable());
            weaponBuilder.AddAffix(lifeLeechAffix.AsRollable());
            weaponBuilder.AddAffix(plusFireResistanceAffix.AsRollable());
            weaponBuilder.AddAffix(plusColdResistanceAffix.AsRollable());
            weaponBuilder.AddAffix(plusLightningResistanceAffix.AsRollable());
            weaponBuilder.AddAffix(plusMagicResistanceAffix.AsRollable());

            weaponBuilder.SetItemClass(ItemClass.TWO_HANDED_SWORD);
            weaponBuilder.SetMinToMaxPhysicalDamage(new DamageRange(1, 1));

            Weapon twoHandedWeapon = weaponBuilder.Build();  

            equipmentSlots.EquipInMainHand(twoHandedWeapon); 

            Assert.That(equipmentSlots.EquipmentStats.PlusMaximumMana, Is.EqualTo(34));
            Assert.That(equipmentSlots.EquipmentStats.PlusMaximumLife, Is.EqualTo(99));
            Assert.That(equipmentSlots.EquipmentStats.IncreasedMaximumLifeInPercent, Is.EqualTo(33));
            Assert.That(equipmentSlots.EquipmentStats.PhysicalDamagePercentStolenAsLife, Is.EqualTo(0));

            Assert.That(equipmentSlots.EquipmentStats.PlusFireResistance, Is.EqualTo(45));
            Assert.That(equipmentSlots.EquipmentStats.PlusColdResistance, Is.EqualTo(45));
            Assert.That(equipmentSlots.EquipmentStats.PlusLightningResistance, Is.EqualTo(45));
            Assert.That(equipmentSlots.EquipmentStats.PlusMagicResistance, Is.EqualTo(0));                        
        }

        [Test]
        public void TestThatFirstImplicitIsAppliedToGlobalEquipmentStats()
        {
            PlayerEquipmentSlots equipmentSlots = new PlayerEquipmentSlots();
            Weapon.Builder weaponBuilder = new Weapon.Builder();

            PlusMaximumColdResistanceAffix plusMaximumColdResistanceAffix = new PlusMaximumColdResistanceAffix(2);
            RollableEquipmentAffix rollablePlusMaximumColdResistanceAffix = new IntegerMinMaxIncrementRollableEquipmentAffix.Builder()
                .SetRerolledAffix(plusMaximumColdResistanceAffix)
                .SetMinValue(1)
                .SetMaxValue(2)
                .SetIncrement(1)
                .Build();

            weaponBuilder.SetFirstImplicit(rollablePlusMaximumColdResistanceAffix);
            weaponBuilder.SetItemClass(ItemClass.WAND);
            weaponBuilder.SetMinToMaxPhysicalDamage(new DamageRange(1, 1));

            Weapon wand = weaponBuilder.Build();  

            equipmentSlots.EquipInMainHand(wand); 

            Assert.That(equipmentSlots.EquipmentStats.PlusMaximumColdResistance, Is.EqualTo(2));
        }

        [Test]
        public void TestThatFirstImplicitIsRemovedFromGlobalEquipmentStatsWhenUnequipped()
        {
            PlayerEquipmentSlots equipmentSlots = new PlayerEquipmentSlots();
            Weapon.Builder weaponBuilder = new Weapon.Builder();

            PlusMaximumFireResistanceAffix plusMaximumFireResistanceAffix = new PlusMaximumFireResistanceAffix(5);
            RollableEquipmentAffix rollablePlusMaximumFireResistanceAffix = new IntegerMinMaxIncrementRollableEquipmentAffix.Builder()
                .SetRerolledAffix(plusMaximumFireResistanceAffix)
                .SetMinValue(1)
                .SetMaxValue(2)
                .SetIncrement(1)
                .Build();

            weaponBuilder.SetFirstImplicit(rollablePlusMaximumFireResistanceAffix);
            weaponBuilder.SetItemClass(ItemClass.WIZARD_STAFF);
            weaponBuilder.SetMinToMaxPhysicalDamage(new DamageRange(1, 1));

            Weapon staff = weaponBuilder.Build();  

            equipmentSlots.EquipInMainHand(staff); 

            Assert.That(equipmentSlots.EquipmentStats.PlusMaximumFireResistance, Is.EqualTo(5));

            Weapon.Builder replacementWeaponBuilder = new Weapon.Builder();
            weaponBuilder.SetItemClass(ItemClass.MARTIAL_STAFF);

            Weapon replacementStaff = weaponBuilder.Build();  
            equipmentSlots.EquipInMainHand(replacementStaff); 

            Assert.That(equipmentSlots.EquipmentStats.PlusMaximumColdResistance, Is.EqualTo(0));
        }

        [Test]
        public void TestThatLocalWeaponAffixesAreAddedToWeapon()
        {
            PlayerEquipmentSlots equipmentSlots = new PlayerEquipmentSlots();
            Weapon.Builder weaponBuilder = new Weapon.Builder();

            PlusMinMaxPhysicalDamageAffix plusMinMaxPhysicalDamageAffix = new PlusMinMaxPhysicalDamageAffix(12, 24);
            PlusMinMaxFireDamageAffix plusMinMaxFireDamageAffix = new PlusMinMaxFireDamageAffix(41, 66);
            PlusMinMaxColdDamageAffix plusMinMaxColdDamageAffix = new PlusMinMaxColdDamageAffix(2, 6);

            weaponBuilder.AddAffix(plusMinMaxPhysicalDamageAffix.AsRollable());
            weaponBuilder.AddAffix(plusMinMaxFireDamageAffix.AsRollable());
            weaponBuilder.AddAffix(plusMinMaxColdDamageAffix.AsRollable());
            weaponBuilder.SetItemClass(ItemClass.BOW);

            Weapon bow = weaponBuilder.Build();

            Assert.That(bow.LocalModifiers.PlusMinToMaxPhysicalDamage.MinDamage, Is.EqualTo(12));
            Assert.That(bow.LocalModifiers.PlusMinToMaxPhysicalDamage.MaxDamage, Is.EqualTo(24));
            Assert.That(bow.LocalModifiers.PlusMinToMaxFireDamage.MinDamage, Is.EqualTo(41));
            Assert.That(bow.LocalModifiers.PlusMinToMaxFireDamage.MaxDamage, Is.EqualTo(66));
            Assert.That(bow.LocalModifiers.PlusMinToMaxColdDamage.MinDamage, Is.EqualTo(2));
            Assert.That(bow.LocalModifiers.PlusMinToMaxColdDamage.MaxDamage, Is.EqualTo(6));
        }

        [Test]
        public void TestThatLocalArmorAffixesAreAddedToArmor()
        {
            PlayerEquipmentSlots equipmentSlots = new PlayerEquipmentSlots();
            Armor.Builder armorBuilder = new Armor.Builder();

            IncreasedLocalArmourAffix increasedArmorInPercentAffix = new IncreasedLocalArmourAffix(60);

            armorBuilder.AddAffix(increasedArmorInPercentAffix.AsRollable());
            armorBuilder.SetItemClass(ItemClass.BODY_ARMOR);

            Armor armor = armorBuilder.Build();

            Assert.That(armor.LocalModifiers.IncreasedArmorInPercent, Is.EqualTo(60));
        }
    }
}