using Org.Ethasia.Fundetected.Core.Map;

namespace Org.Ethasia.Fundetected.Interactors.Initialization
{
    public class PlayerStartingStatsFactory
    {
        ICharacterClassMasterDataProvider characterClassMasterDataProvider;

        public PlayerCharacterBaseStats CreateBaseStats(CharacterClasses characterClass)
        {
            CharacterClassMasterData masterData = GetMasterData(characterClass);

            DamageRange rightHand = new DamageRange(masterData.MinRightHandBasePhysicalDamageWithMeleeAttacks, masterData.MaxRightHandBasePhysicalDamageWithMeleeAttacks);
            DamageRange leftHand = new DamageRange(masterData.MinLeftHandBasePhysicalDamageWithMeleeAttacks, masterData.MaxLeftHandBasePhysicalDamageWithMeleeAttacks);

            return new PlayerCharacterBaseStats.PlayerCharacterBaseStatsBuilder()
                .SetLevel(1)
                .SetIntelligence(masterData.Intelligence)
                .SetAgility(masterData.Agility)
                .SetStrength(masterData.Strength)
                .SetMaxLife(masterData.Life)
                .SetMaxMana(masterData.Mana)
                .SetEvasionRating(masterData.EvasionRating)
                .SetRightHandPhysicalDamageWithMeleeAttacks(rightHand)
                .SetLeftHandPhysicalDamageWithMeleeAttacks(leftHand)
                .SetAttacksPerSecond(masterData.AttacksPerSecond)
                .SetMovementSpeed(masterData.MovementSpeed)
                .Build();
        }

        private CharacterClassMasterData GetMasterData(CharacterClasses characterClass)
        {
            characterClassMasterDataProvider = IoAdaptersFactoryForInteractors.GetInstance().GetCharacterClassMasterDataProviderInstance();

            switch (characterClass)
            {
                case CharacterClasses.JOCK: return characterClassMasterDataProvider.CreateJockMasterData();
                case CharacterClasses.DUELIST: return characterClassMasterDataProvider.CreateDuelistMasterData();
                case CharacterClasses.BATTLE_MAGE: return characterClassMasterDataProvider.CreateBattleMageMasterData();
                case CharacterClasses.ZOOMER: return characterClassMasterDataProvider.CreateZoomerMasterData();
                case CharacterClasses.MAGICIAN: return characterClassMasterDataProvider.CreateMagicianMasterData();
                case CharacterClasses.CUCK: return characterClassMasterDataProvider.CreateCuckMasterData();
            }

            return new CharacterClassMasterData();
        }
    }
}