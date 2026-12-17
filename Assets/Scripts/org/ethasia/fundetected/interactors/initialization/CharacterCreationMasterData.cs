using Org.Ethasia.Fundetected.Interactors.Combat;
using Org.Ethasia.Fundetected.Interactors.Map;

namespace Org.Ethasia.Fundetected.Interactors.Initialization
{
    public struct CharacterCreationMasterData
    {
        public MeleeHitArcMasterData MeleeHitArcMasterData
        {
            get;
            set;
        }

        public BoundingBoxMasterData BoundingBoxMasterData
        {
            get;
            set;
        }
    }
}