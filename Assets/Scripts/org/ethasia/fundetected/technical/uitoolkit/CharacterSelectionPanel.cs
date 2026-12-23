using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UIElements;

using Org.Ethasia.Fundetected.Ioadapters.Technical;

namespace Org.Ethasia.Fundetected.Technical.UIToolkit
{
    [UxmlElement]
    public partial class CharacterSelectionPanel : VisualElement, ICharacterSelectionPanel
    {
        private const string SELECTED_CLASS = "character-selection-item-selected";

        private ScrollView characterList;
        private Button loadButton;
        private Button deleteButton;
        private Button selectedItem;
        private CharacterListEntry? selectedCharacter;

        public event Action<CharacterListEntry?> LoadClicked;
        public event Action<CharacterListEntry?> DeleteClicked;
        public event Action CancelClicked;

        public CharacterSelectionPanel()
        {
            var visualTree = Resources.Load<VisualTreeAsset>("UIElements/CharacterSelectionPanel");
            visualTree.CloneTree(this);

            characterList = this.Q<ScrollView>("character-list");
            loadButton = this.Q<Button>("load-button");
            deleteButton = this.Q<Button>("delete-button");

            loadButton.clicked += () => LoadClicked?.Invoke(selectedCharacter);
            deleteButton.clicked += () => DeleteClicked?.Invoke(selectedCharacter);
            this.Q<Button>("cancel-button").clicked += () => CancelClicked?.Invoke();

            SelectListItem(null, null);
        }

        public void ShowCharacters(IReadOnlyList<CharacterListEntry> characters)
        {
            SelectListItem(null, null);
            characterList.Clear();

            foreach (CharacterListEntry character in characters)
            {
                characterList.Add(CreateItem(character));
            }
        }

        private Button CreateItem(CharacterListEntry character)
        {
            var result = new FunDetectedButton();
            result.AddToClassList("fundetected-button");
            result.AddToClassList("character-selection-item");

            string className = LocalizedTextProvider.GetEnumText(character.CharacterClass);
            string levelAndClass = string.Format(LocalizedTextProvider.GetText("load-character-level-label"), character.Level, className);

            result.Add(CreateListItemText(character.CharacterName, "character-selection-item-name"));
            result.Add(CreateListItemText(levelAndClass, "character-selection-item-level"));
            result.Add(CreateListItemText(character.MapName, "character-selection-item-map"));

            result.clicked += () => SelectListItem(result, character);

            return result;
        }

        private static Label CreateListItemText(string text, string className)
        {
            var result = new Label(text);
            result.AddToClassList("character-selection-item-text");
            result.AddToClassList(className);

            return result;
        }

        private void SelectListItem(Button item, CharacterListEntry? character)
        {
            selectedItem?.RemoveFromClassList(SELECTED_CLASS);
            selectedItem = item;
            selectedItem?.AddToClassList(SELECTED_CLASS);

            selectedCharacter = character;

            loadButton.SetEnabled(character != null);
            deleteButton.SetEnabled(character != null);
        }
    }
}