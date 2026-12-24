using Org.Ethasia.Fundetected.Core.Combat;
using Org.Ethasia.Fundetected.Core.Map;
using Org.Ethasia.Fundetected.Core.Maths;

namespace Org.Ethasia.Fundetected.Interactors.Presentation
{
    public class GuiSetupInteractor
    {
        public void InitializeGui()
        {
            IResourceBarPresenter resourceBarPresenter = IoAdaptersFactoryForInteractors.GetInstance().GetResourceBarPresenterInstance();

            PlayerCharacterTotalStats playerStats = Area.ActiveArea.Player.TotalStats;

            int maximumLife = playerStats.MaximumLife;
            int currentLife = playerStats.CurrentLife;

            int maximumMana = playerStats.MaximumMana;
            int currentMana = playerStats.CurrentMana;

            var levelingSystem = Area.ActiveArea.Player.BaseStats.LevelingSystem;

            resourceBarPresenter.PresentHealthBarBasedOnCurrentAndMaximumHealth(currentLife, maximumLife);
            resourceBarPresenter.PresentManaBarBasedOnCurrentAndMaximumMana(currentMana, maximumMana);

            IoAdaptersFactoryForInteractors.GetInstance().GetExperienceBarPresenterInstance().PresentExperienceBar(new ExperienceBarPresentationContext
            {
                CurrentExperience = levelingSystem.ExperiencePoints,
                RequiredExperience = Formulas.GetExperiencePointsForNextLevel(levelingSystem.Level + 1),
                CurrentLevel = levelingSystem.Level
            });
        }
    }
}