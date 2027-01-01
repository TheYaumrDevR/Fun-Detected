using Org.Ethasia.Fundetected.Core.Map;

namespace Org.Ethasia.Fundetected.Core.Items
{
    public abstract class Item : PhysicsObject
    {
        public string MasterDataId
        {
            get;
            private set;
        }

        public string Name
        {
            get;
            private set;
        }

        public ItemClass ItemClass
        {
            get;
            private set;
        }

        public int MinimumItemLevel
        {
            get;
            private set;
        }

        public int ItemLevel
        {
            get;
            private set;
        }

        public ItemPotential Potential
        {
            get;
            protected set;
        }

        public ItemMaterials Material
        {
            get;
            private set;
        }

        protected Item()
        {
            PhysicsBody.RegisterStopFallingEventObserver(new PhysicsBodyDropSoundPlayingEventObserver(this));
            PhysicsBody.RegisterStopFallingEventObserver(new ItemPresentationUpdateEventObserver(this));
        }

        public ItemInInventoryShape CreateInventoryShape()
        {
            return ItemClass.CreateInventoryShape(this);
        }

        public Item CloneWithItemLevel(int itemLevel)
        {
            Item result = Clone();
            result.ItemLevel = itemLevel;
            
            return result;
        }

        public Item Clone()
        {
            Item result = CloneActual();
            result.UniqueId = Name + System.Guid.NewGuid().ToString();
            result.ItemLevel = ItemLevel;
            return result;
        }

        public abstract void RerollEntireItem();

        public abstract void Accept(ItemVisitor visitor);

        public abstract Item OnPickup(PlayerCharacter player);

        protected abstract Item CloneActual();

        protected void CloneItemFields(Item clone)
        {
            clone.MasterDataId = MasterDataId;
            clone.Name = Name;
            clone.ItemClass = ItemClass;
            clone.MinimumItemLevel = MinimumItemLevel;
            clone.ItemLevel = ItemLevel;
            clone.Potential = Potential;
            clone.CollisionShape = CollisionShape.Clone();
            clone.Material = Material;
        }

        public abstract class Builder<TBuilder> where TBuilder : Builder<TBuilder>
        {
            private string masterDataId;
            private string uniqueId;
            private string name;
            private ItemClass itemClass;
            private int minimumItemLevel;
            private int itemLevel;
            private ItemMaterials material;
            private int collisionShapeDistanceToLeftEdgeFromCenter;
            private int collisionShapeDistanceToRightEdgeFromCenter;
            private int collisionShapeDistanceToTopEdgeFromCenter;
            private int collisionShapeDistanceToBottomEdgeFromCenter;

            protected abstract TBuilder Self { get; }

            public TBuilder SetMasterDataId(string value)
            {
                this.masterDataId = value;
                return Self;
            }

            public TBuilder SetUniqueId(string value)
            {
                this.uniqueId = value;
                return Self;
            }            

            public TBuilder SetName(string value)
            {
                this.name = value;
                return Self;
            }

            public TBuilder SetItemClass(ItemClass value)
            {
                this.itemClass = value;
                return Self;
            }

            public TBuilder SetMinimumItemLevel(int value)
            {
                this.minimumItemLevel = value;
                return Self;
            }

            public TBuilder SetItemLevel(int value)
            {
                this.itemLevel = value;
                return Self;
            }

            public TBuilder SetMaterial(ItemMaterials value)
            {
                this.material = value;
                return Self;
            }

            public TBuilder SetCollisionShapeDistanceToLeftEdgeFromCenter(int value)
            {
                this.collisionShapeDistanceToLeftEdgeFromCenter = value;
                return Self;
            }

            public TBuilder SetCollisionShapeDistanceToRightEdgeFromCenter(int value)
            {
                this.collisionShapeDistanceToRightEdgeFromCenter = value;
                return Self;
            }

            public TBuilder SetCollisionShapeDistanceToTopEdgeFromCenter(int value)
            {
                this.collisionShapeDistanceToTopEdgeFromCenter = value;
                return Self;
            }

            public TBuilder SetCollisionShapeDistanceToBottomEdgeFromCenter(int value)
            {
                this.collisionShapeDistanceToBottomEdgeFromCenter = value;
                return Self;
            }

            protected void FillItemFields(Item statlessItem)
            {
                RectangleCollisionShape collisionShape = new RectangleCollisionShape.Builder()
                    .SetPosition(new Position(0, 0))
                    .SetCollisionShapeDistanceToLeftEdgeFromCenter(collisionShapeDistanceToLeftEdgeFromCenter)
                    .SetCollisionShapeDistanceToRightEdgeFromCenter(collisionShapeDistanceToRightEdgeFromCenter)
                    .SetCollisionShapeDistanceToTopEdgeFromCenter(collisionShapeDistanceToTopEdgeFromCenter)
                    .SetCollisionShapeDistanceToBottomEdgeFromCenter(collisionShapeDistanceToBottomEdgeFromCenter)
                    .Build();

                statlessItem.MasterDataId = masterDataId;
                statlessItem.UniqueId = uniqueId;
                statlessItem.Name = name;
                statlessItem.ItemClass = itemClass;
                statlessItem.MinimumItemLevel = minimumItemLevel;
                statlessItem.ItemLevel = itemLevel;
                statlessItem.Material = material;
                statlessItem.CollisionShape = collisionShape;
            }
        }
    }
}