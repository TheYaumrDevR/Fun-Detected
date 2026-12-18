using NUnit.Framework;

using Org.Ethasia.Fundetected.Core.Map;
using Org.Ethasia.Fundetected.Interactors;
using Org.Ethasia.Fundetected.Interactors.Initialization;
using Org.Ethasia.Fundetected.Ioadapters.Mocks;

namespace Org.Ethasia.Fundetected.Interactors.Initialization
{
    public class CharacterCreationStatsInformationInteractorTest
    {
        private CharacterCreationStatsPresenterMock presenter;
        private CharacterCreationStatsInformationInteractor testCandidate;

        [SetUp]
        public void SetUp()
        {
            MockedIoAdaptersFactoryForInteractors factory = new MockedIoAdaptersFactoryForInteractors();
            IoAdaptersFactoryForInteractors.SetInstance(factory);

            presenter = (CharacterCreationStatsPresenterMock) factory.GetCharacterCreationStatsPresenterInstance();
            testCandidate = new CharacterCreationStatsInformationInteractor();
        }

        [Test]
        public void testUpdateStartingStatsPresentsExactlyOnce()
        {
            testCandidate.UpdateStartingStatsInformationForCharacterClass(CharacterClasses.JOCK);

            Assert.That(presenter.PresentCount, Is.EqualTo(1));
        }

        [TestCase(CharacterClasses.JOCK, 32, 14, 14)]
        [TestCase(CharacterClasses.DUELIST, 23, 23, 14)]
        [TestCase(CharacterClasses.BATTLE_MAGE, 23, 14, 23)]
        [TestCase(CharacterClasses.ZOOMER, 14, 32, 14)]
        [TestCase(CharacterClasses.MAGICIAN, 14, 14, 32)]
        [TestCase(CharacterClasses.CUCK, 14, 23, 23)]
        public void testTotalAttributesEqualBaseAttributesWithoutModifiers(CharacterClasses characterClass, int strength, int agility, int intelligence)
        {
            testCandidate.UpdateStartingStatsInformationForCharacterClass(characterClass);

            Assert.That(presenter.LastResult.Strength, Is.EqualTo(strength));
            Assert.That(presenter.LastResult.Agility, Is.EqualTo(agility));
            Assert.That(presenter.LastResult.Intelligence, Is.EqualTo(intelligence));
        }

        [TestCase(CharacterClasses.JOCK, 66, 47, 28)]
        [TestCase(CharacterClasses.DUELIST, 61, 47, 46)]
        [TestCase(CharacterClasses.BATTLE_MAGE, 61, 51, 28)]
        [TestCase(CharacterClasses.ZOOMER, 57, 47, 64)]
        [TestCase(CharacterClasses.MAGICIAN, 57, 56, 28)]
        [TestCase(CharacterClasses.CUCK, 57, 51, 46)]
        public void testDerivedStatsAreCalculatedFromAttributes(CharacterClasses characterClass, int maxLife, int maxMana, int accuracy)
        {
            testCandidate.UpdateStartingStatsInformationForCharacterClass(characterClass);

            Assert.That(presenter.LastResult.MaxLife, Is.EqualTo(maxLife));
            Assert.That(presenter.LastResult.MaxMana, Is.EqualTo(maxMana));
            Assert.That(presenter.LastResult.Accuracy, Is.EqualTo(accuracy));
        }

        [Test]
        public void testEvasionIsBaseEvasion()
        {
            testCandidate.UpdateStartingStatsInformationForCharacterClass(CharacterClasses.ZOOMER);

            Assert.That(presenter.LastResult.Evasion, Is.EqualTo(15));
        }

        [Test]
        public void testPresentedStatsChangeWhenClassChanges()
        {
            testCandidate.UpdateStartingStatsInformationForCharacterClass(CharacterClasses.JOCK);
            testCandidate.UpdateStartingStatsInformationForCharacterClass(CharacterClasses.MAGICIAN);

            Assert.That(presenter.PresentCount, Is.EqualTo(2));
            Assert.That(presenter.LastResult.Intelligence, Is.EqualTo(32));
            Assert.That(presenter.LastResult.Strength, Is.EqualTo(14));
        }
    }
}