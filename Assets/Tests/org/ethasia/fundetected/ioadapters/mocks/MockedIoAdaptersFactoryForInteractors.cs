using Org.Ethasia.Fundetected.Core.Map;
using Org.Ethasia.Fundetected.Interactors;
using Org.Ethasia.Fundetected.Interactors.Combat;
using Org.Ethasia.Fundetected.Interactors.Initialization;
using Org.Ethasia.Fundetected.Interactors.Items;
using Org.Ethasia.Fundetected.Interactors.Map;
using Org.Ethasia.Fundetected.Interactors.Persistence;
using Org.Ethasia.Fundetected.Interactors.Presentation;

namespace Org.Ethasia.Fundetected.Ioadapters.Mocks
{
    public class MockedIoAdaptersFactoryForInteractors : IoAdaptersFactoryForInteractors
    {
        private CharacterCreationStatsPresenterMock characterCreationStatsPresenter = new CharacterCreationStatsPresenterMock();

        public override ICharacterClassMasterDataProvider GetCharacterClassMasterDataProviderInstance()
        {
            return new CharacterClassMasterDataProviderMock();       
        }

        public override IMeleeHitArcMasterDataProvider GetMeleeHitArcMasterDataProviderInstance()
        {
            return new MeleeHitArcMasterDataProviderMock();
        }

        public override IPlayerBoundingBoxMasterDataProvider GetPlayerBoundingBoxMasterDataProviderInstance()
        {
            return new PlayerBoundingBoxMasterDataProviderMock();
        }

        public override IEnemyMasterDataProvider GetEnemyMasterDataProviderInstance()
        {
            return new EnemyMasterDataProviderMock();
        }

        public override IBattleLogPrinter GetBattleLogPrinterInstance()
        {
            return new BattleLogPrinterMock();
        }

        public override IPlayerMovementController GetPlayerMovementControllerInstance()
        {
            return new PlayerMovementControllerMock();
        }                 

        public override IEnemyPresenter GetEnemyPresenterInstance()
        {
            return new EnemiesPresenterMock();
        }    

        public override IPlayerCharacterPresenter GetPlayerCharacterPresenterInstance()
        {
            return new PlayerCharacterPresenterMock();
        }

        public override IResourceBarPresenter GetResourceBarPresenterInstance()
        {
            return new ResourceBarPresenterMock();
        }

        public override IExperienceBarPresenter GetExperienceBarPresenterInstance()
        {
            return new ExperienceBarPresenterMock();
        }

        public override IMapChunkGateway GetMapChunkGatewayInstance()
        {
            return new MapChunkGatewayMock();
        }

        public override IMapDefinitionGateway GetMapDefinitionGatewayInstance()
        {
            return new MapDefinitionGatewayMock();
        }

        public override ITileGroupGateway GetTileGroupGatewayInstance()
        {
            return new TileGroupGatewayMock();
        }

        public override IMapPresenter GetMapPresenterInstance()
        {
            return new MapPresenterMock();
        }  

        public override IPlayerInputOnOffSwitch GetPlayerInputOnOffSwitchInstance()
        {
            return new PlayerInputOnOffSwitchMock();
        }

        public override IGuiWindowsPresenter GetGuiWindowsPresenterInstance()
        {
            return new GuiWindowsPresenterMock();
        }
        
        public override IDroppedItemPresenter GetDroppedItemPresenterInstance()
        {
            return new DroppedItemPresenterMock();
        }

        public override IInventoryPresenter GetInventoryPresenterInstance()
        {
            return new InventoryPresenterMock();
        }

        public override IGamePersistenceService GetGamePersistenceServiceInstance()
        {
            return null;
        }

        public override ICharacterCreationStatsPresenter GetCharacterCreationStatsPresenterInstance()
        {
            return characterCreationStatsPresenter;
        }

        public override ICharacterNameValidationPresenter GetCharacterNameValidationPresenterInstance()
        {
            return null;
        }

        public override IItemMasterDataProvider GetItemMasterDataProviderInstance()
        {
            return null;
        }

        public override ISceneSwitcher GetSceneSwitcherInstance()
        {
            return new SceneSwitcherMock();
        }
    }
}