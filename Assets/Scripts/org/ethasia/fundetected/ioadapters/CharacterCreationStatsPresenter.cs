using Org.Ethasia.Fundetected.Interactors.Initialization;

namespace Org.Ethasia.Fundetected.Ioadapters
{
    public interface ICharacterCreationStatsView
    {
        void ShowStats(CharacterCreationStatsResult stats);
    }

    public class CharacterCreationStatsPresenter : ICharacterCreationStatsPresenter
    {
        public static ICharacterCreationStatsView View { get; set; }

        public void PresentStats(CharacterCreationStatsResult stats)
        {
            View?.ShowStats(stats);
        }
    }
}