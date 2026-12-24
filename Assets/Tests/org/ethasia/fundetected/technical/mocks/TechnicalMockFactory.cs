using Org.Ethasia.Fundetected.Interactors;
using Org.Ethasia.Fundetected.Ioadapters.Presentation;
using Org.Ethasia.Fundetected.Ioadapters.Technical;

namespace Org.Ethasia.Fundetected.Technical.Mocks
{
    public class TechnicalMockFactory : TechnicalFactory
    {
        private static GuiWindowsControllerMock guiWindowsControllerMockInstance = new GuiWindowsControllerMock();
        private MainMenuWindowMock mainMenuWindowMock = new MainMenuWindowMock();
        private FileStoreMock fileStoreMock = new FileStoreMock();
        private JsonSerializerMock jsonSerializerMock = new JsonSerializerMock();
        private SaveLocationProviderMock saveLocationProviderMock = new SaveLocationProviderMock();

        public ApplicationQuitActionMock LastCreatedApplicationQuitAction
        {
            get;
            private set;
        }

        public static GuiWindowsControllerMock GetGuiWindowsControllerMockInstance()
        {
            return guiWindowsControllerMockInstance;
        }

        public override XmlFiles CreateXmlFiles()
        {
            return new XmlFilesMock();
        }

        public override IAnimatedCharactersInitializer GetEnemyInitializerInstance()
        {
            return null;
        }

        public override IAnimatedCharactersInitializer GetPlayerCharacterInitializerInstance()
        {
            return null;
        }

        public override IFloatingDamageTextRenderer GetFloatingDamageTextRendererInstance()
        {
            return null;
        }

        public override IHitboxDebugShapeRenderer GetHitboxDebugShapeRendererInstance()
        {
            return null;
        }

        public override ISoundPlayer GetSoundPlayerInstance()
        {
            return null;
        }

        public override IResourceBarRenderer GetResourceBarRendererInstance()
        {
            return null;
        }

        public override IExperienceBarRenderer GetExperienceBarRendererInstance()
        {
            return null;
        }

        public override ITileMapRenderer GetTileMapRendererInstance()
        {
            return new TileMapRendererMock();
        }

        public override IPortalRenderer GetPortalRendererInstance()
        {
            return null;
        }

        public override IInteractablesRenderer GetInteractablesRendererInstance()
        {
            return null;
        }

        public override IGuiWindowsController GetGuiWindowsControllerInstance()
        {
            return guiWindowsControllerMockInstance;
        }

        public override IItemTooltipPresenter GetItemTooltipPresenterInstance()
        {
            return null;
        }

        public override IDroppableItemRenderer GetDroppableItemRendererInstance()
        {
            return null;
        }

        public override ILocalizationGateway CreateLocalizationGateway()
        {
            return new LocalizationGatewayMock();
        }

        public override IEnumLocalizationGateway CreateEnumLocalizationGateway()
        {
            return new EnumLocalizationGatewayMock();
        }

        public override IIconOnCursorRenderer GetIconOnCursorRendererInstance()
        {
            return null;
        }

        public override IUiRenderer GetUiRendererInstance()
        {
            return null;
        }

        public override IStaticPlaceablesRenderer GetStaticPlaceablesRendererInstance()
        {
            return null;
        }

        public override IFileStore GetFileStoreInstance()
        {
            return fileStoreMock;
        }

        public override IJsonSerializer GetJsonSerializerInstance()
        {
            return jsonSerializerMock;
        }

        public override ISaveLocationProvider GetSaveLocationProviderInstance()
        {
            return saveLocationProviderMock;
        }

        public override IApplicationQuitAction CreateApplicationQuitAction()
        {
            LastCreatedApplicationQuitAction = new ApplicationQuitActionMock();
            return LastCreatedApplicationQuitAction;
        }

        public override IMainMenuWindow GetMainMenuWindowInstance()
        {
            return mainMenuWindowMock;
        }

        public override ITitleScreenMainMenu GetTitleScreenMainMenuInstance()
        {
            return null;
        }

        public override ISceneLoader CreateSceneLoader()
        {
            return null;
        }
    }
}