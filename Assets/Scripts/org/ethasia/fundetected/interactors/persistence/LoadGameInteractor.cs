using Org.Ethasia.Fundetected.Core.Map;
using Org.Ethasia.Fundetected.Interactors.Initialization;

namespace Org.Ethasia.Fundetected.Interactors.Persistence
{
    public class LoadGameInteractor
    {
        private PlayerCharacterSpawner spawner = new PlayerCharacterSpawner();

        public PlayerCharacter RestorePlayerCharacter(PlayerCharacterPersistenceContext context)
        {
            return new PersistenceContextToPlayerCharacterConverter().Convert(context, spawner.CreateMeleeHitArcProperties(), spawner.CreateBoundingBox());
        }

        public void StartGame(PlayerCharacter playerCharacter)
        {
            spawner.SpawnAndPresent(playerCharacter);
        }
    }
}