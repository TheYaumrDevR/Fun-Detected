using Org.Ethasia.Fundetected.Core;
using Org.Ethasia.Fundetected.Core.Items;
using Org.Ethasia.Fundetected.Ioadapters.Technical;

namespace Org.Ethasia.Fundetected.Ioadapters
{
    public class SoundPresenter : ISoundPresenter
    {
        public void PlayEnemyHitSound(string audioSourceId)
        {
            ISoundPlayer soundPlayer = TechnicalFactory.GetInstance().GetSoundPlayerInstance();

            if (null != soundPlayer)
            {
                soundPlayer.PlayEnemyHitSound(audioSourceId);
            }
        }

        public void PlayPortalTransitionSound()
        {
            ISoundPlayer soundPlayer = TechnicalFactory.GetInstance().GetSoundPlayerInstance();

            if (null != soundPlayer)
            {
                soundPlayer.PlayPortalTransitionSound();
            }
        }

        public void PlayHealingWellUseSound(string audioSourceId)
        {
            ISoundPlayer soundPlayer = TechnicalFactory.GetInstance().GetSoundPlayerInstance();

            if (null != soundPlayer)
            {
                soundPlayer.PlayHealingWellUseSound(audioSourceId);
            }
        }

        public void PlayItemDropSound(string audioSourceId)
        {
            ISoundPlayer soundPlayer = TechnicalFactory.GetInstance().GetSoundPlayerInstance();

            if (null != soundPlayer)
            {
                soundPlayer.PlayItemDropSound(audioSourceId);
            }
        }

        public void PlayItemDropSound()
        {
            ISoundPlayer soundPlayer = TechnicalFactory.GetInstance().GetSoundPlayerInstance();

            if (null != soundPlayer)
            {
                soundPlayer.PlayItemDropSound();
            }
        }

        public void PlayNormalItemDroppedSound()
        {
            ISoundPlayer soundPlayer = TechnicalFactory.GetInstance().GetSoundPlayerInstance();

            if (null != soundPlayer)
            {
                soundPlayer.PlayNormalItemDroppedSound();
            }
        }

        public void PlayLatentItemDroppedSound()
        {
            ISoundPlayer soundPlayer = TechnicalFactory.GetInstance().GetSoundPlayerInstance();

            if (null != soundPlayer)
            {
                soundPlayer.PlayLatentItemDroppedSound();
            }
        }

        public void PlayDroppedItemPickedUpSound()
        {
            ISoundPlayer soundPlayer = TechnicalFactory.GetInstance().GetSoundPlayerInstance();

            if (null != soundPlayer)
            {
                soundPlayer.PlayDroppedItemPickedUpSound();
            }
        }

        public void PlayInventoryGrabItemSound()
        {
            ISoundPlayer soundPlayer = TechnicalFactory.GetInstance().GetSoundPlayerInstance();

            if (null != soundPlayer)
            {
                soundPlayer.PlayInventoryGrabItemSound();
            }
        }

        public void PlayLevelUpSound()
        {
            ISoundPlayer soundPlayer = TechnicalFactory.GetInstance().GetSoundPlayerInstance();

            if (null != soundPlayer)
            {
                soundPlayer.PlayLevelUpSound();
            }
        }

        public void PlayPlayerDeathSound()
        {
            ISoundPlayer soundPlayer = TechnicalFactory.GetInstance().GetSoundPlayerInstance();

            if (null != soundPlayer)
            {
                soundPlayer.PlayPlayerDeathSound();
            }
        }

        public void PlayPlayerGraveStoneGroundHitSound()
        {
            ISoundPlayer soundPlayer = TechnicalFactory.GetInstance().GetSoundPlayerInstance();

            if (null != soundPlayer)
            {
                soundPlayer.PlayPlayerGraveStoneGroundHitSound();
            }
        }

        public void PlayItemMaterialSound(ItemMaterials itemMaterial)
        {
            ISoundPlayer soundPlayer = TechnicalFactory.GetInstance().GetSoundPlayerInstance();

            if (null != soundPlayer)
            {
                soundPlayer.PlayItemMaterialSound(itemMaterial.ToString());
            }
        }
    }
}