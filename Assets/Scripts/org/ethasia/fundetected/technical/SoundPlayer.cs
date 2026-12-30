using System;
using System.Collections.Generic;
using UnityEngine;

using Org.Ethasia.Fundetected.Core;
using Org.Ethasia.Fundetected.Core.Map;
using Org.Ethasia.Fundetected.Ioadapters.Technical;

namespace Org.Ethasia.Fundetected.Technical
{
    public class SoundPlayer : MonoBehaviour, ISoundPlayer
    {
        private static SoundPlayer instance;
        private Dictionary<string, AudioSource> audioSourcesById;
        private Dictionary<string, AudioSource> permanentAudioSourcesById;
        private Dictionary<string, Action<string>> soundMethodsById;
        private Dictionary<string, AudioClip> itemMaterialSoundsByName;
        private readonly Dictionary<string, AudioClip> loadedClipsByPath = new Dictionary<string, AudioClip>();

        public AudioSource globalAudioSource;
        public AudioClip enemyHitSound;
        public AudioClip swingSoundOne;
        public AudioClip swingSoundTwo;
        public AudioClip portalTransitionSound;
        public AudioClip healingWellUseSound;
        public AudioClip uiWindowOpenSound;
        public AudioClip mouseClickSound;
        public AudioClip itemDropSound;
        public AudioClip normalItemDroppedSound;
        public AudioClip latentItemDroppedSound;
        public AudioClip droppedItemPickedUpSound;
        public AudioClip inventoryGrabItemSound;
        public AudioClip levelUpSound;
        public AudioClip playerDeathSound;
        public AudioClip playerGraveStoneGroundHitSound;

        public AudioClip metalWeaponItemMaterialSound;
        public AudioClip leatherArmorItemMaterialSound;
        public AudioClip metalRingItemMaterialSound;

        public static SoundPlayer GetInstance()
        {
            return instance;
        }

        public SoundPlayer()
        {
            soundMethodsById = new Dictionary<string, Action<string>>();
            soundMethodsById.Add("PlayRandomSwingSound", PlayRandomSwingSound);
            soundMethodsById.Add("PlayAnimatedThornbushDeathSound", PlayAnimatedThornbushDeathSound);
        }

        void Awake()
        {
            instance = this;

            itemMaterialSoundsByName = new Dictionary<string, AudioClip>
            {
                { "METAL_WEAPON", metalWeaponItemMaterialSound },
                { "LEATHER_ARMOR", leatherArmorItemMaterialSound },
                { "METAL_RING", metalRingItemMaterialSound }
            };
        }

        public void AddAudioSource(string audioSourceId, AudioSource audioSource)
        {
            if (null == audioSourcesById)
            {
                audioSourcesById = new Dictionary<string, AudioSource>();
            }

            audioSourcesById.Add(audioSourceId, audioSource);
        }

        public void AddPermanentAudioSource(string audioSourceId, AudioSource audioSource)
        {
            if (null == permanentAudioSourcesById)
            {
                permanentAudioSourcesById = new Dictionary<string, AudioSource>();
            }

            permanentAudioSourcesById.Add(audioSourceId, audioSource);
        }

        public void ClearAudioSources()
        {
            audioSourcesById?.Clear();
        }

        public void PlaySoundFromPath(string soundFilePath, string audioSourceId)
        {
            AudioSource audioSource = GetAudioSourceById(audioSourceId);

            if (null == audioSource)
            {
                return;
            }

            AudioClip clip = GetOrLoadClip(soundFilePath);

            if (null != clip)
            {
                audioSource.PlayOneShot(clip);
            }
        }

        public void PlayEnemyHitSound(string audioSourceId)
        {
            AudioSource audioSource = GetAudioSourceById(audioSourceId);

            if (null != audioSource)
            {
                audioSource.PlayOneShot(enemyHitSound);
            }
        }

        public void PlayPortalTransitionSound()
        {
            globalAudioSource.PlayOneShot(portalTransitionSound);
        }

        public void PlayHealingWellUseSound(string audioSourceId)
        {
            AudioSource audioSource = GetAudioSourceById(audioSourceId);

            if (null != audioSource)
            {
                audioSource.PlayOneShot(healingWellUseSound);
            }
        }

        public void PlayItemDropSound(string audioSourceId)
        {
            AudioSource audioSource = GetAudioSourceById(audioSourceId);

            if (null != audioSource)
            {
                audioSource.PlayOneShot(itemDropSound);
            }
        }

        public void PlayItemDropSound()
        {
            globalAudioSource.PlayOneShot(itemDropSound);
        }

        public void PlayUiWindowOpenSound()
        {
            globalAudioSource.PlayOneShot(uiWindowOpenSound);
        }

        public void PlayMouseClickSound()
        {
            globalAudioSource.PlayOneShot(mouseClickSound);
        }

        public void PlayNormalItemDroppedSound()
        {
            globalAudioSource.PlayOneShot(normalItemDroppedSound);
        }

        public void PlayLatentItemDroppedSound()
        {
            globalAudioSource.PlayOneShot(latentItemDroppedSound);
        }

        public void PlayDroppedItemPickedUpSound()
        {
            globalAudioSource.PlayOneShot(droppedItemPickedUpSound);
        }

        public void PlayInventoryGrabItemSound()
        {
            globalAudioSource.PlayOneShot(inventoryGrabItemSound);
        }

        public void PlayLevelUpSound()
        {
            globalAudioSource.PlayOneShot(levelUpSound);
        }

        public void PlayPlayerDeathSound()
        {
            globalAudioSource.PlayOneShot(playerDeathSound);
        }

        public void PlayPlayerGraveStoneGroundHitSound()
        {
            globalAudioSource.PlayOneShot(playerGraveStoneGroundHitSound);
        }

        public void PlayItemMaterialSound(string itemMaterialName)
        {
            if (itemMaterialSoundsByName.ContainsKey(itemMaterialName))
            {
                globalAudioSource.PlayOneShot(itemMaterialSoundsByName[itemMaterialName]);
            }
        }

        public void CallSoundMethodById(string soundMethodId, string audioSourceId)
        {
            if (soundMethodsById.ContainsKey(soundMethodId))
            {
                soundMethodsById[soundMethodId](audioSourceId);
            }
        }

        private void PlayRandomSwingSound(string audioSourceId)
        {
            IRandomNumberGenerator rng = IoAdaptersFactoryForCore.GetInstance().GetRandomNumberGeneratorInstance();
            int randomNumber = rng.GenerateRandomPositiveInteger(1);

            AudioSource audioSource = GetAudioSourceById(audioSourceId);

            if (null != audioSource)
            {
                if (0 == randomNumber)
                {
                    audioSource.PlayOneShot(swingSoundOne);
                }
                else
                {
                    audioSource.PlayOneShot(swingSoundTwo);
                }
            }
        }

        private void PlayAnimatedThornbushDeathSound(string audioSourceId)
        {
            PlaySoundFromPath("Sounds/NPC/Enemy/Regular/Death/AnimatedThornbush", audioSourceId);
        }

        private AudioSource GetAudioSourceById(string audioSourceId)
        {
            if (null != audioSourcesById && audioSourcesById.ContainsKey(audioSourceId))
            {
                return audioSourcesById[audioSourceId];
            }         
            else if (null != permanentAudioSourcesById && permanentAudioSourcesById.ContainsKey(audioSourceId))
            {
                return permanentAudioSourcesById[audioSourceId];                
            }

            return null;
        }

        private AudioClip GetOrLoadClip(string soundFilePath)
        {
            if (loadedClipsByPath.TryGetValue(soundFilePath, out AudioClip cachedClip))
            {
                return cachedClip;
            }

            AudioClip result = Resources.Load<AudioClip>(soundFilePath);

            if (null == result)
            {
                Debug.LogWarning($"No AudioClip found at Resources path '{soundFilePath}'");
                return null;
            }

            loadedClipsByPath.Add(soundFilePath, result);
            return result;
        }
    }
}