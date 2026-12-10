using Org.Ethasia.Fundetected.Interactors;
using Org.Ethasia.Fundetected.Ioadapters.Presentation;
using Org.Ethasia.Fundetected.Ioadapters.Technical;
using Org.Ethasia.Fundetected.Technical.UIToolkit;

namespace Org.Ethasia.Fundetected.Technical
{
    public class RealTechnicalFactory : TechnicalFactory
    {
        private PortalRendererDelayedInitializationProxy portalRenderer;
        private InteractablesRendererDelayedInitializationProxy interactablesRenderer;
        private UiRenderer uiRenderer;
        private StaticPlaceablesRendererDelayedInitializationProxy staticPlaceablesRenderer;
        private FileStoreImpl fileStore;
        private UnitySaveLocationProvider saveLocationProvider;
        private UnityJsonSerializer jsonSerializer;

        public override XmlFiles CreateXmlFiles()
        {
            return new XmlFilesImpl();
        }

        public override IAnimatedCharactersInitializer GetEnemyInitializerInstance()
        {
            return new EnemyRendererDelayedInitializationProxy(EnemyInitializerImpl.GetInstance());
        }

        public override IAnimatedCharactersInitializer GetPlayerCharacterInitializerInstance()
        {
            return new PlayerCharacterRendererDelayedInitializationProxy(PlayerCharacterInitializerImpl.GetInstance());
        }

        public override IFloatingDamageTextRenderer GetFloatingDamageTextRendererInstance()
        {
            return FloatingDamageTextRendererImpl.GetInstance();
        }

        public override IHitboxDebugShapeRenderer GetHitboxDebugShapeRendererInstance()
        {
            return HitboxDebugShapeRendererImpl.GetInstance();
        }

        public override ISoundPlayer GetSoundPlayerInstance()
        {
            return SoundPlayer.GetInstance();
        }

        public override IResourceBarRenderer GetResourceBarRendererInstance()
        {
            return ResourceBarRenderer.GetInstance();
        }

        public override IExperienceBarRenderer GetExperienceBarRendererInstance()
        {
            return ExperienceBarRenderer.GetInstance();
        }

        public override ITileMapRenderer GetTileMapRendererInstance()
        {
            TileMapRenderer result = TileMapRenderer.GetInstance();

            if (null == result)
            {
                return TileMapRendererDelayedInitializationProxy.GetInstance();
            }

            return result;
        }

        public override IPortalRenderer GetPortalRendererInstance()
        {
            if (null == portalRenderer)
            {
                portalRenderer = new PortalRendererDelayedInitializationProxy();
            }

            return portalRenderer;
        }

        public override IInteractablesRenderer GetInteractablesRendererInstance()
        {
            if (null == interactablesRenderer)
            {
                interactablesRenderer = new InteractablesRendererDelayedInitializationProxy();
            }

            return interactablesRenderer;
        }

        public override IGuiWindowsController GetGuiWindowsControllerInstance()
        {
            return GuiWindowsController.GetInstance();
        }

        public override IItemTooltipPresenter GetItemTooltipPresenterInstance()
        {
            return GuiWindowsController.GetInstance();
        }

        public override IDroppableItemRenderer GetDroppableItemRendererInstance()
        {
            return DroppableItemRenderer.GetInstance();
        }

        public override ILocalizationGateway CreateLocalizationGateway()
        {
            return new DictionaryBasedLocalizationGateway();
        }

        public override IEnumLocalizationGateway CreateEnumLocalizationGateway()
        {
            return new DictionaryBasedEnumLocalizationGateway();
        }

        public override IIconOnCursorRenderer GetIconOnCursorRendererInstance()
        {
            return IconOnCursorRenderer.GetInstance();
        }

        public override IUiRenderer GetUiRendererInstance()
        {
            if (uiRenderer == null)
            {
                uiRenderer = new UiRenderer();
            }

            return uiRenderer;
        }

        public override IStaticPlaceablesRenderer GetStaticPlaceablesRendererInstance()
        {
            if (null == staticPlaceablesRenderer)
            {
                staticPlaceablesRenderer = new StaticPlaceablesRendererDelayedInitializationProxy();
            }

            return staticPlaceablesRenderer;
        }

        public override IFileStore GetFileStoreInstance()
        {
            if (null == fileStore)
            {
                fileStore = new FileStoreImpl();
            }

            return fileStore;
        }

        public override ISaveLocationProvider GetSaveLocationProviderInstance()
        {
            if (null == saveLocationProvider)
            {
                saveLocationProvider = new UnitySaveLocationProvider();
            }

            return saveLocationProvider;
        }

        public override IJsonSerializer GetJsonSerializerInstance()
        {
            if (null == jsonSerializer)
            {
                jsonSerializer = new UnityJsonSerializer();
            }

            return jsonSerializer;
        }

        public override IMainMenuWindow GetMainMenuWindowInstance()
        {
            return GuiWindowsController.GetInstance().MainMenuWindow;
        }

        public override IApplicationQuitAction CreateApplicationQuitAction()
        {
            return new UnityWindowsApplicationQuitAction();
        }

        public override ITitleScreenMainMenu GetTitleScreenMainMenuInstance()
        {
            return TitleScreenController.GetInstance().TitleScreenMainMenu;
        }

        public override ISceneLoader CreateSceneLoader()
        {
            return new SceneLoader();
        }
    }
}