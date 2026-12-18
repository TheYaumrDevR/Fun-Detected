using NUnit.Framework;

using Org.Ethasia.Fundetected.Core.Map;
using Org.Ethasia.Fundetected.Interactors;
using Org.Ethasia.Fundetected.Interactors.Initialization;
using Org.Ethasia.Fundetected.Ioadapters.Mocks;

namespace Org.Ethasia.Fundetected.Interactors.Initialization.Tests
{
    public class PlayerStartingStatsFactoryTest
    {
        private PlayerStartingStatsFactory factory;

        [SetUp]
        public void SetUp()
        {
            IoAdaptersFactoryForInteractors.SetInstance(new MockedIoAdaptersFactoryForInteractors());

            factory = new PlayerStartingStatsFactory();
        }

        [Test]
        public void testCreateBaseStatsSetsLevelToOne()
        {
            PlayerCharacterBaseStats stats = factory.CreateBaseStats(CharacterClasses.JOCK);

            Assert.That(stats.LevelingSystem.Level, Is.EqualTo(1));
        }

        [TestCase(CharacterClasses.JOCK, 32, 14, 14)]
        [TestCase(CharacterClasses.DUELIST, 23, 23, 14)]
        [TestCase(CharacterClasses.BATTLE_MAGE, 23, 14, 23)]
        [TestCase(CharacterClasses.ZOOMER, 14, 32, 14)]
        [TestCase(CharacterClasses.MAGICIAN, 14, 14, 32)]
        [TestCase(CharacterClasses.CUCK, 14, 23, 23)]
        public void testCreateBaseStatsUsesAttributesOfClass(CharacterClasses characterClass, int strength, int agility, int intelligence)
        {
            PlayerCharacterBaseStats stats = factory.CreateBaseStats(characterClass);

            Assert.That(stats.Strength, Is.EqualTo(strength));
            Assert.That(stats.Agility, Is.EqualTo(agility));
            Assert.That(stats.Intelligence, Is.EqualTo(intelligence));
        }

        [TestCase(CharacterClasses.JOCK, 8)]
        [TestCase(CharacterClasses.DUELIST, 6)]
        [TestCase(CharacterClasses.BATTLE_MAGE, 6)]
        [TestCase(CharacterClasses.ZOOMER, 5)]
        [TestCase(CharacterClasses.MAGICIAN, 5)]
        [TestCase(CharacterClasses.CUCK, 5)]
        public void testCreateBaseStatsUsesRightHandMaxDamageOfClass(CharacterClasses characterClass, int expectedMaxDamage)
        {
            PlayerCharacterBaseStats stats = factory.CreateBaseStats(characterClass);

            Assert.That(stats.RightHandPhysicalDamageWithMeleeAttacks.MaxDamage, Is.EqualTo(expectedMaxDamage));
        }

        [Test]
        public void testCreateBaseStatsForDifferentClassesGivesDifferentStats()
        {
            PlayerCharacterBaseStats jock = factory.CreateBaseStats(CharacterClasses.JOCK);
            PlayerCharacterBaseStats magician = factory.CreateBaseStats(CharacterClasses.MAGICIAN);

            Assert.That(jock.Strength, Is.Not.EqualTo(magician.Strength));
            Assert.That(jock.Intelligence, Is.Not.EqualTo(magician.Intelligence));
        }
    }
}