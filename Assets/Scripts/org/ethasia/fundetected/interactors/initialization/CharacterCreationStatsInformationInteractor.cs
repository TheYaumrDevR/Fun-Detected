using Org.Ethasia.Fundetected.Core;
using Org.Ethasia.Fundetected.Core.Map;

namespace Org.Ethasia.Fundetected.Interactors.Initialization
{
    public class CharacterCreationStatsInformationInteractor
    {
        private ICharacterCreationStatsPresenter characterCreationStatsPresenter;
        private PlayerStartingStatsFactory startingStatsFactory = new PlayerStartingStatsFactory();

        public CharacterCreationStatsInformationInteractor()
        {
            IoAdaptersFactoryForInteractors factory = IoAdaptersFactoryForInteractors.GetInstance();
            characterCreationStatsPresenter = factory.GetCharacterCreationStatsPresenterInstance();
        }

        public void UpdateStartingStatsInformationForCharacterClass(CharacterClasses characterClass)
        {
            PlayerCharacterBaseStats baseStats = startingStatsFactory.CreateBaseStats(characterClass);

            PlayerCharacterTotalStats totalStats = new PlayerCharacterTotalStats();
            totalStats.Calculate(baseStats, new PlayerCharacterAdditionalStats(), new StatsFromEquipment());

            characterCreationStatsPresenter.PresentStats(new CharacterCreationStatsResult
            {
                Strength = totalStats.Strength,
                Agility = totalStats.Agility,
                Intelligence = totalStats.Intelligence,
                MaxLife = totalStats.MaximumLife,
                MaxMana = totalStats.MaximumMana,
                Accuracy = totalStats.AccuracyRating,
                Evasion = totalStats.EvasionRating
            });
        }
    }
}