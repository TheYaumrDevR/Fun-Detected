using UnityEngine;
using UnityEngine.UIElements;

using Org.Ethasia.Fundetected.Ioadapters.Technical;

namespace Org.Ethasia.Fundetected.Technical.UIToolkit
{
    [UxmlElement]
    public partial class CharacterSelectionWindow : FunDetectedWindowExtension
    {
        private CharacterSelectionPanel characterSelectionPanel;

        public ICharacterSelectionPanel SelectionPanel
        {
            get
            {
                return characterSelectionPanel;
            }
        }

        protected override string GetBaseWindowName()
        {
            return "base-window";
        }

        protected override void Initialize()
        {
            var visualTree = Resources.Load<VisualTreeAsset>("UIElements/CharacterSelectionWindow");
            visualTree.CloneTree(this);

            characterSelectionPanel = this.Q<CharacterSelectionPanel>("character-selection-panel");
        }

        protected override string GetContentChildNamePrefix()
        {
            return "character-selection";
        }
    }
}