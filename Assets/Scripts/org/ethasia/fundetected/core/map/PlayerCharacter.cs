using System;
using System.Collections.Generic;

using Org.Ethasia.Fundetected.Core.Combat;
using Org.Ethasia.Fundetected.Core.Equipment;
using Org.Ethasia.Fundetected.Core.Items;
using Org.Ethasia.Fundetected.Core.Items.Potions;
using Org.Ethasia.Fundetected.Core.Maths;

namespace Org.Ethasia.Fundetected.Core.Map
{
    public class PlayerCharacter
    {
        private IRandomNumberGenerator randomNumberGenerator;
        private double timeSinceLastMovement;  
        private MeleeAttack meleeAttack;
        private CharacterClasses characterClass;

        public string Id
        {
            get;
            private set;
        }        

        public string Name
        {
            get;
            private set;
        }

        public CharacterClasses CharacterClass
        {
            get
            {
                return characterClass;
            }
        }

        public PlayerCharacterBaseStats BaseStats
        {
            get;
            private set;
        }   

        public PlayerCharacterAdditionalStats StatModifiers
        {
            get;
            private set;
        }

        public PlayerCharacterTotalStats TotalStats
        {
            get;
            private set;
        }

        public BoundingBox BoundingBox
        {
            get;
            private set;
        }              

        public FacingDirection FacingDirection
        {
            get;
            private set;
        }

        public ItemInventory ItemInventory
        {
            get;
            private set;
        }

        public int EvasionRating
        {
            get
            {
                return TotalStats.EvasionRating;    
            }
        }

        public bool IsDead
        {
            get
            {
                return TotalStats.CurrentLife <= 0;
            }
        }

        private PlayerCharacter()
        {
            randomNumberGenerator = IoAdaptersFactoryForCore.GetInstance().GetRandomNumberGeneratorInstance();
            StatModifiers = new PlayerCharacterAdditionalStats();
            TotalStats = new PlayerCharacterTotalStats();
            ItemInventory = new ItemInventory();    
        }

        private void CreateMeleeAttack(MeleeHitArcProperties meleeHitArcProperties)
        {
            meleeAttack = new MeleeAttack.MeleeAttackBuilder()
                .SetTimeToHitFromStartOfAttack((1.0 / TotalStats.RightHandAttacksPerSecond) / 2.0)
                .SetPositionOffsetRightSwingToPlayerCharacterCenter(new Position(meleeHitArcProperties.HitArcCenterXOffset, meleeHitArcProperties.HitArcCenterYOffset))
                .SetOriginalAttackRange(meleeHitArcProperties.HitArcRadius)
                .SetHitArcStartAngle(meleeHitArcProperties.HitArcStartAngle)
                .SetHitArcEndAngle(meleeHitArcProperties.HitArcEndAngle)
                .Build();
        }

        public void Tick(double actionTime)
        {
            meleeAttack.Tick(actionTime);
        }

        public bool CanAutoAttack()
        {
            return !IsDead && EnoughTimePassedForTheNextAttackToBeExecuted();
        }

        public AsyncResponse<List<IBattleActionResult>> AutoAttack()
        {
            AsyncResponse<List<IBattleActionResult>> result = new AsyncResponse<List<IBattleActionResult>>();
            List<IBattleActionResult> battleActionResults = new List<IBattleActionResult>();

            if (!IsDead && EnoughTimePassedForTheNextAttackToBeExecuted())
            {
                AsyncResponse<HashSet<Enemy>> enemiesHit = meleeAttack.Start(TotalStats.RightHandAttacksPerSecond);

                enemiesHit.OnResponseReceived((enemies) => DealDamageToHitEnemies(enemies, result));
            }
            else
            {
                battleActionResults.Add(new NoAttackExecutedBattleLogEntry());
                result.SetResponseObject(battleActionResults);
            }

            return result;
        }

        public bool IsAttacking()
        {
            return !EnoughTimePassedForTheNextAttackToBeExecuted();
        }

        public int MoveLeft(double actionTime)
        {
            if (!IsDead)
            {
                meleeAttack.Cancel();
                FacingDirection = FacingDirection.LEFT;
                timeSinceLastMovement += actionTime;
                return CalculateMovementDistance();                
            }

            return 0;
        }

        public int MoveRight(double actionTime)
        {
            if (!IsDead)
            {
                meleeAttack.Cancel();
                FacingDirection = FacingDirection.RIGHT;
                timeSinceLastMovement += actionTime;
                return CalculateMovementDistance();
            }

            return 0;
        }

        public int CalculateMovementDistance()
        {
            int result = 0;
            while (timeSinceLastMovement >= TotalStats.SecondsToMoveOneUnit) 
            {
                timeSinceLastMovement -= TotalStats.SecondsToMoveOneUnit;
                result++;
            }

            return result;            
        }    

        public void FullyHealHp()
        {
            TotalStats.Heal();
        }

        public void FullyHealHpAndMp()
        {
            TotalStats.FullHeal();
        }

        public void TakePhysicalDamage(int incomingDamage)
        {
            if (IsDead)
            {
                return;
            }

            int finalDamage = Formulas.CalculatePhysicalDamageAfterReduction(incomingDamage, TotalStats.Armor);
            TotalStats.ReduceCurrentLifeBy(finalDamage);

            PresentDamage(finalDamage);

            if (IsDead)
            {
                OnDeath();
            }
        }    

        public Org.Ethasia.Fundetected.Core.Equipment.Equipment PickupEquipment(Org.Ethasia.Fundetected.Core.Equipment.Equipment equipment)
        {
            if (IsDead)
            {
                return null;
            }

            Org.Ethasia.Fundetected.Core.Equipment.Equipment result = ItemInventory.EquippedItems.EquipIntoFreeSlotBasedOnItemClass(equipment);

            if (result != equipment)
            {
                RecalculateTotalStats();
                return result;
            }
            else
            {
                if (!ItemInventory.InventoryGrid.AddItemAtNextFreePosition(equipment.CreateInventoryShape()))
                {
                    return result;
                }

                return null;
            }
        }

        public Potion PickupPotion(Potion potion)
        {
            if (IsDead)
            {
                return null;
            }

            if (!ItemInventory.InventoryGrid.AddItemAtNextFreePosition(potion.CreateInventoryShape()))
            {
                return potion;
            }

            return null;
        }

        public PlayerEquipmentItemsExtractionVisitor CreateItemExtractionVisitor()
        {
            return new PlayerEquipmentItemsExtractionVisitor(ItemInventory.EquippedItems);
        }

        public ItemInventoryExtractionVisitor CreateInventoryItemExtractionVisitor()
        {
            return new ItemInventoryExtractionVisitor(ItemInventory.InventoryGrid);
        }

        public Item DropPickedInventoryItem()
        {
            if (IsDead)
            {
                return null;
            }

            if (ItemInventory.ItemOnCursor != null)
            {
                Item droppedItem = ItemInventory.DropPickedItem();
                Area.ActiveArea.SetItemPositionToPlayerPosition(droppedItem);

                return droppedItem;
            }

            return null;
        }

        public void RecalculateTotalStats()
        {
            TotalStats.Calculate(BaseStats, StatModifiers, ItemInventory.EquippedItems.EquipmentStats);
            meleeAttack.SetAdditionalAttackRange(TotalStats.RightHandAbilityRange);
        }

        private void PresentDamage(int damageTaken)
        {
            IPlayerDamageTakenInteractor playerDamageTakenInteractor = InteractorsFactoryForCore.GetInstance().GetPlayerDamageTakenInteractorInstance();
            
            IPlayerDamageTakenInteractor.PlayerDamageContext playerDamageContext = new IPlayerDamageTakenInteractor.PlayerDamageContext();
            playerDamageContext.DamageTaken = damageTaken;
            playerDamageContext.MaximumHealth = TotalStats.MaximumLife;
            playerDamageContext.CurrentHealth = TotalStats.CurrentLife;

            playerDamageTakenInteractor.NotifyPlayerOfDamageTaken(playerDamageContext);
        }

        private void DealDamageToHitEnemies(HashSet<Enemy> enemies, AsyncResponse<List<IBattleActionResult>> battleActionResponse)
        {
            List<IBattleActionResult> battleActionResults = new List<IBattleActionResult>();

            foreach (Enemy target in enemies)
            {
                if (!target.IsDead())
                {
                    float chanceToHit = Formulas.CalculateChanceToHit(TotalStats.AccuracyRating, target.EvasionRating);
                            
                    if (randomNumberGenerator.CheckProbabilityIsHit(chanceToHit))
                    {
                        DamageRange damageRange = TotalStats.PhysicalDamageWithRightHandMeleeAttacks;

                        int damage = randomNumberGenerator.GenerateIntegerBetweenAnd(damageRange.MinDamage, damageRange.MaxDamage);

                        int damageTaken = target.TakePhysicalHit(damage);
                        GainExperienceMaybeLevelUp(target);

                        battleActionResults.Add(new PlayerAbilityActionResult.Builder()
                            .SetTarget(target)
                            .SetTargetDamageTaken(damageTaken)
                            .Build());
                    }
                    else 
                    {
                        AttackMissedBattleLogEntry attackMissResult = new AttackMissedBattleLogEntry.Builder()
                            .SetEnemyPositionX(target.Position.X)
                            .SetEnemyPositionY(target.Position.Y)
                            .Build();

                        battleActionResults.Add(attackMissResult);
                    }
                }
            }

            battleActionResponse.SetResponseObject(battleActionResults);
        }

        private void GainExperienceMaybeLevelUp(Enemy target)
        {
            if (0 == target.CurrentLife)
            {
                int currentLevel = BaseStats.LevelingSystem.Level;
                BaseStats.LevelingSystem.AddExperiencePoints(target.ExperiencePointsGivenOnDeath);

                int newLevel = BaseStats.LevelingSystem.Level;
                if (newLevel > currentLevel)
                {
                    BaseStats.LevelUp(newLevel - currentLevel);
                    RecalculateTotalStats();
                    TotalStats.FullHeal();
                }
            }            
        }

        private bool EnoughTimePassedForTheNextAttackToBeExecuted()
        {
            return meleeAttack.EnoughTimePassedForTheNextAttackToBeExecuted(TotalStats.RightHandAttacksPerSecond);
        }

        private void OnDeath()
        {
            int lostExperiencePoints = BaseStats.LevelingSystem.ApplyDeathPenalty();
            InteractorsFactoryForCore.GetInstance().GetPlayerDeathInteractorInstance().NotifyPlayerDied(lostExperiencePoints);
        }

        public class PlayerCharacterBuilder
        {
            private string id;
            private BoundingBox boundingBox;
            private FacingDirection facingDirection;
            private string name;
            private CharacterClasses characterClass;

            private PlayerCharacterBaseStats playerCharacterBaseStats;
            private MeleeHitArcProperties meleeHitArcProperties;

            public PlayerCharacterBuilder SetId(string value)
            {
                id = value;
                return this;
            }            

            public PlayerCharacterBuilder SetBoundingBox(BoundingBox value)
            {
                boundingBox = value;
                return this;
            }  

            public PlayerCharacterBuilder SetFacingDirection(FacingDirection value)
            {
                facingDirection = value;
                return this;
            }   

            public PlayerCharacterBuilder SetName(string value)
            {
                name = value;
                return this;
            }

            public PlayerCharacterBuilder SetCharacterClass(CharacterClasses value)
            {
                characterClass = value;
                return this;
            }  

            public PlayerCharacterBuilder SetPlayerCharacterBaseStats(PlayerCharacterBaseStats value)
            {
                playerCharacterBaseStats = value;
                return this;
            }       

            public PlayerCharacterBuilder SetMeleeHitArcProperties(MeleeHitArcProperties value)
            {
                meleeHitArcProperties = value;
                return this;
            }                                                     

            public PlayerCharacter Build()
            {
                PlayerCharacter result = new PlayerCharacter();

                result.Id = string.IsNullOrEmpty(id) ? Guid.NewGuid().ToString() : id;

                result.BoundingBox = boundingBox;

                result.FacingDirection = facingDirection;

                result.Name = name;
                result.characterClass = characterClass;

                result.BaseStats = playerCharacterBaseStats;
                result.TotalStats.Calculate(playerCharacterBaseStats, result.StatModifiers, result.ItemInventory.EquippedItems.EquipmentStats);

                result.CreateMeleeAttack(meleeHitArcProperties);

                return result;
            }  
        }
    }
}