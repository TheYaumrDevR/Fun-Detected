using UnityEngine.UIElements;

namespace Org.Ethasia.Fundetected.Technical.UIToolkit
{
    [UxmlElement]
    public partial class FunDetectedLabel : Label
    {
        private string labelKey;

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
    }
}