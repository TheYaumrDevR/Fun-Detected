using System.Collections.Generic;

namespace Org.Ethasia.Fundetected.Interactors.Persistence
{
    public interface IGamePersistenceService
    {
        void Save(GamePersistenceContext context);
        List<GamePersistenceContext> LoadAll();
    }
}