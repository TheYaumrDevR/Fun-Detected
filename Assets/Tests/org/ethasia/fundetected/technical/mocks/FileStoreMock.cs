using System.Collections.Generic;

using Org.Ethasia.Fundetected.Ioadapters.Technical;

namespace Org.Ethasia.Fundetected.Technical.Mocks
{
    public class FileStoreMock : IFileStore
    {
        public List<string> FileContents { get; } = new List<string>();
        public string LastLoadDirectory { get; private set; }
        public string LastLoadFileExtension { get; private set; }

        public void Save(string directory, string fileName, string content)
        {
        }

        public List<string> LoadAll(string directory, string fileExtension)
        {
            LastLoadDirectory = directory;
            LastLoadFileExtension = fileExtension;

            return FileContents;
        }
    }
}