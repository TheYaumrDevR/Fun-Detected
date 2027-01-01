using Org.Ethasia.Fundetected.Core.Items;
using Org.Ethasia.Fundetected.Interactors.Items;

namespace Org.Ethasia.Fundetected.Ioadapters
{
    public class PotionMasterDataProvider
    {
        private const string ID_TINY_LIFE_POTION = "Masterdata/Item/Potion/RecoveryPotion/TinyLifePotion";

        public RecoveryPotionMasterData GetMasterDataByUniqueId(string uniqueId)
        {
            return uniqueId == ID_TINY_LIFE_POTION ? GetTinyLifePotionMasterData() : null;
        }

        public RecoveryPotionMasterData GetTinyLifePotionMasterData()
        {
            RecoveryPotionMasterData.Builder builder = new RecoveryPotionMasterData.Builder()
                .SetItemClass(ItemClass.LIFE_POTION)
                .SetMinimumItemLevel(1)
                .SetName("Tiny Life Potion")
                .SetRecoveryAmount(70)
                .SetUses(3);

            builder.SetUniqueId(ID_TINY_LIFE_POTION);
            builder.SetCollisionShapeDistanceToLeftEdgeFromCenter(1);
            builder.SetCollisionShapeDistanceToRightEdgeFromCenter(2);
            builder.SetCollisionShapeDistanceToTopEdgeFromCenter(5);
            builder.SetCollisionShapeDistanceToBottomEdgeFromCenter(5);

            return builder.Build();
        }
    }
}