using Org.Ethasia.Fundetected.Interactors;
using Org.Ethasia.Fundetected.Interactors.Persistence;
using Org.Ethasia.Fundetected.Ioadapters.Technical;

namespace Org.Ethasia.Fundetected.Ioadapters.Controllers
{
    public class MainMenuWindowController
    {
        private const string SAVE_TITLE_KEY = "save-game-confirmation-title";
        private const string SAVE_TEXT_KEY = "save-game-confirmation-text";
        private const string QUIT_TITLE_KEY = "quit-game-confirmation-title";
        private const string QUIT_TEXT_KEY = "quit-game-confirmation-text";

        private IMainMenuWindow mainMenuWindow;
        private IGuiWindowsController guiWindowsController;
        private IApplicationQuitAction applicationQuitAction;
        private SavePlayerCharacterInteractor savePlayerCharacterInteractor;

        public MainMenuWindowController()
        {
            TechnicalFactory factory = TechnicalFactory.GetInstance();

            mainMenuWindow = factory.GetMainMenuWindowInstance();
            guiWindowsController = factory.GetGuiWindowsControllerInstance();
            applicationQuitAction = factory.CreateApplicationQuitAction();
            savePlayerCharacterInteractor = InternalInteractorsFactory.GetInstance().CreateSavePlayerCharacterInteractor();

            mainMenuWindow.SaveClicked += OnSaveClicked;
            mainMenuWindow.QuitClicked += OnQuitClicked;
        }

        private void OnSaveClicked()
        {
            guiWindowsController.OpenConfirmationDialog(SAVE_TITLE_KEY, SAVE_TEXT_KEY, SaveGame);
        }

        private void OnQuitClicked()
        {
            guiWindowsController.OpenConfirmationDialog(QUIT_TITLE_KEY, QUIT_TEXT_KEY, QuitGame);
        }

        private void SaveGame()
        {
            savePlayerCharacterInteractor.SaveActivePlayerCharacter();
        }

        private void QuitGame()
        {
            applicationQuitAction.Quit();
        }
    }
}