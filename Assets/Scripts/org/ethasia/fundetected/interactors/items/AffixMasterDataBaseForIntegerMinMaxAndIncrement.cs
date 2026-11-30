using Org.Ethasia.Fundetected.Core.Equipment.Affixes;

namespace Org.Ethasia.Fundetected.Interactors.Items
{
    public struct AffixMasterDataBaseForIntegerMinMaxAndIncrement : EquipmentAffixMasterData
    {
        public string UniqueId
        {
            get;
            private set;
        }

        public int MinValue
        {
            get;
            private set;
        }

        public int MaxValue
        {
            get;
            private set;
        }

        public int Increment
        {
            get;
            private set;
        }

        public AffixClasses AffixClass
        {
            get;
            private set;
        }

        public RollableEquipmentAffix ToRollableEquipmentAffix()
        {
            EquipmentAffix affix = AffixClass.ToRollableEquipmentAffix();

            IntegerMinMaxIncrementRollableEquipmentAffix result = new IntegerMinMaxIncrementRollableEquipmentAffix.Builder()
                .SetUniqueId(UniqueId)
                .SetRerolledAffix(affix)
                .SetMinValue(MinValue)
                .SetMaxValue(MaxValue)
                .SetIncrement(Increment)
                .Build();

            result.RerollAffix();

            return result;
        }

        public class Builder
        {
            private string uniqueId;
            private int minValue;
            private int maxValue;
            private int increment;
            private AffixClasses affixClass;

            public Builder SetUniqueId(string value)
            {
                uniqueId = value;
                return this;
            }

            public Builder SetMinValue(int value)
            {
                minValue = value;
                return this;
            }

            public Builder SetMaxValue(int value)
            {
                maxValue = value;
                return this;
            }

            public Builder SetIncrement(int value)
            {
                increment = value;
                return this;
            }

            public Builder SetAffixClass(AffixClasses value)
            {
                affixClass = value;
                return this;
            }

            public AffixMasterDataBaseForIntegerMinMaxAndIncrement Build()
            {
                return new AffixMasterDataBaseForIntegerMinMaxAndIncrement
                {
                    UniqueId = uniqueId,
                    MinValue = minValue,
                    MaxValue = maxValue,
                    Increment = increment,
                    AffixClass = affixClass
                };
            }
        }
    }
}
