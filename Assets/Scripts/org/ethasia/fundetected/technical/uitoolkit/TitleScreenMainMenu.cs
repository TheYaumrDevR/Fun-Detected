using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UIElements;

using Org.Ethasia.Fundetected.Ioadapters.Technical;

namespace Org.Ethasia.Fundetected.Technical.UIToolkit
{
    [UxmlElement]
    public partial class TitleScreenMainMenu : FunDetectedWindowExtension, ITitleScreenMainMenu
    {
        private const string NEW_CHARACTER_BUTTON_NAME = "new-character-button";
        private const string LOAD_CHARACTER_BUTTON_NAME = "load-character-button";
        private const string QUIT_BUTTON_NAME = "quit-button";

        private Button newCharacterButton;
        private Button loadCharacterButton;
        private Button quitButton;

        public event Action NewCharacterClicked;
        public event Action LoadCharacterClicked;
        public event Action QuitClicked;

        protected override string GetBaseWindowName()
        {
            return "base-window";
        }

        protected override void Initialize()
        {
            var visualTree = Resources.Load<VisualTreeAsset>("UIElements/TitleScreenMainMenu");
            visualTree.CloneTree(this);

            newCharacterButton = this.Q<Button>(NEW_CHARACTER_BUTTON_NAME);
            loadCharacterButton = this.Q<Button>(LOAD_CHARACTER_BUTTON_NAME);
            quitButton = this.Q<Button>(QUIT_BUTTON_NAME);

            newCharacterButton.RegisterCallback<ClickEvent>(evt => NewCharacterClicked?.Invoke());
            loadCharacterButton.RegisterCallback<ClickEvent>(evt => LoadCharacterClicked?.Invoke());
            quitButton.RegisterCallback<ClickEvent>(evt => QuitClicked?.Invoke());
        }

        protected override List<VisualElement> FindChildrenToMoveToContentArea()
        {
            var result = new List<VisualElement>();

            if (BaseWindow != null)
            {
                foreach (var child in BaseWindow.Children())
                {
                    if (child.name.StartsWith("main-menu"))
                    {
                        result.Add(child);
                    }
                }
            }

            return result;
        }
    }
}