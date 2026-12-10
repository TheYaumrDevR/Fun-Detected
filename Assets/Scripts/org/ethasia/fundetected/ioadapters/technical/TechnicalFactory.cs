using Org.Ethasia.Fundetected.Interactors;
using Org.Ethasia.Fundetected.Ioadapters.Presentation;

namespace Org.Ethasia.Fundetected.Ioadapters.Technical
{
    public abstract class TechnicalFactory
    {
        private static TechnicalFactory instance;

        public static void SetInstance(TechnicalFactory value)
        {
            instance = value;
        }

        public static TechnicalFactory GetInstance()
        {
            return instance;
        }

        public abstract XmlFiles CreateXmlFiles();
        public abstract IAnimatedCharactersInitializer GetEnemyInitializerInstance();
        public abstract IAnimatedCharactersInitializer GetPlayerCharacterInitializerInstance();
        public abstract IFloatingDamageTextRenderer GetFloatingDamageTextRendererInstance();
        public abstract IHitboxDebugShapeRenderer GetHitboxDebugShapeRendererInstance();
        public abstract ISoundPlayer GetSoundPlayerInstance();
        public abstract IResourceBarRenderer GetResourceBarRendererInstance();
        public abstract IExperienceBarRenderer GetExperienceBarRendererInstance();
        public abstract ITileMapRenderer GetTileMapRendererInstance();
        public abstract IPortalRenderer GetPortalRendererInstance();
        public abstract IInteractablesRenderer GetInteractablesRendererInstance();
        public abstract IGuiWindowsController GetGuiWindowsControllerInstance();
        public abstract IItemTooltipPresenter GetItemTooltipPresenterInstance();
        public abstract IDroppableItemRenderer GetDroppableItemRendererInstance();
        public abstract ILocalizationGateway CreateLocalizationGateway();
        public abstract IEnumLocalizationGateway CreateEnumLocalizationGateway();
        public abstract IIconOnCursorRenderer GetIconOnCursorRendererInstance();
        public abstract IUiRenderer GetUiRendererInstance();
        public abstract IStaticPlaceablesRenderer GetStaticPlaceablesRendererInstance();
        public abstract IFileStore GetFileStoreInstance();
        public abstract ISaveLocationProvider GetSaveLocationProviderInstance();
        public abstract IJsonSerializer GetJsonSerializerInstance();    
        public abstract IMainMenuWindow GetMainMenuWindowInstance();
        public abstract IApplicationQuitAction CreateApplicationQuitAction();
        public abstract ITitleScreenMainMenu GetTitleScreenMainMenuInstance();
        public abstract ISceneLoader CreateSceneLoader();
    }
}