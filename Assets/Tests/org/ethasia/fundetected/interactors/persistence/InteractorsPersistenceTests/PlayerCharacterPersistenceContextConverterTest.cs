using NUnit.Framework;

using Org.Ethasia.Fundetected.Core.Combat;
using Org.Ethasia.Fundetected.Core.Equipment;
using Org.Ethasia.Fundetected.Core.Equipment.Affixes;
using Org.Ethasia.Fundetected.Core.Items;
using Org.Ethasia.Fundetected.Core.Map;

namespace Org.Ethasia.Fundetected.Interactors.Persistence.Tests
{
    public class PlayerCharacterPersistenceContextConverterTest
    {
        private PlayerCharacterPersistenceContextConverter testCandidate;
        private PlayerCharacter player;
        private Area area;

        [SetUp]
        public void SetUp()
        {
            testCandidate = new PlayerCharacterPersistenceContextConverter();

            PlayerCharacterBaseStats baseStats = new PlayerCharacterBaseStats.PlayerCharacterBaseStatsBuilder()
                .SetLevelAndExpPoints(2, 802)
                .SetIntelligence(14)
                .SetAgility(15)
                .SetStrength(32)
                .SetMaxLife(62)
                .SetMaxMana(46)
                .SetAccuracyRating(2)
                .SetEvasionRating(15)
                .SetAttacksPerSecond(1.2)
                .SetMovementSpeed(200)
                .SetRightHandPhysicalDamageWithMeleeAttacks(new DamageRange(2, 8))
                .SetLeftHandPhysicalDamageWithMeleeAttacks(new DamageRange(3, 9))
                .Build();

            player = new PlayerCharacter.PlayerCharacterBuilder()
                .SetId("player-id")
                .SetName("FunEnjoyer")
                .SetCharacterClass(CharacterClasses.JOCK)
                .SetFacingDirection(FacingDirection.RIGHT)
                .SetPlayerCharacterBaseStats(baseStats)
                .SetMeleeHitArcProperties(new MeleeHitArcProperties())
                .Build();

            area = new Area.Builder()
                .SetName("Maggot Plain")
                .SetWidthAndHeight(100, 100)
                .SetPlayerSpawnPosition(new Position(55, 22))
                .Build();
            area.SpawnPlayer(player);
        }

        [Test]
        public void TestConvertCopiesBasicPlayerFields()
        {
            PlayerCharacterPersistenceContext result = testCandidate.Convert(player, area);

            Assert.That(result.Id, Is.EqualTo("player-id"));
            Assert.That(result.Name, Is.EqualTo("FunEnjoyer"));
            Assert.That(result.CharacterClass, Is.EqualTo("JOCK"));
            Assert.That(result.FacingDirection, Is.EqualTo("RIGHT"));
            Assert.That(result.Level, Is.EqualTo(2));
            Assert.That(result.ExperiencePoints, Is.EqualTo(802));
            Assert.That(result.CurrentLife, Is.EqualTo(player.TotalStats.CurrentLife));
            Assert.That(result.CurrentMana, Is.EqualTo(player.TotalStats.CurrentMana));
        }

        [Test]
        public void TestConvertCopiesBaseStats()
        {
            PlayerBaseStatsPersistenceContext result = testCandidate.Convert(player, area).BaseStats;

            Assert.That(result.Intelligence, Is.EqualTo(14));
            Assert.That(result.Agility, Is.EqualTo(15));
            Assert.That(result.Strength, Is.EqualTo(32));
            Assert.That(result.MaximumLife, Is.EqualTo(62));
            Assert.That(result.MaximumMana, Is.EqualTo(46));
            Assert.That(result.AccuracyRating, Is.EqualTo(2));
            Assert.That(result.EvasionRating, Is.EqualTo(15));
            Assert.That(result.AttacksPerSecond, Is.EqualTo(1.2).Within(0.0001));
            Assert.That(result.MovementSpeed, Is.EqualTo(200));
            Assert.That(result.RightHandMinDamage, Is.EqualTo(2));
            Assert.That(result.RightHandMaxDamage, Is.EqualTo(8));
            Assert.That(result.LeftHandMinDamage, Is.EqualTo(3));
            Assert.That(result.LeftHandMaxDamage, Is.EqualTo(9));
        }

        [Test]
        public void TestConvertCopiesAreaPosition()
        {
            AreaPositionPersistenceContext result = testCandidate.Convert(player, area).AreaPosition;

            Assert.That(result.AreaId, Is.EqualTo("Maggot Plain"));
            Assert.That(result.PosX, Is.EqualTo(55));
            Assert.That(result.PosY, Is.EqualTo(22));
        }

        [Test]
        public void TestConvertWithoutItemsReturnsEmptyLists()
        {
            PlayerCharacterPersistenceContext result = testCandidate.Convert(player, area);

            Assert.That(result.EquippedItems, Is.Empty);
            Assert.That(result.InventoryItems, Is.Empty);
        }

        [Test]
        public void TestConvertEquippedItemContainsSlotAndItemFields()
        {
            Jewelry belt = CreateBelt("War Belt", "Masterdata/Item/Equipment/Jewelry/Belt/WarBelt", null);
            player.ItemInventory.EquippedItems.EquipInBelt(belt);

            PlayerCharacterPersistenceContext result = testCandidate.Convert(player, area);

            Assert.That(result.EquippedItems.Count, Is.EqualTo(1));
            EquippedItemPersistenceContext equipped = result.EquippedItems[0];
            Assert.That(equipped.SlotPosition, Is.EqualTo("BELT"));
            Assert.That(equipped.Item.UniqueId, Is.EqualTo(belt.UniqueId));
            Assert.That(equipped.Item.MasterDataId, Is.EqualTo("Masterdata/Item/Equipment/Jewelry/Belt/WarBelt"));
            Assert.That(equipped.Item.Name, Is.EqualTo("War Belt"));
            Assert.That(equipped.Item.ItemPotential, Is.EqualTo("NORMAL"));
            Assert.That(equipped.Item.ItemLevel, Is.EqualTo(2));
            Assert.That(equipped.Item.Affixes, Is.Empty);
        }

        [Test]
        public void TestConvertEmptySlotsAreSkipped()
        {
            player.ItemInventory.EquippedItems.EquipInBelt(CreateBelt("War Belt", "belt", null));

            PlayerCharacterPersistenceContext result = testCandidate.Convert(player, area);

            Assert.That(result.EquippedItems.Count, Is.EqualTo(1));
        }

        [Test]
        public void TestConvertImplicitAffixIsMarkedAsImplicit()
        {
            RollableEquipmentAffix implicitAffix = CreateRollableAffix("TestImplicit", new PlusStrengthAffix(7));
            player.ItemInventory.EquippedItems.EquipInBelt(CreateBelt("War Belt", "belt", implicitAffix));

            AffixPersistenceContext result = ConvertFirstEquippedAffix();

            Assert.That(result.UniqueId, Is.EqualTo("TestImplicit"));
            Assert.That(result.AffixType, Is.EqualTo("IMPLICIT"));
            Assert.That(result.Values, Is.EqualTo(new[] { 7 }));
        }

        [Test]
        public void TestConvertPrefixOrSuffixAffixIsStoredWithTypeAndValue()
        {
            PlusStrengthAffix rolled = new PlusStrengthAffix(5);
            string expectedType = rolled.AffixType == AffixTypes.PREFIX ? "PREFIX" : "SUFFIX";
            EquipBeltWithAffix(CreateRollableAffix("TestAffix", rolled));

            AffixPersistenceContext result = ConvertFirstEquippedAffix();

            Assert.That(result.UniqueId, Is.EqualTo("TestAffix"));
            Assert.That(result.AffixType, Is.EqualTo(expectedType));
            Assert.That(result.Values, Is.EqualTo(new[] { 5 }));
        }

        [Test]
        public void TestConvertAffixWithTwoIntegersStoresBothValuesInOrder()
        {
            EquipBeltWithAffix(CreateRollableAffix("TestTwoIntegers", new PlusMinMaxPhysicalDamageAffix(7, 13)));

            AffixPersistenceContext result = ConvertFirstEquippedAffix();

            Assert.That(result.UniqueId, Is.EqualTo("TestTwoIntegers"));
            Assert.That(result.Values, Is.EqualTo(new[] { 7, 13 }));
        }

        [Test]
        public void TestConvertAffixWithFloatStoresFloatValue()
        {
            EquipBeltWithAffix(CreateRollableAffix("TestFloat", new PhysicalDamagePercentStolenAsLifeAffix(2.5f)));

            AffixPersistenceContext result = ConvertFirstEquippedAffix();

            Assert.That(result.UniqueId, Is.EqualTo("TestFloat"));
            Assert.That(result.AffixType, Is.EqualTo("PREFIX"));
            Assert.That(result.FloatValues, Is.EqualTo(new[] { 2.5f }));
            Assert.That(result.Values, Is.Empty);
        }

        [Test]
        public void TestConvertInventoryItemContainsGridPosition()
        {
            Jewelry belt = CreateBelt("War Belt", "belt", null);
            player.ItemInventory.InventoryGrid.AddItemAtNextFreePosition(belt.CreateInventoryShape());

            PlayerCharacterPersistenceContext result = testCandidate.Convert(player, area);

            Assert.That(result.InventoryItems.Count, Is.EqualTo(1));
            Assert.That(result.InventoryItems[0].GridX, Is.EqualTo(0));
            Assert.That(result.InventoryItems[0].GridY, Is.EqualTo(0));
            Assert.That(result.InventoryItems[0].Item.Name, Is.EqualTo("War Belt"));
        }

        private AffixPersistenceContext ConvertFirstEquippedAffix()
        {
            return testCandidate.Convert(player, area).EquippedItems[0].Item.Affixes[0];
        }

        private void EquipBeltWithAffix(RollableEquipmentAffix affix)
        {
            Jewelry.Builder builder = new Jewelry.Builder();
            builder.AddAffix(affix);
            builder.SetName("Belt");
            builder.SetMasterDataId("belt");
            builder.SetItemClass(ItemClass.BELT);
            builder.SetItemLevel(2);

            player.ItemInventory.EquippedItems.EquipInBelt(builder.Build());
        }

        private Jewelry CreateBelt(string name, string masterDataId, RollableEquipmentAffix implicitAffix)
        {
            Jewelry.Builder builder = new Jewelry.Builder();
            builder.SetFirstImplicit(implicitAffix);
            builder.SetName(name);
            builder.SetMasterDataId(masterDataId);
            builder.SetItemClass(ItemClass.BELT);
            builder.SetItemLevel(2);

            return builder.Build();
        }

        private RollableEquipmentAffix CreateRollableAffix(string uniqueId, EquipmentAffix affix)
        {
            return new IntegerMinMaxIncrementRollableEquipmentAffix.Builder()
                .SetUniqueId(uniqueId)
                .SetRerolledAffix(affix)
                .Build();
        }
    }
}