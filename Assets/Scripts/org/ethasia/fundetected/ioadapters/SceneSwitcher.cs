using Org.Ethasia.Fundetected.Interactors.Presentation;
using Org.Ethasia.Fundetected.Ioadapters.Technical;

namespace Org.Ethasia.Fundetected.Ioadapters
{
    public class SceneSwitcher : ISceneSwitcher
    {
        private const string MAIN_MENU_SCENE = "MainMenu";
        private const string CHARACTER_CREATION_SCENE = "CharacterCreation";
        private const string CHARACTER_SELECTION_SCENE = "CharacterLoad";
        private const string GAME_SCENE = "MainGame";

        private ISceneLoader sceneLoader = TechnicalFactory.GetInstance().CreateSceneLoader();

        public void SwitchToMainMenu()
        {
            sceneLoader.LoadScene(MAIN_MENU_SCENE);
        }

        public void SwitchToCharacterCreation()
        {
            sceneLoader.LoadScene(CHARACTER_CREATION_SCENE);
        }

        public void SwitchToCharacterSelection()
        {
            sceneLoader.LoadScene(CHARACTER_SELECTION_SCENE);
        }

        public void SwitchToGame()
        {
            sceneLoader.LoadScene(GAME_SCENE);
        }
    }
}