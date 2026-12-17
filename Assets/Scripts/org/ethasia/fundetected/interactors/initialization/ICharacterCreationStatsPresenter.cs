namespace Org.Ethasia.Fundetected.Interactors.Initialization
{
    public interface ICharacterCreationStatsPresenter
    {
        void PresentStats(CharacterCreationStatsResult stats);
    }

    public struct CharacterCreationStatsResult
    {
        public int Strength;
        public int Agility;
        public int Intelligence;
        public int MaxLife;
        public int MaxMana;
        public int Accuracy;
        public int Evasion;
    }
}