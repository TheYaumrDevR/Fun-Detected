using Org.Ethasia.Fundetected.Core.Map;

namespace Org.Ethasia.Fundetected.Core.Items.Potions
{
    public abstract class Potion : Item
    {
        public int Uses
        {
            get;
            private set;
        }

        public override Item OnPickup(PlayerCharacter player)
        {
            return player.PickupPotion(this);
        }

        protected void Clone(Potion clone)
        {
            clone.Uses = Uses;
            CloneItemFields(clone);
        }

        public new abstract class Builder<TBuilder> : Item.Builder<TBuilder> where TBuilder : Builder<TBuilder>
        {
            private int uses;

            public TBuilder SetUses(int value)
            {
                this.uses = value;
                return Self;
            }

            protected void FillPotionFields(Potion uninitializedPotion)
            {
                uninitializedPotion.Uses = uses;
                FillItemFields(uninitializedPotion);
            }
        }
    }
}