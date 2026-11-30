using Org.Ethasia.Fundetected.Interactors.Items;

namespace Org.Ethasia.Fundetected.Ioadapters
{
    public class ImplicitsMasterDataProvider
    {
        public const string ID_INC_PHYSICAL_DAMAGE_PERCENT_WAR_BELT = "IncPhysicalDamagePercentWarBeltImplicit";
        public const string ID_INC_ARMOR_PERCENT_IRON_AMULET = "IncArmorPercentIronAmuletImplicit";
        public const string ID_INC_PHYSICAL_DAMAGE_WITH_ATTACKS_PERCENT_DIAMOND_BAND = "IncPhysicalDamageWithAttacksPercentDiamondBandImplicit";
        public const string ID_PLUS_ALL_ELEMENTAL_RESISTANCES_TATTERED_CLOTH_HOOD = "PlusAllElementalResistancesTatteredClothHoodImplicit";
        public const string ID_PLUS_ALL_ELEMENTAL_RESISTANCES_TATTERED_WIZARD_ROBE = "PlusAllElementalResistancesTatteredWizardRobeImplicit";
        public const string ID_PLUS_STRENGTH_WEAPONS_BELT = "PlusStrengthWeaponsBeltImplicit";
        public const string ID_PLUS_GLOBAL_MIN_MAX_DAMAGE_TO_ATTACKS_IRONSPIKE_BAND = "PlusGlobalMinMaxDamageToAttacksIronspikeBandImplicit";

        public AffixMasterDataBaseForIntegerMinMaxAndIncrement CreateIncPhysicalDamagePercentWarBelt()
        {
            return new AffixMasterDataBaseForIntegerMinMaxAndIncrement.Builder()
                .SetUniqueId(ID_INC_PHYSICAL_DAMAGE_PERCENT_WAR_BELT)
                .SetMinValue(12)
                .SetMaxValue(24)
                .SetIncrement(1)
                .SetAffixClass(AffixClasses.PlusGlobalPhysicalDamageIncrease)
                .Build();
        }

        public AffixMasterDataBaseForIntegerMinMaxAndIncrement CreateIncArmorPercentIronAmulet()
        {
            return new AffixMasterDataBaseForIntegerMinMaxAndIncrement.Builder()
                .SetUniqueId(ID_INC_ARMOR_PERCENT_IRON_AMULET)
                .SetMinValue(5)
                .SetMaxValue(6)
                .SetIncrement(1)
                .SetAffixClass(AffixClasses.PlusGlobalArmorIncrease)
                .Build();
        }

        public AffixMasterDataBaseForIntegerMinMaxAndIncrement CreateIncPhysicalDamageWithAttacksPercentDiamondBand()
        {
            return new AffixMasterDataBaseForIntegerMinMaxAndIncrement.Builder()
                .SetUniqueId(ID_INC_PHYSICAL_DAMAGE_WITH_ATTACKS_PERCENT_DIAMOND_BAND)                
                .SetMinValue(3)
                .SetMaxValue(4)
                .SetIncrement(1)
                .SetAffixClass(AffixClasses.PlusPhysicalDamageWithAttacksIncrease)
                .Build();
        }

        public AffixMasterDataBaseForIntegerMinMaxAndIncrement CreatePlusAllElementalResistancesTatteredClothHood()
        {
            return new AffixMasterDataBaseForIntegerMinMaxAndIncrement.Builder()
                .SetUniqueId(ID_PLUS_ALL_ELEMENTAL_RESISTANCES_TATTERED_CLOTH_HOOD)                
                .SetMinValue(1)
                .SetMaxValue(2)
                .SetIncrement(1)
                .SetAffixClass(AffixClasses.PlusAllElementalResistances)
                .Build();
        }

        public AffixMasterDataBaseForIntegerMinMaxAndIncrement CreatePlusAllElementalResistancesTatteredWizardRobe()
        {
            return new AffixMasterDataBaseForIntegerMinMaxAndIncrement.Builder()
                .SetUniqueId(ID_PLUS_ALL_ELEMENTAL_RESISTANCES_TATTERED_WIZARD_ROBE)               
                .SetMinValue(2)
                .SetMaxValue(3)
                .SetIncrement(1)
                .SetAffixClass(AffixClasses.PlusAllElementalResistances)
                .Build();
        }

        public AffixMasterDataBaseForIntegerMinMaxAndIncrement CreatePlusStrengthWeaponsBelt()
        {
            return new AffixMasterDataBaseForIntegerMinMaxAndIncrement.Builder()
                .SetUniqueId(ID_PLUS_STRENGTH_WEAPONS_BELT)        
                .SetMinValue(25)
                .SetMaxValue(35)
                .SetIncrement(1)
                .SetAffixClass(AffixClasses.PlusStrength)
                .Build();
        }

        public AffixMasterDataBaseForIntegerIntervalMinMaxAndIncrement CreatePlusGlobalMinMaxDamageToAttacksIronspikeBand()
        {
            return new AffixMasterDataBaseForIntegerIntervalMinMaxAndIncrement.Builder()
                .SetUniqueId(ID_PLUS_GLOBAL_MIN_MAX_DAMAGE_TO_ATTACKS_IRONSPIKE_BAND)                
                .SetLowerBoundMinValue(1)
                .SetLowerBoundMaxValue(1)
                .SetLowerBoundIncrement(1)
                .SetUpperBoundMinValue(4)
                .SetUpperBoundMaxValue(4)
                .SetUpperBoundIncrement(1)
                .SetAffixClass(AffixClasses.PlusGlobalMinMaxDamageToAttacks)
                .Build();
        }
    }
}
