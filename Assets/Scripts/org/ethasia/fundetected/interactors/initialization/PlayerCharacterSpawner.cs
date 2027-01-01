using Org.Ethasia.Fundetected.Core;
using Org.Ethasia.Fundetected.Core.Combat;
using Org.Ethasia.Fundetected.Core.Map;
using Org.Ethasia.Fundetected.Interactors.Combat;
using Org.Ethasia.Fundetected.Interactors.Map;
using Org.Ethasia.Fundetected.Interactors.Presentation;

namespace Org.Ethasia.Fundetected.Interactors.Initialization
{
    public class PlayerCharacterSpawner
    {
        private const string START_MAP = "Hills West of Sventara";

        public void SpawnAndPresent(PlayerCharacter playerCharacter)
        {
            new AreaSwitchingInteractor().SpawnPlayerIntoNewMap(START_MAP, playerCharacter);
            Present(playerCharacter);
        }

        public void SpawnAtPortalAndPresent(PlayerCharacter playerCharacter, string mapId, string portalId)
        {
            new AreaSwitchingInteractor().PortalPlayerIntoNewMap(mapId, portalId, playerCharacter);
            Present(playerCharacter);
        }

        public MeleeHitArcProperties CreateMeleeHitArcProperties()
        {
            MeleeHitArcMasterData masterData = IoAdaptersFactoryForInteractors.GetInstance()
                .GetMeleeHitArcMasterDataProviderInstance()
                .CreateFemaleCharacterOneMeleeHitArcMasterData();

            MeleeHitArcProperties result = new MeleeHitArcProperties();

            result.HitArcStartAngle = masterData.HitArcStartAngle;
            result.HitArcEndAngle = masterData.HitArcEndAngle;
            result.HitArcRadius = masterData.HitArcRadius;
            result.HitArcCenterXOffset = masterData.HitArcCenterXOffset;
            result.HitArcCenterYOffset = masterData.HitArcCenterYOffset;

            return result;
        }

        public BoundingBox CreateBoundingBox()
        {
            BoundingBoxMasterData masterData = IoAdaptersFactoryForInteractors.GetInstance()
                .GetPlayerBoundingBoxMasterDataProviderInstance()
                .CreateFemaleCharacterOneBoundingBoxMasterData();

            return new BoundingBox.Builder()
                .SetDistanceToLeftEdge(masterData.DistanceToLeftEdge)
                .SetDistanceToRightEdge(masterData.DistanceToRightEdge)
                .SetDistanceToTopEdge(masterData.DistanceToTopEdge)
                .SetDistanceToBottomEdge(masterData.DistanceToBottomEdge)
                .Build();
        }

        private void Present(PlayerCharacter playerCharacter)
        {
            Position playerPosition = new Position(Area.ActiveArea.GetPlayerPositionX(), Area.ActiveArea.GetPlayerPositionY());

            AnimationPresentationContext animationContext = new AnimationPresentationContext
            {
                AnimationSpeedMultiplierStatProvider = binding => GetPlayerStatValueForAnimationSpeedBinding(playerCharacter, binding)
            };

            IoAdaptersFactoryForInteractors.GetInstance().GetPlayerCharacterPresenterInstance().PresentPlayer(playerCharacter.Name, playerPosition, animationContext);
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