using System;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UIElements;

using Org.Ethasia.Fundetected.Core.Map;

namespace Org.Ethasia.Fundetected.Technical.UIToolkit
{
    [UxmlElement]
    public partial class CharacterCreationWindow : FunDetectedWindowExtension
    {
        private static readonly Dictionary<CharacterClasses, string> DESCRIPTION_KEYS_BY_CLASS = new Dictionary<CharacterClasses, string>
        {
            { CharacterClasses.JOCK, "class-description-jock" },
            { CharacterClasses.DUELIST, "class-description-duelist" },
            { CharacterClasses.ZOOMER, "class-description-zoomer" },
            { CharacterClasses.CUCK, "class-description-cuck" },
            { CharacterClasses.MAGICIAN, "class-description-magician" },
            { CharacterClasses.BATTLE_MAGE, "class-description-battlemage" }
        };

        private ClassSelectionPanel classSelectionPanel;
        private InformationPanel classDescriptionPanel;
        private CharacterCreationCompletionPanel completionPanel;

        public event Action<CharacterClasses, string> ClassConfirmed;
        public event Action<CharacterClasses> ClassSelected;

        protected override string GetBaseWindowName()
        {
            return "base-window";
        }

        protected override void Initialize()
        {
            var visualTree = Resources.Load<VisualTreeAsset>("UIElements/CharacterCreationWindow");
            visualTree.CloneTree(this);

            classSelectionPanel = this.Q<ClassSelectionPanel>("ClassSelectionPanel");
            classDescriptionPanel = this.Q<InformationPanel>("class-description-panel");
            completionPanel = this.Q<CharacterCreationCompletionPanel>("character-creation-completion-panel");

            ApplyInitialState(classSelectionPanel, classDescriptionPanel, completionPanel);
            RegisterClassSelectionHandler();
            RegisterCharacterCreationConfirmationHandler();
        }

        protected override List<VisualElement> FindChildrenToMoveToContentArea()
        {
            var result = new List<VisualElement>();

            if (BaseWindow != null)
            {
                foreach (var child in BaseWindow.Children())
                {
                    if (child.name.StartsWith("character-creation"))
                    {
                        result.Add(child);
                    }
                }
            }

            return result;
        }

        private static void ApplyInitialState(ClassSelectionPanel classSelectionPanel, InformationPanel classDescriptionPanel, CharacterCreationCompletionPanel completionPanel)
        {
            completionPanel.SetOkButtonEnabled(classSelectionPanel.HasSelection);
            classDescriptionPanel.Text = GetClassDescription(classSelectionPanel.SelectedClass);
        }

        private static string GetClassDescription(CharacterClasses? characterClass)
        {
            if (!characterClass.HasValue
                || !DESCRIPTION_KEYS_BY_CLASS.TryGetValue(characterClass.Value, out string key))
            {
                return string.Empty;
            }

            return LocalizedTextProvider.GetText(key);
        }

        private void RegisterClassSelectionHandler()
        {
            classSelectionPanel.ClassSelected += characterClass =>
            {
                completionPanel.SetOkButtonEnabled(true);
                classDescriptionPanel.Text = GetClassDescription(characterClass);
                ClassSelected?.Invoke(characterClass);
            };
        }

        private void RegisterCharacterCreationConfirmationHandler()
        {
            completionPanel.Confirmed += characterName =>
            {
                CharacterClasses? selectedClass = classSelectionPanel.SelectedClass;

                if (selectedClass.HasValue)
                {
                    ClassConfirmed?.Invoke(selectedClass.Value, characterName);
                }
            };
        }
    }
}