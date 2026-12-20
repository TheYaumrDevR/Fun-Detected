using System.Collections.Generic;

using Org.Ethasia.Fundetected.Core;
using Org.Ethasia.Fundetected.Core.Combat;
using Org.Ethasia.Fundetected.Core.Map;
using Org.Ethasia.Fundetected.Interactors.Combat;
using Org.Ethasia.Fundetected.Interactors.Map;
using Org.Ethasia.Fundetected.Interactors.Presentation;

namespace Org.Ethasia.Fundetected.Interactors.Initialization
{
    public class StartGameInteractor
    {
        private ICharacterClassMasterDataProvider characterClassMasterDataProvider;
        private IMeleeHitArcMasterDataProvider meleeHitArcMasterDataProvider;
        private IPlayerBoundingBoxMasterDataProvider playerBoundingBoxMasterDataProvider;

        public StartGameInteractor()
        {
            characterClassMasterDataProvider = IoAdaptersFactoryForInteractors.GetInstance().GetCharacterClassMasterDataProviderInstance();
            meleeHitArcMasterDataProvider = IoAdaptersFactoryForInteractors.GetInstance().GetMeleeHitArcMasterDataProviderInstance();
            playerBoundingBoxMasterDataProvider = IoAdaptersFactoryForInteractors.GetInstance().GetPlayerBoundingBoxMasterDataProviderInstance();
        }

        public void CreateCharacterAndStartGame(CharacterClasses characterClass, string playerName)
        {
            playerName = playerName.Trim();
            
            CharacterCreationMasterData playerCharacterBaseStats = CreateCharacterCreationMasterDataFromSelectedCharacterTraits(characterClass); 
            PlayerCharacter playerCharacter = CreatePlayerCharacterFromStartingStats(playerName, characterClass, playerCharacterBaseStats);

            AreaSwitchingInteractor areaSwitchingInteractor = new AreaSwitchingInteractor();
            areaSwitchingInteractor.SpawnPlayerIntoNewMap("Hills West of Sventara", playerCharacter);

            Position playerPosition = new Position(Area.ActiveArea.GetPlayerPositionX(), Area.ActiveArea.GetPlayerPositionY());

            AnimationPresentationContext animationContext = new AnimationPresentationContext
            {
                AnimationSpeedMultiplierStatProvider = binding => GetPlayerStatValueForAnimationSpeedBinding(playerCharacter, binding)
            };

            IoAdaptersFactoryForInteractors.GetInstance().GetPlayerCharacterPresenterInstance().PresentPlayer(playerName, playerPosition, animationContext);
        }

        private CharacterCreationMasterData CreateCharacterCreationMasterDataFromSelectedCharacterTraits(CharacterClasses characterClass)
        {
            MeleeHitArcMasterData meleeHitArcMasterData = CreateMeleeHitArcMasterDataBasedOnCharacterBodyType();
            BoundingBoxMasterData playerBoundingBoxMasterData = CreatePlayerBoundingBoxMasterDataBasedOnCharacterBodyType();

            return new CharacterCreationMasterData
            {
                MeleeHitArcMasterData = meleeHitArcMasterData,
                BoundingBoxMasterData = playerBoundingBoxMasterData
            };
        }          

        private MeleeHitArcMasterData CreateMeleeHitArcMasterDataBasedOnCharacterBodyType()
        {
            return meleeHitArcMasterDataProvider.CreateFemaleCharacterOneMeleeHitArcMasterData();
        }

        private BoundingBoxMasterData CreatePlayerBoundingBoxMasterDataBasedOnCharacterBodyType()
        {
            return playerBoundingBoxMasterDataProvider.CreateFemaleCharacterOneBoundingBoxMasterData();
        }

        private PlayerCharacter CreatePlayerCharacterFromStartingStats(string playerName, CharacterClasses characterClass, CharacterCreationMasterData playerCharacterBaseStats)
        {
            MeleeHitArcMasterData meleeHitArcMasterData = playerCharacterBaseStats.MeleeHitArcMasterData;

            PlayerStartingStatsFactory playerStartingStatsFactory = new PlayerStartingStatsFactory();
            PlayerCharacterBaseStats startingStats = playerStartingStatsFactory.CreateBaseStats(characterClass);

            MeleeHitArcProperties meleeHitArcProperties = new MeleeHitArcProperties();

            meleeHitArcProperties.HitArcStartAngle = meleeHitArcMasterData.HitArcStartAngle;
            meleeHitArcProperties.HitArcEndAngle = meleeHitArcMasterData.HitArcEndAngle;
            meleeHitArcProperties.HitArcRadius = meleeHitArcMasterData.HitArcRadius;
            meleeHitArcProperties.HitArcCenterXOffset = meleeHitArcMasterData.HitArcCenterXOffset;
            meleeHitArcProperties.HitArcCenterYOffset = meleeHitArcMasterData.HitArcCenterYOffset;

            BoundingBox playerBoundingBox = CreatePlayerBoundingBoxFromMasterData(playerCharacterBaseStats.BoundingBoxMasterData); 

            PlayerCharacter result = new PlayerCharacter.PlayerCharacterBuilder()
                .SetName(playerName)
                .SetFacingDirection(FacingDirection.RIGHT)
                .SetCharacterClass(characterClass)
                .SetPlayerCharacterBaseStats(startingStats)
                .SetMeleeHitArcProperties(meleeHitArcProperties)
                .SetBoundingBox(playerBoundingBox)
                .Build();  

            result.TotalStats.FullHeal(); 

            return result;         
        }

        private BoundingBox CreatePlayerBoundingBoxFromMasterData(BoundingBoxMasterData boundingBoxMasterData)
        {
            return new BoundingBox
                .Builder()
                .SetDistanceToLeftEdge(boundingBoxMasterData.DistanceToLeftEdge)
                .SetDistanceToRightEdge(boundingBoxMasterData.DistanceToRightEdge)
                .SetDistanceToTopEdge(boundingBoxMasterData.DistanceToTopEdge)
                .SetDistanceToBottomEdge(boundingBoxMasterData.DistanceToBottomEdge)
                .Build();
        }

        private float GetPlayerStatValueForAnimationSpeedBinding(PlayerCharacter playerCharacter, AnimationSpeedStatBindings binding)
        {
            var totalStats = playerCharacter.TotalStats;

            switch (binding)
            {
                case AnimationSpeedStatBindings.ATTACK_SPEED_RIGHT:
                    return (float)totalStats.RightHandAttacksPerSecond;
                case AnimationSpeedStatBindings.ATTACK_SPEED_LEFT:
                    return (float)totalStats.LeftHandAttacksPerSecond;
                case AnimationSpeedStatBindings.CAST_SPEED:
                    return (float)totalStats.RightHandAttacksPerSecond;
                default:
                    return 1f;
            }
        }
    }
}