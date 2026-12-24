using System.Collections.Generic;

namespace Org.Ethasia.Fundetected.Interactors.Persistence
{
    public class LoadSaveGamesInteractor
    {
        public virtual List<GamePersistenceContext> LoadAllSaveGames()
        {
            IGamePersistenceService persistenceService = IoAdaptersFactoryForInteractors.GetInstance().GetGamePersistenceServiceInstance();
            return persistenceService.LoadAll();
        }
    }
}