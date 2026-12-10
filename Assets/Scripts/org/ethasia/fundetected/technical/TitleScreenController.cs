using UnityEngine;
using UnityEngine.UIElements;

using Org.Ethasia.Fundetected.Ioadapters.Controllers;
using Org.Ethasia.Fundetected.Ioadapters.Technical;
using Org.Ethasia.Fundetected.Technical.UIToolkit;

namespace Org.Ethasia.Fundetected.Technical
{
    [RequireComponent(typeof(UIDocument))]
    public class TitleScreenController : MonoBehaviour
    {
        private static TitleScreenController instance;

        private TitleScreenMainMenu titleScreenMainMenu;
        private TitleScreenMainMenuController titleScreenMainMenuController;

        public ITitleScreenMainMenu TitleScreenMainMenu
        {
            get
            {
                return titleScreenMainMenu;
            }
        }

        public static TitleScreenController GetInstance()
        {
            return instance;
        }

        void Awake()
        {
            instance = this;

            VisualElement rootElement = GetComponent<UIDocument>().rootVisualElement;
            titleScreenMainMenu = rootElement.Q<TitleScreenMainMenu>("main-menu");

            titleScreenMainMenuController = new TitleScreenMainMenuController();
        }
    }
}