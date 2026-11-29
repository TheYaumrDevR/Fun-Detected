using Org.Ethasia.Fundetected.Core.Map;

namespace Org.Ethasia.Fundetected.Interactors.Persistence
{
    public class SavePlayerCharacterInteractor
    {
        private PlayerCharacterPersistenceContextConverter converter = new PlayerCharacterPersistenceContextConverter();

        public virtual void SaveActivePlayerCharacter()
        {
            Area area = Area.ActiveArea;

            if (area == null || area.Player == null)
            {
                return;
            }

            GamePersistenceContext context = new GamePersistenceContext();
            context.Player = converter.Convert(area.Player, area);

            IGamePersistenceService persistenceService = IoAdaptersFactoryForInteractors.GetInstance().GetGamePersistenceServiceInstance();
            persistenceService.Save(context);
        }
    }
}