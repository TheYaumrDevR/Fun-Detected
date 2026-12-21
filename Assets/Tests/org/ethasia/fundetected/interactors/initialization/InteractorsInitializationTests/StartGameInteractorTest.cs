using NUnit.Framework;

using Org.Ethasia.Fundetected.Core;
using Org.Ethasia.Fundetected.Core.Map;
using Org.Ethasia.Fundetected.Interactors.Initialization;
using Org.Ethasia.Fundetected.Interactors.Mocks;
using Org.Ethasia.Fundetected.Interactors.Map;
using Org.Ethasia.Fundetected.Ioadapters;
using Org.Ethasia.Fundetected.Ioadapters.Mocks;
using Org.Ethasia.Fundetected.Ioadapters.Technical;
using Org.Ethasia.Fundetected.Technical.Mocks;

namespace Org.Ethasia.Fundetected.Interactors.Initialization.Tests
{
    public class StartGameInteractorTest
    {
        [OneTimeSetUp]
        public void Init()
        {
            IoAdaptersFactoryForInteractors.SetInstance(new MockedIoAdaptersFactoryForInteractors());
            TechnicalFactory.SetInstance(new TechnicalMockFactory());
        }

        [SetUp]
        public void ResetStates()
        {
            InternalInteractorsFactory.SetInstance(new InternalInteractorsFactoryMock());
            IoAdaptersFactoryForCore.SetInstance(new MockedIoAdaptersFactoryForCore());
        }

        [TestCase("Brunhilde")]
        [TestCase("Sir Fun Enjoyer")]
        public void TestCreateCharacterAndStartGameSetsPlayerNameFromParameter(string playerName)
        {
            StartGameInteractor testCandidate = new StartGameInteractor();

            testCandidate.CreateCharacterAndStartGame(CharacterClasses.JOCK, playerName);

            Assert.That(Area.ActiveArea.Player.Name, Is.EqualTo(playerName));
        }
    }
}