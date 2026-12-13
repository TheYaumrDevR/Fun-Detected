using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UIElements;

using Org.Ethasia.Fundetected.Core.Map;

namespace Org.Ethasia.Fundetected.Technical.UIToolkit
{
    [UxmlElement]
    public partial class ClassSelectionPanel : VisualElement
    {
        private const string SELECTED_CLASS = "class-selection-button-selected";

        private Dictionary<Button, CharacterClasses> classesByButton = new Dictionary<Button, CharacterClasses>();
        private Button selectedButton;

        public event Action<CharacterClasses> ClassSelected;

        public CharacterClasses? SelectedClass
        {
            get
            {
                if (selectedButton == null)
                {
                    return null;
                }

                return classesByButton[selectedButton];
            }
        }

        public bool HasSelection
        {
            get
            {
                return selectedButton != null;
            }
        }

        public ClassSelectionPanel()
        {
            var visualTree = Resources.Load<VisualTreeAsset>("UIElements/ClassSelectionPanel");
            visualTree.CloneTree(this);

            RegisterButton("jock-button", CharacterClasses.JOCK);
            RegisterButton("duelist-button", CharacterClasses.DUELIST);
            RegisterButton("zoomer-button", CharacterClasses.ZOOMER);
            RegisterButton("cuck-button", CharacterClasses.CUCK);
            RegisterButton("magician-button", CharacterClasses.MAGICIAN);
            RegisterButton("battlemage-button", CharacterClasses.BATTLE_MAGE);
        }

        private void RegisterButton(string name, CharacterClasses characterClass)
        {
            Button button = this.Q<Button>(name);

            if (button == null)
            {
                return;
            }

            classesByButton[button] = characterClass;
            button.clicked += () => OnButtonClicked(button);
        }

        private void OnButtonClicked(Button button)
        {
            if (button == selectedButton)
            {
                return;
            }

            selectedButton?.RemoveFromClassList(SELECTED_CLASS);
            selectedButton = button;
            selectedButton.AddToClassList(SELECTED_CLASS);

            ClassSelected?.Invoke(classesByButton[button]);
        }
    }
}