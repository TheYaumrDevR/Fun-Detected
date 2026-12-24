using Org.Ethasia.Fundetected.Ioadapters.Technical;

namespace Org.Ethasia.Fundetected.Technical.Mocks
{
    public class SaveLocationProviderMock : ISaveLocationProvider
    {
        public const string BASE_SAVE_DIRECTORY = "BaseDirectory";

        public string GetBaseSaveDirectory()
        {
            return BASE_SAVE_DIRECTORY;
        }
    }
}