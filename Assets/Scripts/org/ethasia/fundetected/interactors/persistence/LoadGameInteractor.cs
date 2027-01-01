using Org.Ethasia.Fundetected.Core.Map;
using Org.Ethasia.Fundetected.Interactors.Initialization;
using Org.Ethasia.Fundetected.Interactors.Map;

namespace Org.Ethasia.Fundetected.Interactors.Persistence
{
    public class LoadGameInteractor
    {
        private PlayerCharacterSpawner spawner = new PlayerCharacterSpawner();

        public void LoadCharacterAndStartGame(PlayerCharacterPersistenceContext context)
        {
            PlayerCharacter playerCharacter = new PersistenceContextToPlayerCharacterConverter()
                .Convert(context, spawner.CreateMeleeHitArcProperties(), spawner.CreateBoundingBox());

            IoAdaptersFactoryForInteractors.GetInstance().GetSceneSwitcherInstance().SwitchToGame();

            if (playerCharacter.IsDead)
            {
                ReviveInNearestTown(playerCharacter, context.AreaPosition.AreaId);
            }
            else
            {
                spawner.SpawnAndPresent(playerCharacter);
            }
        }

        private void ReviveInNearestTown(PlayerCharacter playerCharacter, string deathMapId)
        {
            playerCharacter.FullyHealHpAndMp();

            MapDefinition deathMap = IoAdaptersFactoryForInteractors.GetInstance()
                .GetMapDefinitionGatewayInstance()
                .LoadMapDefinition(deathMapId);

            // Like a respawn, a map without a town does not relocate the player
            if (string.IsNullOrEmpty(deathMap.NearestTownMapId))
            {
                spawner.SpawnAndPresent(playerCharacter);
            }
            else
            {
                spawner.SpawnAtPortalAndPresent(playerCharacter, deathMap.NearestTownMapId, deathMap.NearestTownPortalId);
            }
        }
    }
}