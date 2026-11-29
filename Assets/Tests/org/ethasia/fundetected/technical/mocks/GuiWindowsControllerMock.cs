using System;

using Org.Ethasia.Fundetected.Ioadapters.Technical;
using Org.Ethasia.Fundetected.Technical.UIToolkit;

namespace Org.Ethasia.Fundetected.Technical.Mocks
{
    public class GuiWindowsControllerMock : IGuiWindowsController
    {
        public string LastTitleKey { get; private set; }
        public string LastTextKey { get; private set; }
        public Action LastConfirmCallback { get; private set; }

        public InventoryRenderContext LastOpenedInventoryContext
        {
            get; 
            private set;
        }

        public void OpenMapSelectionWindow(MapSelectionWindowContext windowContent)
        {
        }

        public void OpenInventoryWindow(InventoryRenderContext context)
        {
            LastOpenedInventoryContext = context;
        }

        public void OpenMainMenuWindow()
        {
        }

        public void OpenConfirmationDialog(string titleKey, string textKey, Action onConfirm)
        {
            LastTitleKey = titleKey;
            LastTextKey = textKey;
            LastConfirmCallback = onConfirm;
        }

        public void CloseCurrentlyOpenWindow()
        {
        }

        public void ToggleInventoryWindow()
        {
        }

        public void ShowDeathOverlay(int lostExperiencePoints)
        {
        }

        public void HideDeathOverlay()
        {
        }

        public bool IsDeathOverlayVisible()
        {
            return false;
        }

        public bool IsAnyWindowOpen()
        {
            return false;
        }

        public void ShowItemTooltip(NormalItemTooltip.TooltipDisplayInformation displayInformation)
        {
        }

        public void RepositionItemTooltip(float posX, float posY)
        {
        }

        public void HideItemTooltip()
        {
        }
    }
}