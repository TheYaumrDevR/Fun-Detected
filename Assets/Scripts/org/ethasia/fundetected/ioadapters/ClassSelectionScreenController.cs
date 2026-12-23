using Org.Ethasia.Fundetected.Core;
using Org.Ethasia.Fundetected.Core.Map;
using Org.Ethasia.Fundetected.Interactors.Initialization;
using Org.Ethasia.Fundetected.Ioadapters.Technical;

namespace Org.Ethasia.Fundetected.Ioadapters
{
    public class ClassSelectionScreenController
    {     
        private const string MAIN_GAME_SCENE = "MainGame";

        private StartGameInteractor startGameInteractor;
        private ISceneLoader sceneLoader;

        public ClassSelectionScreenController()
        {
            startGameInteractor = new StartGameInteractor();
            sceneLoader = TechnicalFactory.GetInstance().CreateSceneLoader();
        }

        public void OnClassConfirmed(CharacterClasses characterClass, string characterName)
        {
            if (CharacterNameValidator.Validate(characterName) != CharacterNameValidationResult.VALID)
            {
                return;
            }

            sceneLoader.LoadScene(MAIN_GAME_SCENE);
            startGameInteractor.CreateCharacterAndStartGame(characterClass, characterName);
        }
    }
}
