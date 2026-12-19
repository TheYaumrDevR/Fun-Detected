using System;

using UnityEngine;
using UnityEngine.UIElements;

namespace Org.Ethasia.Fundetected.Technical.UIToolkit
{
    [UxmlElement]
    public partial class CharacterCreationCompletionPanel : VisualElement
    {
        private TextField nameInput;

        public event Action<string> Confirmed;
        public event Action Cancelled;

        public string CharacterName
        {
            get
            {
                return nameInput.value;
            }

            set
            {
                nameInput.value = value;
            }
        }

        public CharacterCreationCompletionPanel()
        {
            var visualTree = Resources.Load<VisualTreeAsset>("UIElements/CharacterCreationCompletionPanel");
            visualTree.CloneTree(this);

            nameInput = this.Q<TextField>("character-name-input");

            this.Q<Button>("character-creation-completion-ok-button").clicked += () => Confirmed?.Invoke(nameInput.value);
            this.Q<Button>("character-creation-completion-cancel-button").clicked += () => Cancelled?.Invoke();
        }
    }
}