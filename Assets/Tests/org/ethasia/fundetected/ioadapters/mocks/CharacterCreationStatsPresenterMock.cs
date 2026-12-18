using Org.Ethasia.Fundetected.Interactors.Initialization;

namespace Org.Ethasia.Fundetected.Ioadapters.Mocks
{
    public class CharacterCreationStatsPresenterMock : ICharacterCreationStatsPresenter
    {
        public CharacterCreationStatsResult LastResult { get; private set; }
        public int PresentCount { get; private set; }

        public void PresentStats(CharacterCreationStatsResult stats)
        {
            LastResult = stats;
            PresentCount++;
        }
    }
}