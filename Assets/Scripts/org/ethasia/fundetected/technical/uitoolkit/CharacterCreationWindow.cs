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

            ClassSelectionPanel classSelectionPanel = this.Q<ClassSelectionPanel>("ClassSelectionPanel");
            InformationPanel classDescriptionPanel = this.Q<InformationPanel>("class-description-panel");
            CharacterCreationCompletionPanel completionPanel = this.Q<CharacterCreationCompletionPanel>("character-creation-completion-panel");

            completionPanel.SetOkButtonEnabled(classSelectionPanel.HasSelection);
            classDescriptionPanel.Text = GetClassDescription(classSelectionPanel.SelectedClass);

            classSelectionPanel.ClassSelected += characterClass =>
            {
                completionPanel.SetOkButtonEnabled(true);
                classDescriptionPanel.Text = GetClassDescription(characterClass);
                ClassSelected?.Invoke(characterClass);
            };

            completionPanel.Confirmed += characterName =>
            {
                CharacterClasses? selectedClass = classSelectionPanel.SelectedClass;

                if (selectedClass.HasValue)
                {
                    ClassConfirmed?.Invoke(selectedClass.Value, characterName);
                }
            };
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

        private static string GetClassDescription(CharacterClasses? characterClass)
        {
            if (!characterClass.HasValue
                || !DESCRIPTION_KEYS_BY_CLASS.TryGetValue(characterClass.Value, out string key))
            {
                return string.Empty;
            }

            return LocalizedTextProvider.GetText(key);
        }
    }
}