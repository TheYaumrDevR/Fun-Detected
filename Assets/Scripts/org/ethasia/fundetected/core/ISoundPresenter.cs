using Org.Ethasia.Fundetected.Core.Items;

namespace Org.Ethasia.Fundetected.Core
{
    public interface ISoundPresenter
    {
        void PlayEnemyHitSound(string audioSourceId);
        void PlayPortalTransitionSound();
        void PlayHealingWellUseSound(string audioSourceId);
        void PlayItemDropSound(string audioSourceId);
        void PlayItemDropSound();
        void PlayNormalItemDroppedSound();
        void PlayLatentItemDroppedSound();
        void PlayDroppedItemPickedUpSound();
        void PlayInventoryGrabItemSound();
        void PlayLevelUpSound();
        void PlayPlayerDeathSound();
        void PlayPlayerGraveStoneGroundHitSound();
        void PlayItemMaterialSound(ItemMaterials itemMaterial);
    }
}