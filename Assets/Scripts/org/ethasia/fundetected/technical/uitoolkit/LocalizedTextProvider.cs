using System;

using Org.Ethasia.Fundetected.Interactors;
using Org.Ethasia.Fundetected.Ioadapters.Presentation;
using Org.Ethasia.Fundetected.Ioadapters.Technical;

namespace Org.Ethasia.Fundetected.Technical.UIToolkit
{
    public static class LocalizedTextProvider
    {
        private static ILocalizationGateway localizationGateway;
        private static IEnumLocalizationGateway enumLocalizationGateway;

        public static string GetText(string labelKey)
        {
            localizationGateway ??= TechnicalFactory.GetInstance().CreateLocalizationGateway();

            return localizationGateway.GetLocalizedString(labelKey);
        }

        public static string GetEnumText<T>(T enumValue) where T : Enum
        {
            enumLocalizationGateway ??= TechnicalFactory.GetInstance().CreateEnumLocalizationGateway();

            return enumLocalizationGateway.GetLocalizedEnumString(enumValue);
        }

        public static string GetEnumTextByName(string enumName)
        {
            enumLocalizationGateway ??= TechnicalFactory.GetInstance().CreateEnumLocalizationGateway();

            return enumLocalizationGateway.GetLocalizedEnumStringByName(enumName);
        }
    }
}