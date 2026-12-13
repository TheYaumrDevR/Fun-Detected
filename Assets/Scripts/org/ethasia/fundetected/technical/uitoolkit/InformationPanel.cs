using UnityEngine;
using UnityEngine.UIElements;

namespace Org.Ethasia.Fundetected.Technical.UIToolkit
{
    [UxmlElement]
    public partial class InformationPanel : VisualElement
    {
        private FunDetectedLabel titleLabel;
        private Label textLabel;
        private string titleKey;

        [UxmlAttribute]
        public string TitleKey
        {
            get
            {
                return titleKey;
            }

            set
            {
                titleKey = value;
                titleLabel.LabelKey = value;
            }
        }

        public string Text
        {
            get
            {
                return textLabel.text;
            }

            set
            {
                textLabel.text = value;
            }
        }

        public InformationPanel()
        {
            var visualTree = Resources.Load<VisualTreeAsset>("UIElements/InformationPanel");
            visualTree.CloneTree(this);

            titleLabel = this.Q<FunDetectedLabel>("information-panel-title");
            textLabel = this.Q<Label>("information-panel-text");
        }
    }
}