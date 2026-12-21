using System;

using UnityEngine;
using UnityEngine.UIElements;

using Org.Ethasia.Fundetected.Ioadapters.Technical;

namespace Org.Ethasia.Fundetected.Technical.UIToolkit
{
    [UxmlElement]
    public partial class CharacterCreationCompletionPanel : VisualElement
    {
        private ISceneLoader sceneLoader;

        private TextField nameInput;
        private Button okButton;

        public event Action<string> Confirmed;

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

            sceneLoader = TechnicalFactory.GetInstance().CreateSceneLoader();

            nameInput = this.Q<TextField>("character-name-input");
            okButton = this.Q<Button>("character-creation-completion-ok-button");

            okButton.clicked += () => Confirmed?.Invoke(nameInput.value);
            this.Q<Button>("character-creation-completion-cancel-button").clicked += () => OnCancelButtonClicked();
        }

        public void SetOkButtonEnabled(bool enabled)
        {
            okButton.SetEnabled(enabled);
        }

        public void OnCancelButtonClicked()
        {
            sceneLoader.LoadScene("MainMenu");
        }
    }
}