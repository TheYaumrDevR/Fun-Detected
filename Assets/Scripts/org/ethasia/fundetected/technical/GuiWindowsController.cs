using System;
using System.Collections.Generic;
using System.Linq; 

using UnityEngine;
using UnityEngine.UIElements;

using Org.Ethasia.Fundetected.Interactors.Items;
using Org.Ethasia.Fundetected.Interactors.Map;
using Org.Ethasia.Fundetected.Interactors.Presentation;
using Org.Ethasia.Fundetected.Ioadapters;
using Org.Ethasia.Fundetected.Ioadapters.Controllers;
using Org.Ethasia.Fundetected.Ioadapters.Technical;
using Org.Ethasia.Fundetected.Technical.UIToolkit;

namespace Org.Ethasia.Fundetected.Technical
{
    public class GuiWindowsController : MonoBehaviour, IGuiWindowsController, IItemTooltipPresenter
    {
        private static GuiWindowsController instance;

        private VisualElement rootElement;
        private VisualElement mapSelectionWindow;     
        private InventoryWindow inventoryWindow;
        private MainMenuWindow mainMenuWindow;
        private ConfirmationDialog confirmationDialog;
        private MainMenuWindowController mainMenuWindowController;
        private DeathScreenOverlay deathScreenOverlay;
        private NormalItemTooltip itemTooltip;
        private Button mapSelectionWindowCloseButton;
        private Label mapSelectionUsageHint;
        private string mapSelectionUsageHintOriginalText;
        private MultiColumnListView mapSelectionList;
        private MapSelectionWindowContext model;

        private InventoryDisplayInteractor inventoryDisplayInteractor;
        private PlayerInventoryInteractor playerInventoryInteractor;

        public IMainMenuWindow MainMenuWindow
        {
            get
            {
                return mainMenuWindow;
            }
        }

        public static GuiWindowsController GetInstance()
        {
            return instance;
        }   

        void Awake()
        {
            instance = this;

            InitializeElementReferences();

            mapSelectionWindowCloseButton.RegisterCallback<ClickEvent>(OnCloseMapSelectionWindowClick);

            mapSelectionUsageHintOriginalText = mapSelectionUsageHint.text;

            CloseAllWindowsOnInit();

            confirmationDialog.Closed += EnablePlayerInputIfAllWindowsAreClosed;

            mainMenuWindowController = new MainMenuWindowController();
            SetupMapSelectionList();
            inventoryDisplayInteractor = new InventoryDisplayInteractor();
            playerInventoryInteractor = new PlayerInventoryInteractor();

            rootElement.RegisterCallback<PointerDownEvent>(OnPointerDownOutsideWindows);
        }

        public void OpenMapSelectionWindow(MapSelectionWindowContext windowContent)
        {
            model = windowContent;

            mapSelectionUsageHint.text = TechnicalUtils.ReplacePlaceHoldersInText(mapSelectionUsageHintOriginalText, windowContent.MapName);
            mapSelectionWindow.visible = true;

            SoundPlayer.GetInstance().PlayUiWindowOpenSound();

            PopulateMapSelectionList(windowContent);
        }

        public void OpenMainMenuWindow()
        {
            mainMenuWindow.IsOpen = true;
            PlayerInputHandler.GetInstance().DisableInput();
            SoundPlayer.GetInstance().PlayUiWindowOpenSound();
        }

        public void CloseCurrentlyOpenWindow()
        {
            CloseConfirmationDialogWindow();
            CloseMapSelectionWindow();
            CloseInventoryWindow();
            CloseMainMenuWindow();
        }

        public bool IsAnyWindowOpen()
        {
            return mapSelectionWindow.visible || inventoryWindow.IsOpen || mainMenuWindow.IsOpen || confirmationDialog.IsOpen;
        }

        public void ToggleInventoryWindow()
        {
            if (inventoryWindow.IsOpen)
            {
                CloseInventoryWindow();
            }
            else
            {
                inventoryDisplayInteractor.ExtractAndShowInventory();
            }
        }

        public void OpenInventoryWindow(InventoryRenderContext context)
        {
            inventoryWindow.Open(context);
            PlayerInputHandler.GetInstance().DisableInput();
            SoundPlayer.GetInstance().PlayUiWindowOpenSound();
        }

        public void OpenConfirmationDialog(string titleKey, string textKey, Action onConfirm)
        {
            if (confirmationDialog.IsOpen)
            {
                return;
            }

            confirmationDialog.Open(titleKey, textKey, onConfirm);
            PlayerInputHandler.GetInstance().DisableInput();
            SoundPlayer.GetInstance().PlayUiWindowOpenSound();
        }

        public void ShowDeathOverlay(int lostExperiencePoints)
        {
            if (deathScreenOverlay != null)
            {
                deathScreenOverlay.Show(lostExperiencePoints);
                PlayerInputHandler.GetInstance().MakePlayerNotControllable();
            }
        }

        public void HideDeathOverlay()
        {
            if (deathScreenOverlay != null)
            {
                deathScreenOverlay.Hide();
            }
        }

        public bool IsDeathOverlayVisible()
        {
            return deathScreenOverlay != null && deathScreenOverlay.IsShown;
        }

        public void ShowItemTooltip(NormalItemTooltip.TooltipDisplayInformation displayInformation)
        {
            if (itemTooltip != null)
            {
                itemTooltip.Show(displayInformation);
            }
        }

        public void RepositionItemTooltip(float posX, float posY)
        {
            if (itemTooltip != null)
            {
                itemTooltip.Reposition(posX, posY);
            }
        }

        public void HideItemTooltip()
        {
            if (itemTooltip != null)
            {
                itemTooltip.Hide();
            }
        }

        public void EnablePlayerInputIfAllWindowsAreClosed()
        {
            PlayerInputHandler playerInputHandler = PlayerInputHandler.GetInstance();

            if (!mapSelectionWindow.visible && !inventoryWindow.IsOpen && !mainMenuWindow.IsOpen && !confirmationDialog.IsOpen)
            {
                playerInputHandler.EnableInput();
            }
        }

        private void InitializeElementReferences()
        {
            rootElement = GetComponent<UIDocument>().rootVisualElement;

            mapSelectionWindow = rootElement.Q<VisualElement>("MapSelectionWindow");
            mapSelectionWindowCloseButton = rootElement.Q<Button>("MapSelectionWindowCloseButton");
            mapSelectionUsageHint = rootElement.Q<Label>("MapSelectionUsageHint");
            mapSelectionList = rootElement.Q<MultiColumnListView>("MapSelectionList");
            deathScreenOverlay = rootElement.Q<DeathScreenOverlay>();

            inventoryWindow = rootElement.Q<InventoryWindow>("InventoryWindow");
            itemTooltip = rootElement.Q<NormalItemTooltip>("item-tooltip");

            mainMenuWindow = rootElement.Q<MainMenuWindow>("MainMenuWindow");
            confirmationDialog = rootElement.Q<ConfirmationDialog>("ConfirmationDialog");
        }    

        private void CloseAllWindowsOnInit()
        {
            mapSelectionWindow.visible = false;
            inventoryWindow.IsOpen = false;
            mainMenuWindow.IsOpen = false;
            confirmationDialog.IsOpen = false;
        }

        private void SetupMapSelectionList()
        {
            mapSelectionList.AddToClassList("MultiColumnListViewIngameUi");
            mapSelectionList.reorderable = false;

            mapSelectionList.columns.Add(MakeColumn("Action", 127, BindButtonCell, MakeButtonCell));
            mapSelectionList.columns.Add(MakeColumn("ID", 993, BindMapIdToCell));
        }     

        private Column MakeColumn(string title, int width, Action<VisualElement, int> bindCellFunction = null, Func<VisualElement> makeCellFunction = null)
        {
            return new Column 
            {
                title = title,
                width = width,
                resizable = false,
                sortable = false,
                bindCell = bindCellFunction,
                makeCell = makeCellFunction
            };
        }   

        private void PopulateMapSelectionList(MapSelectionWindowContext windowContent)
        {
            mapSelectionList.Clear();
            mapSelectionList.itemsSource = GuiContentFactory.CreateMapSelectionRows(windowContent);
        }

        private VisualElement MakeButtonCell()
        {
            var result = new Button();

            result.AddToClassList("WindowsButton");
            result.RegisterCallback<ClickEvent>(OnButtonClick);

            return result;
        }

        private void BindButtonCell(VisualElement element, int index)
        {
            var button = (Button)element;
            var selectionListRow = (MapSelectionRow)mapSelectionList.viewController.GetItemForIndex(index);

            if (selectionListRow.Type == MapSelectionRowType.NEW_INSTANCE)
            {
                button.text = "New";
                button.userData = new EventCallback<ClickEvent>(OnNewMapButtonClick);
            }
            else
            {
                button.text = "Enter";
                button.userData = CreateOnMapButtonClickAction(index);
            }
        }

        private void BindMapIdToCell(VisualElement element, int index)
        {
			var cellLabel = (Label)element;
			var selectionListRow = (MapSelectionRow)mapSelectionList.viewController.GetItemForIndex(index);
			cellLabel.text = selectionListRow.Id;       
        }

        private void OnButtonClick(ClickEvent clickEvent)
        {
            var button = (Button)clickEvent.target;
            EventCallback<ClickEvent> callback = button.userData as EventCallback<ClickEvent>;

            if (callback != null)
            {
                callback(clickEvent);
            }
        }

        private void OnCloseMapSelectionWindowClick(ClickEvent clickEvent)
        {
            CloseMapSelectionWindow();
            EnablePlayerInputIfAllWindowsAreClosed();

            SoundPlayer.GetInstance().PlayMouseClickSound();
        }

        private void OnNewMapButtonClick(ClickEvent clickEvent)
        {
            PortalTransitionInteractor portalTransitionInteractor = new PortalTransitionInteractor();

            OnCloseMapSelectionWindowClick(null);

            portalTransitionInteractor.TransitionToNewlyCreatedMap(model.MapName, model.DestinationPortalId);
        }

        private EventCallback<ClickEvent> CreateOnMapButtonClickAction(int index)
        {
            return (clickEvent) =>
            {
                PortalTransitionInteractor portalTransitionInteractor = new PortalTransitionInteractor();

                OnCloseMapSelectionWindowClick(null);

                index = index > 0 ? index - 1 : index;
                index = model.MapIds.Count - index - 1;

                portalTransitionInteractor.TransitionToSpecificMap(model.MapName, model.DestinationPortalId, index);
            };
        }

        private void CloseMapSelectionWindow()
        {
            CloseWindow(mapSelectionWindow);
        }

        private void CloseInventoryWindow()
        {
            if (inventoryWindow.IsOpen)
            {
                inventoryWindow.IsOpen = false;
                EnablePlayerInputIfAllWindowsAreClosed();
                SoundPlayer.GetInstance().PlayUiWindowOpenSound();
            }
        }

        private void CloseMainMenuWindow()
        {
            if (mainMenuWindow.IsOpen)
            {
                mainMenuWindow.IsOpen = false;
                EnablePlayerInputIfAllWindowsAreClosed();
                SoundPlayer.GetInstance().PlayUiWindowOpenSound();
            }
        }

        private void CloseConfirmationDialogWindow()
        {
            if (confirmationDialog.IsOpen)
            {
                confirmationDialog.Close();
                SoundPlayer.GetInstance().PlayUiWindowOpenSound();
                return;
            }
        }

        private void CloseWindow(VisualElement window)
        {
            if (window.visible)
            {
                window.visible = false;
                SoundPlayer.GetInstance().PlayUiWindowOpenSound();
            }
        }

        private void OnPointerDownOutsideWindows(PointerDownEvent evt)
        {
            if (evt.button != (int)MouseButton.LeftMouse)
            {
                return;
            }

            VisualElement clickedOn = rootElement.panel.Pick(evt.position);

            if (clickedOn == null || !inventoryWindow.Contains(clickedOn) && !mapSelectionWindow.Contains(clickedOn))
            {
                OnLeftClickedOutsideWindows();
            }            
        }

        private void OnLeftClickedOutsideWindows()
        {
            if (inventoryWindow.IsOpen)
            {
                playerInventoryInteractor.DropCursorItem();
            }
        }

        public enum MapSelectionRowType
        {
            STANDARD,
            NEW_INSTANCE
        }

        public class MapSelectionRow
        {
            public MapSelectionRowType Type 
            { 
                get; 
                private set; 
            }

            public string Id 
            { 
                get; 
                private set; 
            }

            public MapSelectionRow(MapSelectionRowType type, string id)
            {
                Type = type;
                Id = id;
            }
        }
    }
}