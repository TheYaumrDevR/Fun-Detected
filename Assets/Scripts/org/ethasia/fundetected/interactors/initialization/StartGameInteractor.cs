using Org.Ethasia.Fundetected.Core.Map;

namespace Org.Ethasia.Fundetected.Interactors.Initialization
{
    public class StartGameInteractor
    {
        public void CreateCharacterAndStartGame(CharacterClasses characterClass, string playerName)
        {
            PlayerCharacterSpawner spawner = new PlayerCharacterSpawner();

            PlayerCharacter playerCharacter = new PlayerCharacter.PlayerCharacterBuilder()
                .SetName(playerName.Trim())
                .SetFacingDirection(FacingDirection.RIGHT)
                .SetCharacterClass(characterClass)
                .SetPlayerCharacterBaseStats(new PlayerStartingStatsFactory().CreateBaseStats(characterClass))
                .SetMeleeHitArcProperties(spawner.CreateMeleeHitArcProperties())
                .SetBoundingBox(spawner.CreateBoundingBox())
                .Build();

            playerCharacter.TotalStats.FullHeal();

            IoAdaptersFactoryForInteractors.GetInstance().GetSceneSwitcherInstance().SwitchToGame();
            spawner.SpawnAndPresent(playerCharacter);
        }
    }
}