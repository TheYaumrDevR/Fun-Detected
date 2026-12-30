namespace Org.Ethasia.Fundetected.Ioadapters.Technical
{
    public interface ISoundPlayer
    {
        void PlayEnemyHitSound(string individualEnemyId);
        void PlayPortalTransitionSound();
        void CallSoundMethodById(string soundMethodId, string audioSourceId);
        void PlaySoundFromPath(string soundFilePath, string audioSourceId);
        void PlayHealingWellUseSound(string audioSourceId);
        void PlayUiWindowOpenSound();
        void PlayMouseClickSound();
        void PlayItemDropSound(string audioSourceId);
        void PlayItemDropSound();
        void PlayNormalItemDroppedSound();
        void PlayLatentItemDroppedSound();
        void PlayDroppedItemPickedUpSound();
        void PlayInventoryGrabItemSound();
        void PlayLevelUpSound();
        void PlayPlayerDeathSound();
        void PlayPlayerGraveStoneGroundHitSound();
        void PlayItemMaterialSound(string itemMaterialName);
    }
}