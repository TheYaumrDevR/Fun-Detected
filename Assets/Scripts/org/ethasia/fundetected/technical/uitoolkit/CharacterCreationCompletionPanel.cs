using System;
using UnityEngine;
using UnityEngine.UIElements;

using Org.Ethasia.Fundetected.Interactors.Initialization;
using Org.Ethasia.Fundetected.Ioadapters;
using Org.Ethasia.Fundetected.Ioadapters.Technical;

namespace Org.Ethasia.Fundetected.Technical.UIToolkit
{
    [UxmlElement]
    public partial class CharacterCreationCompletionPanel : VisualElement, ICharacterNameInputView
    {
        private const string VALIDATION_LABEL_VISIBLE_CLASS = "character-name-validation-label--visible";

        private SceneSwitcher sceneSwitcher;

        private Label validationLabel;
        private TextField nameInput;
        private Button okButton;

        private bool isNameValid;
        private bool hasClassSelection;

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

        public bool HasClassSelection
        {
            get 
            { 
                return hasClassSelection; 
            }

            set
            {
                hasClassSelection = value;
                RefreshOkButton();
            }
        }        

        public CharacterCreationCompletionPanel()
        {
            var visualTree = Resources.Load<VisualTreeAsset>("UIElements/CharacterCreationCompletionPanel");
            visualTree.CloneTree(this);

            sceneSwitcher = new SceneSwitcher();

            nameInput = this.Q<TextField>("character-name-input");
            okButton = this.Q<Button>("character-creation-completion-ok-button");
            validationLabel = this.Q<Label>("character-name-validation-label");

            var nameValidationInteractor = new CharacterNameValidationInteractor();

            nameInput.RegisterValueChangedCallback(evt => nameValidationInteractor.ValidateCharacterName(evt.newValue));
            RefreshOkButton();

            okButton.clicked += () => Confirmed?.Invoke(nameInput.value);
            this.Q<Button>("character-creation-completion-cancel-button").clicked += () => OnCancelButtonClicked();
        }

        public void SetOkButtonEnabled(bool enabled)
        {
            okButton.SetEnabled(enabled);
        }

        public void OnCancelButtonClicked()
        {
            sceneSwitcher.SwitchToMainMenu();
        }

        public void ShowNameValidation(bool isValid, string messageKey)
        {
            isNameValid = isValid;
            validationLabel.text = isValid ? string.Empty : LocalizedTextProvider.GetText(messageKey);
            validationLabel.EnableInClassList(VALIDATION_LABEL_VISIBLE_CLASS, !isValid);
            RefreshOkButton();
        }

        private void RefreshOkButton()
        {
            okButton.SetEnabled(hasClassSelection && isNameValid);
        }
    }
}