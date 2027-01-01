using Org.Ethasia.Fundetected.Core.Map;
using Org.Ethasia.Fundetected.Interactors;
using Org.Ethasia.Fundetected.Interactors.Combat;
using Org.Ethasia.Fundetected.Interactors.Initialization;
using Org.Ethasia.Fundetected.Interactors.Items;
using Org.Ethasia.Fundetected.Interactors.Map;
using Org.Ethasia.Fundetected.Interactors.Persistence;
using Org.Ethasia.Fundetected.Interactors.Presentation;
using Org.Ethasia.Fundetected.IoAdapters;

namespace Org.Ethasia.Fundetected.Ioadapters
{

    public class RealIoAdaptersFactoryForInteractors : IoAdaptersFactoryForInteractors
    {
        private CharacterClassMasterdataProvider characterClassMasterdataProvider;
        private MeleeHitArcMasterDataProvider meleeHitArcMasterDataProvider;
        private PlayerBoundingBoxMasterDataProvider playerBoundingBoxMasterDataProvider;
        private EnemyMasterDataProvider enemyMasterDataProvider;
        private BattleLogPrinter battleLogPrinter;
        private PlayerMovementControllerImpl playerMovementController;
        private IEnemyPresenter enemyPresenter;
        private IPlayerCharacterPresenter playerCharacterPresenter;
        private IResourceBarPresenter resourceBarPresenter;
        private IExperienceBarPresenter experienceBarPresenter;
        private IMapChunkGateway mapChunkGateway;
        private IMapDefinitionGateway mapDefinitionGateway;
        private ITileGroupGateway tileGroupGateway;
        private IMapPresenter mapPresenter;
        private IPlayerInputOnOffSwitch playerInputOnOffSwitch;
        private IGuiWindowsPresenter guiWindowsPresenter;
        private IDroppedItemPresenter droppedItemPresenter;
        private IInventoryPresenter inventoryPresenter;
        private IGamePersistenceService gamePersistenceService;
        private ICharacterCreationStatsPresenter characterCreationStatsPresenter;
        private ICharacterNameValidationPresenter characterNameValidationPresenter;
        private IItemMasterDataProvider itemMasterDataProvider;
        private ISceneSwitcher sceneSwitcher;

        public override ICharacterClassMasterDataProvider GetCharacterClassMasterDataProviderInstance()
        {
            if (null == characterClassMasterdataProvider)
            {
                characterClassMasterdataProvider = new CharacterClassMasterdataProvider();
            }

            return characterClassMasterdataProvider;
        }

        public override IMeleeHitArcMasterDataProvider GetMeleeHitArcMasterDataProviderInstance()
        {
            if (null == meleeHitArcMasterDataProvider)
            {
                meleeHitArcMasterDataProvider = new MeleeHitArcMasterDataProvider();
            }

            return meleeHitArcMasterDataProvider;
        }

        public override IPlayerBoundingBoxMasterDataProvider GetPlayerBoundingBoxMasterDataProviderInstance()
        {
            if (null == playerBoundingBoxMasterDataProvider)
            {
                playerBoundingBoxMasterDataProvider = new PlayerBoundingBoxMasterDataProvider();
            }

            return playerBoundingBoxMasterDataProvider;
        }

        public override IEnemyMasterDataProvider GetEnemyMasterDataProviderInstance()
        {
            if (null == enemyMasterDataProvider)
            {
                enemyMasterDataProvider = new EnemyMasterDataProvider();
            }

            return enemyMasterDataProvider;
        }

        public override IBattleLogPrinter GetBattleLogPrinterInstance()
        {
            if (null == battleLogPrinter)
            {
                battleLogPrinter = new BattleLogPrinter();
            }

            return battleLogPrinter;
        }

        public override ICharacterNameValidationPresenter GetCharacterNameValidationPresenterInstance()
        {
            if (null == characterNameValidationPresenter)
            {
                characterNameValidationPresenter = new CharacterNameValidationPresenter();
            }

            return characterNameValidationPresenter;
        }

        public override IPlayerMovementController GetPlayerMovementControllerInstance()
        {
            if (null == playerMovementController)
            {
                playerMovementController = PlayerMovementControllerImpl.GetInstance();
            }

            return playerMovementController;
        }

        public ICharacterTranslator GetCharacterTranslatorInstance()
        {
            if (null == playerMovementController)
            {
                playerMovementController = PlayerMovementControllerImpl.GetInstance();
            }

            return playerMovementController;
        }  

        public override IEnemyPresenter GetEnemyPresenterInstance()
        {
            if (null == enemyPresenter)
            {
                enemyPresenter = new RealEnemiesPresenter();
            }

            return enemyPresenter;
        }

        public override IPlayerCharacterPresenter GetPlayerCharacterPresenterInstance()
        {
            if (null == playerCharacterPresenter)
            {
                playerCharacterPresenter = new RealPlayerCharacterPresenter();
            }

            return playerCharacterPresenter;
        }

        public override IResourceBarPresenter GetResourceBarPresenterInstance()
        {
            if (null == resourceBarPresenter)
            {
                resourceBarPresenter = new ResourceBarPresenter();
            }

            return resourceBarPresenter;
        }

        public override IExperienceBarPresenter GetExperienceBarPresenterInstance()
        {
            if (null == experienceBarPresenter)
            {
                experienceBarPresenter = new ExperienceBarPresenter();
            }

            return experienceBarPresenter;
        }

        public override IMapChunkGateway GetMapChunkGatewayInstance()
        {
            if (null == mapChunkGateway)
            {
                mapChunkGateway = new XmlFilesBasedMapChunkGateway();
            }

            return mapChunkGateway;
        }

        public override IMapDefinitionGateway GetMapDefinitionGatewayInstance()
        {
            if (null == mapDefinitionGateway)
            {
                mapDefinitionGateway = new XmlFilesBasedMapDefinitionGateway();
            }

            return mapDefinitionGateway;
        }

        public override ITileGroupGateway GetTileGroupGatewayInstance()
        {
            if (null == tileGroupGateway)
            {
                tileGroupGateway = new XmlFilesBasedTileGroupGateway();
            }

            return tileGroupGateway;
        }

        public override IMapPresenter GetMapPresenterInstance()
        {
            if (null == mapPresenter)
            {
                mapPresenter = new MapPresenterImpl();
            }

            return mapPresenter;
        }

        public override IPlayerInputOnOffSwitch GetPlayerInputOnOffSwitchInstance()
        {
            if (null == playerInputOnOffSwitch)
            {
                playerInputOnOffSwitch = PlayerInputHandler.GetInstance();
            }

            return playerInputOnOffSwitch;
        }

        public override IGuiWindowsPresenter GetGuiWindowsPresenterInstance()
        {
            if (null == guiWindowsPresenter)
            {
                guiWindowsPresenter = new GuiWindowsPresenter();
            }

            return guiWindowsPresenter;
        }

        public override IDroppedItemPresenter GetDroppedItemPresenterInstance()
        {
            if (null == droppedItemPresenter)
            {
                droppedItemPresenter = new DroppedItemPresenter();
            }

            return droppedItemPresenter;
        }

        public override IInventoryPresenter GetInventoryPresenterInstance()
        {
            if (null == inventoryPresenter)
            {
                inventoryPresenter = new InventoryPresenter();
            }

            return inventoryPresenter;
        }

        public override IGamePersistenceService GetGamePersistenceServiceInstance()
        {
            if (null == gamePersistenceService)
            {
                gamePersistenceService = new JsonGamePersistenceService();
            }

            return gamePersistenceService;
        }

        public override ICharacterCreationStatsPresenter GetCharacterCreationStatsPresenterInstance()
        {
            if (null == characterCreationStatsPresenter)
            {
                characterCreationStatsPresenter = new CharacterCreationStatsPresenter();
            }

            return characterCreationStatsPresenter;
        }

        public override IItemMasterDataProvider GetItemMasterDataProviderInstance()
        {
            if (null == itemMasterDataProvider)
            {
                itemMasterDataProvider = new ItemMasterDataProvider();
            }

            return itemMasterDataProvider;
        }

        public override ISceneSwitcher GetSceneSwitcherInstance()
        {
            if (null == sceneSwitcher)
            {
                sceneSwitcher = new SceneSwitcher();
            }

            return sceneSwitcher;
        }
    }
}