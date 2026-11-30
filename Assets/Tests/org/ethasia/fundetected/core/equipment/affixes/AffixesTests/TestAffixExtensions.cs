namespace Org.Ethasia.Fundetected.Core.Equipment.Affixes.Tests
{
    public static class TestAffixExtensions
    {
        public static RollableEquipmentAffix AsRollable(this EquipmentAffix affix)
        {
            return new IntegerMinMaxIncrementRollableEquipmentAffix(affix);
        }
    }
}