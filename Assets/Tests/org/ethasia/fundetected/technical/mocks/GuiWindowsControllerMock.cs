using System;

using Org.Ethasia.Fundetected.Ioadapters.Technical;
using Org.Ethasia.Fundetected.Technical.UIToolkit;

namespace Org.Ethasia.Fundetected.Technical.Mocks
{
    public class GuiWindowsControllerMock : IGuiWindowsController
    {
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