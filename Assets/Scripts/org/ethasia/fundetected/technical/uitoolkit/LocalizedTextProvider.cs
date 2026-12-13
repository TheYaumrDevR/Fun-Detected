using Org.Ethasia.Fundetected.Ioadapters.Presentation;

namespace Org.Ethasia.Fundetected.Technical.UIToolkit
{
    public static class LocalizedTextProvider
    {
        private static readonly ILocalizationGateway localizationGateway = new DictionaryBasedLocalizationGateway();

        public static string GetText(string labelKey)
        {
            return localizationGateway.GetLocalizedString(labelKey);
        }
    }
}