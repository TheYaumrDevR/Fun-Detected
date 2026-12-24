using System;
using System.Collections.Generic;

using Org.Ethasia.Fundetected.Core.Map;
using Org.Ethasia.Fundetected.Interactors.Persistence;
using Org.Ethasia.Fundetected.Ioadapters.Technical;

namespace Org.Ethasia.Fundetected.Ioadapters.Controllers
{
    public class CharacterSelectionController
    {
        private const string TITLE_SCENE = "MainMenu";
        private const string GAME_SCENE = "MainGame";

        private ISceneLoader sceneLoader;
        private Dictionary<string, PlayerCharacterPersistenceContext> saveGamesById = new Dictionary<string, PlayerCharacterPersistenceContext>();

        public CharacterSelectionController(ICharacterSelectionPanel characterSelectionPanel)
        {
            sceneLoader = TechnicalFactory.GetInstance().CreateSceneLoader();

            characterSelectionPanel.LoadClicked += OnLoadClicked;
            characterSelectionPanel.CancelClicked += OnCancelClicked;

            characterSelectionPanel.ShowCharacters(LoadCharacterListEntries());
        }

        private void OnLoadClicked(CharacterListEntry? selectedCharacter)
        {
            if (!selectedCharacter.HasValue)
            {
                return;
            }

            LoadGameInteractor loadGameInteractor = new LoadGameInteractor();
            PlayerCharacter playerCharacter = loadGameInteractor.RestorePlayerCharacter(saveGamesById[selectedCharacter.Value.Id]);

            sceneLoader.LoadScene(GAME_SCENE);
            loadGameInteractor.StartGame(playerCharacter);
        }

        private void OnCancelClicked()
        {
            sceneLoader.LoadScene(TITLE_SCENE);
        }

        private List<CharacterListEntry> LoadCharacterListEntries()
        {
            List<CharacterListEntry> result = new List<CharacterListEntry>();

            foreach (GamePersistenceContext saveGame in new LoadSaveGamesInteractor().LoadAllSaveGames())
            {
                PlayerCharacterPersistenceContext player = saveGame.Player;

                if (Enum.TryParse(player.CharacterClass, out CharacterClasses characterClass))
                {
                    saveGamesById[player.Id] = player;

                    result.Add(new CharacterListEntry.Builder()
                        .SetId(player.Id)
                        .SetCharacterName(player.Name)
                        .SetLevel(player.Level)
                        .SetCharacterClass(characterClass)
                        .SetMapName(player.AreaPosition.AreaId)
                        .Build());
                }
            }

            return result;
        }
    }
}