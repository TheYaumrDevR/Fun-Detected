using Org.Ethasia.Fundetected.Ioadapters.Technical;

namespace Org.Ethasia.Fundetected.Ioadapters.Controllers
{
    public class TitleScreenMainMenuController
    {
        private ITitleScreenMainMenu titleScreenMainMenu;
        private SceneSwitcher sceneSwitcher;
        private IApplicationQuitAction applicationQuitAction;

        public TitleScreenMainMenuController()
        {
            TechnicalFactory factory = TechnicalFactory.GetInstance();

            titleScreenMainMenu = factory.GetTitleScreenMainMenuInstance();
            sceneSwitcher = new SceneSwitcher();
            applicationQuitAction = factory.CreateApplicationQuitAction();

            titleScreenMainMenu.NewCharacterClicked += OnNewCharacterClicked;
            titleScreenMainMenu.LoadCharacterClicked += OnLoadCharacterClicked;
            titleScreenMainMenu.QuitClicked += OnQuitClicked;
        }

        private void OnNewCharacterClicked()
        {
            sceneSwitcher.SwitchToCharacterCreation();
        }

        private void OnLoadCharacterClicked()
        {
            sceneSwitcher.SwitchToCharacterSelection();
        }

        private void OnQuitClicked()
        {
            applicationQuitAction.Quit();
        }
    }
}