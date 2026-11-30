using System.Collections.Generic;

using Org.Ethasia.Fundetected.Core.Equipment.Affixes;
using Org.Ethasia.Fundetected.Core.Items;
using Org.Ethasia.Fundetected.Core.Map;

namespace Org.Ethasia.Fundetected.Core.Equipment
{
    public abstract class Equipment : Item
    {
        protected List<RollableEquipmentAffix> prefixes = new List<RollableEquipmentAffix>();
        protected List<RollableEquipmentAffix> suffixes = new List<RollableEquipmentAffix>();

        public IReadOnlyList<RollableEquipmentAffix> Prefixes => prefixes.AsReadOnly();
        public IReadOnlyList<RollableEquipmentAffix> Suffixes => suffixes.AsReadOnly();

        public RollableEquipmentAffix FirstImplicit
        {
            get;
            private set;
        }

        public int StrengthRequirement
        {
            get;
            private set;
        }    

        public int AgilityRequirement
        {
            get;
            private set;
        }       

        public int IntelligenceRequirement
        {
            get;
            private set;
        }  

        public bool TryAddAffix(RollableEquipmentAffix affix)
        {
            List<RollableEquipmentAffix> targetAffixes = affix.RerolledAffix.AffixType == AffixTypes.PREFIX ? prefixes : suffixes;

            if (targetAffixes.Count >= 3)
            {
                return false;
            }

            targetAffixes.Add(affix);
            UpdatePotential();
            ApplyLocalAffixes();

            return true;
        }

        public virtual void OnEquip(StatsFromEquipment statsFromEquipment, EquipmentSlotTypes slotType)
        {
            foreach (RollableEquipmentAffix prefix in prefixes)
            {
                prefix.RerolledAffix.ApplyEffects(statsFromEquipment);
            }

            foreach (RollableEquipmentAffix suffix in suffixes)
            {
                suffix.RerolledAffix.ApplyEffects(statsFromEquipment);
            }

            if (null != FirstImplicit)
            {
                FirstImplicit.RerolledAffix.ApplyEffects(statsFromEquipment);
            }
        }

        public virtual void OnUnequip(StatsFromEquipment statsFromEquipment, EquipmentSlotTypes slotType)
        {
            foreach (RollableEquipmentAffix prefix in prefixes)
            {
                prefix.RerolledAffix.UnApplyEffects(statsFromEquipment);
            }

            foreach (RollableEquipmentAffix suffix in suffixes)
            {
                suffix.RerolledAffix.UnApplyEffects(statsFromEquipment);
            }

            if (null != FirstImplicit)
            {
                FirstImplicit.RerolledAffix.UnApplyEffects(statsFromEquipment);
            }
        }

        public override void RerollEntireItem()
        {
            if (null != FirstImplicit)
            {
                FirstImplicit.RerollAffix();
            }
        }

        public override Item OnPickup(PlayerCharacter player)
        {
            return player.PickupEquipment(this);
        }

        protected void UpdatePotential()
        {
            if (Potential == ItemPotential.UNIQUE)
            {
                return;
            }

            int prefixCount = prefixes.Count;
            int suffixCount = suffixes.Count;
            int totalCount = prefixCount + suffixCount;

            if (totalCount == 0)
            {
                Potential = ItemPotential.NORMAL;
            }
            else if (totalCount > 2 || prefixCount > 1 || suffixCount > 1)
            {
                Potential = ItemPotential.AWAKENED;
            }
            else
            {
                Potential = ItemPotential.LATENT;
            }
        }

        protected void Clone(Equipment clone)
        {
            clone.StrengthRequirement = StrengthRequirement;
            clone.AgilityRequirement = AgilityRequirement;
            clone.IntelligenceRequirement = IntelligenceRequirement;

            ClonePrefixes(clone);
            CloneSuffixes(clone);

            clone.FirstImplicit = null == FirstImplicit ? null : FirstImplicit.Clone();

            CloneItemFields(clone);
        }

        protected void ClonePrefixes(Equipment target)
        {
            foreach (RollableEquipmentAffix prefix in prefixes)
            {
                target.prefixes.Add(prefix.Clone());
            }
        }

        protected void CloneSuffixes(Equipment target)
        {
            foreach (RollableEquipmentAffix suffix in suffixes)
            {
                target.suffixes.Add(suffix.Clone());
            }
        }
            
        protected abstract void ApplyLocalAffixes();        

        new public class Builder : Item.Builder
        {
            private int strengthRequirement;
            private int agilityRequirement;
            private int intelligenceRequirement;
            private RollableEquipmentAffix firstImplicit;
            private List<RollableEquipmentAffix> prefixes = new List<RollableEquipmentAffix>();
            private List<RollableEquipmentAffix> suffixes = new List<RollableEquipmentAffix>();          

            public Builder SetStrengthRequirement(int value)
            {
                this.strengthRequirement = value;
                return this;
            }         

            public Builder SetAgilityRequirement(int value)
            {
                this.agilityRequirement = value;
                return this;
            }    

            public Builder SetIntelligenceRequirement(int value)
            {
                this.intelligenceRequirement = value;
                return this;
            }    

            public Builder SetFirstImplicit(RollableEquipmentAffix value)
            {
                this.firstImplicit = value;
                return this;
            }          

            public Builder AddAffix(RollableEquipmentAffix value)
            {
                if (value.RerolledAffix.AffixType == AffixTypes.PREFIX)
                {
                    return AddPrefix(value);
                }
                else if (value.RerolledAffix.AffixType == AffixTypes.SUFFIX)
                {
                    return AddSuffix(value);
                }

                return this;
            }

            private Builder AddPrefix(RollableEquipmentAffix value)
            {
                if (prefixes.Count < 3)
                {
                    prefixes.Add(value);
                }

                return this;
            }

            private Builder AddSuffix(RollableEquipmentAffix value)
            {
                if (suffixes.Count < 3)
                {
                    suffixes.Add(value);
                }

                return this;
            }            

            protected void FillEquipmentFields(Equipment statlessEquipment)
            {
                statlessEquipment.StrengthRequirement = strengthRequirement;
                statlessEquipment.AgilityRequirement = agilityRequirement;
                statlessEquipment.IntelligenceRequirement = intelligenceRequirement;
                statlessEquipment.FirstImplicit = firstImplicit;
                statlessEquipment.prefixes.AddRange(prefixes);
                statlessEquipment.suffixes.AddRange(suffixes);
                statlessEquipment.UpdatePotential();
                statlessEquipment.ApplyLocalAffixes();

                FillItemFields(statlessEquipment);
            }                         
        }             
    }
}