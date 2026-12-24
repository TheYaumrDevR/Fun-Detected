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

        private ISceneLoader sceneLoader;

        public CharacterSelectionController(ICharacterSelectionPanel characterSelectionPanel)
        {
            sceneLoader = TechnicalFactory.GetInstance().CreateSceneLoader();

            characterSelectionPanel.CancelClicked += OnCancelClicked;

            characterSelectionPanel.ShowCharacters(LoadCharacterListEntries());
        }

        private void OnCancelClicked()
        {
            sceneLoader.LoadScene(TITLE_SCENE);
        }

        private static List<CharacterListEntry> LoadCharacterListEntries()
        {
            List<CharacterListEntry> result = new List<CharacterListEntry>();

            foreach (GamePersistenceContext saveGame in new LoadSaveGamesInteractor().LoadAllSaveGames())
            {
                PlayerCharacterPersistenceContext player = saveGame.Player;

                if (Enum.TryParse(player.CharacterClass, out CharacterClasses characterClass))
                {
                    result.Add(new CharacterListEntry.Builder()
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