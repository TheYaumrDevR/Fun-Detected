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
        public event Action<CharacterClasses> ClassConfirmed;

        protected override string GetBaseWindowName()
        {
            return "base-window";
        }

        protected override void Initialize()
        {
            var visualTree = Resources.Load<VisualTreeAsset>("UIElements/CharacterCreationWindow");
            visualTree.CloneTree(this);

            ClassSelectionPanel classSelectionPanel = this.Q<ClassSelectionPanel>("ClassSelectionPanel");
            Button okButton = this.Q<Button>("ok-button");

            okButton.SetEnabled(classSelectionPanel.HasSelection);

            classSelectionPanel.ClassSelected += characterClass => okButton.SetEnabled(true);

            okButton.clicked += () =>
            {
                CharacterClasses? selectedClass = classSelectionPanel.SelectedClass;

                if (selectedClass.HasValue)
                {
                    ClassConfirmed?.Invoke(selectedClass.Value);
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
    }
}