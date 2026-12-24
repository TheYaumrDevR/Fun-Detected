using System.Collections.Generic;
using System.IO;
using System.Linq;

using NUnit.Framework;

using Org.Ethasia.Fundetected.Interactors.Persistence;
using Org.Ethasia.Fundetected.Ioadapters.Technical;
using Org.Ethasia.Fundetected.Technical.Mocks;

namespace Org.Ethasia.Fundetected.Ioadapters
{
    public class JsonGamePersistenceServiceTest
    {
        private FileStoreMock fileStore;
        private JsonSerializerMock jsonSerializer;
        private JsonGamePersistenceService testCandidate;

        [SetUp]
        public void SetUp()
        {
            TechnicalMockFactory factory = new TechnicalMockFactory();
            TechnicalFactory.SetInstance(factory);

            fileStore = (FileStoreMock) factory.GetFileStoreInstance();
            jsonSerializer = (JsonSerializerMock) factory.GetJsonSerializerInstance();

            testCandidate = new JsonGamePersistenceService();
        }

        [Test]
        public void TestLoadAllReadsJsonFilesFromSaveGamesDirectory()
        {
            testCandidate.LoadAll();

            string expectedDirectory = Path.Combine(SaveLocationProviderMock.BASE_SAVE_DIRECTORY, "SaveGames");
            Assert.That(fileStore.LastLoadDirectory, Is.EqualTo(expectedDirectory));
            Assert.That(fileStore.LastLoadFileExtension, Is.EqualTo(".json"));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        public void TestLoadAllSkipsNullOrEmptyJson(string json)
        {
            fileStore.FileContents.Add(json);

            List<GamePersistenceContext> result = testCandidate.LoadAll();

            Assert.That(result, Is.Empty);
            Assert.That(jsonSerializer.DeserializedJsons, Is.Empty);
        }

        [Test]
        public void TestLoadAllSkipsInvalidJson()
        {
            fileStore.FileContents.Add("invalid");
            AddSaveFile("valid", "id-1");

            List<GamePersistenceContext> result = testCandidate.LoadAll();

            Assert.That(result.Select(context => context.Player.Id), Is.EqualTo(new[] { "id-1" }));
        }

        [TestCase(null)]
        [TestCase("")]
        public void TestLoadAllSkipsPlayerWithoutId(string playerId)
        {
            AddSaveFile("player without id", playerId);

            List<GamePersistenceContext> result = testCandidate.LoadAll();

            Assert.That(result, Is.Empty);
        }

        [Test]
        public void TestLoadAllAddsValidJsons()
        {
            AddSaveFile("first", "id-1");
            AddSaveFile("second", "id-2");

            List<GamePersistenceContext> result = testCandidate.LoadAll();

            Assert.That(result.Select(context => context.Player.Id), Is.EqualTo(new[] { "id-1", "id-2" }));
        }

        private void AddSaveFile(string json, string playerId)
        {
            fileStore.FileContents.Add(json);
            jsonSerializer.ValuesByJson[json] = new PlayerCharacterPersistenceContext { Id = playerId };
        }
    }
}