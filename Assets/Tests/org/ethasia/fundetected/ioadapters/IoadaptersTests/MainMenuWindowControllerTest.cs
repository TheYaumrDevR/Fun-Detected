using NUnit.Framework;

using Org.Ethasia.Fundetected.Ioadapters.Technical;
using Org.Ethasia.Fundetected.Technical.Mocks;

namespace Org.Ethasia.Fundetected.Ioadapters.Controllers
{
    public class MainMenuWindowControllerTest
    {
        private TechnicalMockFactory factory;
        private MainMenuWindowMock mainMenuWindow;
        private GuiWindowsControllerMock guiWindowsController;
        private MainMenuWindowController testCandidate;

        [SetUp]
        public void SetUp()
        {
            factory = new TechnicalMockFactory();
            TechnicalFactory.SetInstance(factory);

            mainMenuWindow = (MainMenuWindowMock) factory.GetMainMenuWindowInstance();
            guiWindowsController = (GuiWindowsControllerMock) factory.GetGuiWindowsControllerInstance();

            testCandidate = new MainMenuWindowController();
        }

        [Test]
        public void TestSaveClickedOpensSaveConfirmationDialog()
        {
            mainMenuWindow.RaiseSaveClicked();

            Assert.That(guiWindowsController.LastTitleKey, Is.EqualTo("save-game-confirmation-title"));
            Assert.That(guiWindowsController.LastTextKey, Is.EqualTo("save-game-confirmation-text"));
            Assert.That(guiWindowsController.LastConfirmCallback, Is.Not.Null);
        }

        [Test]
        public void TestQuitClickedOpensQuitConfirmationDialog()
        {
            mainMenuWindow.RaiseQuitClicked();

            Assert.That(guiWindowsController.LastTitleKey, Is.EqualTo("quit-game-confirmation-title"));
            Assert.That(guiWindowsController.LastTextKey, Is.EqualTo("quit-game-confirmation-text"));
            Assert.That(guiWindowsController.LastConfirmCallback, Is.Not.Null);
        }

        [Test]
        public void TestQuitIsNotExecutedBeforeConfirmation()
        {
            mainMenuWindow.RaiseQuitClicked();

            Assert.That(factory.LastCreatedApplicationQuitAction.QuitWasCalled, Is.False);
        }

        [Test]
        public void TestConfirmingQuitDialogQuitsApplication()
        {
            mainMenuWindow.RaiseQuitClicked();

            guiWindowsController.LastConfirmCallback();

            Assert.That(factory.LastCreatedApplicationQuitAction.QuitWasCalled, Is.True);
        }

        [Test]
        public void TestConfirmingSaveDialogDoesNotQuitApplication()
        {
            mainMenuWindow.RaiseSaveClicked();

            guiWindowsController.LastConfirmCallback();

            Assert.That(factory.LastCreatedApplicationQuitAction.QuitWasCalled, Is.False);
        }
    }
}