using Org.Ethasia.Fundetected.Ioadapters.Technical;

namespace Org.Ethasia.Fundetected.Ioadapters.Controllers
{
    public class TitleScreenMainMenuController
    {
        private const string CHARACTER_CREATION_SCENE = "CharacterCreation";
        private const string CHARACTER_LOAD_SCENE = "CharacterLoad";

        private ITitleScreenMainMenu titleScreenMainMenu;
        private ISceneLoader sceneLoader;
        private IApplicationQuitAction applicationQuitAction;

        public TitleScreenMainMenuController()
        {
            TechnicalFactory factory = TechnicalFactory.GetInstance();

            titleScreenMainMenu = factory.GetTitleScreenMainMenuInstance();
            sceneLoader = factory.CreateSceneLoader();
            applicationQuitAction = factory.CreateApplicationQuitAction();

            titleScreenMainMenu.NewCharacterClicked += OnNewCharacterClicked;
            titleScreenMainMenu.LoadCharacterClicked += OnLoadCharacterClicked;
            titleScreenMainMenu.QuitClicked += OnQuitClicked;
        }

        private void OnNewCharacterClicked()
        {
            sceneLoader.LoadScene(CHARACTER_CREATION_SCENE);
        }

        private void OnLoadCharacterClicked()
        {
            sceneLoader.LoadScene(CHARACTER_LOAD_SCENE);
        }

        private void OnQuitClicked()
        {
            applicationQuitAction.Quit();
        }
    }
}