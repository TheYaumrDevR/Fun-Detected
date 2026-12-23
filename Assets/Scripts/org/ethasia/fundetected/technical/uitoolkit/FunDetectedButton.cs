using UnityEngine.UIElements;

namespace Org.Ethasia.Fundetected.Technical.UIToolkit
{
    [UxmlElement]
    public partial class FunDetectedButton : Button
    {
        private string labelKey;
        private string labelEnumKey;

        [UxmlAttribute]
        public string LabelKey
        {
            get
            {
                return labelKey;
            }

            set
            {
                labelKey = value;

                if (!string.IsNullOrEmpty(value))
                {
                    text = LocalizedTextProvider.GetText(value);
                }
            }
        }

        [UxmlAttribute]
        public string LabelEnumKey
        {
            get
            {
                return labelEnumKey;
            }

            set
            {
                labelEnumKey = value;

                if (!string.IsNullOrEmpty(value))
                {
                    text = LocalizedTextProvider.GetEnumTextByName(value);
                }
            }
        }

        public FunDetectedButton()
        {
            RegisterCallback<ClickEvent>(OnClick);
        }

        private void OnClick(ClickEvent clickEvent)
        {
            SoundPlayer.GetInstance().PlayMouseClickSound();
        }
    }
}