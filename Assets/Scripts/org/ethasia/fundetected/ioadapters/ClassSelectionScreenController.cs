using UnityEngine;
using UnityEngine.SceneManagement;

using Org.Ethasia.Fundetected.Core;
using Org.Ethasia.Fundetected.Core.Map;
using Org.Ethasia.Fundetected.Interactors.Initialization;

namespace Org.Ethasia.Fundetected.Ioadapters
{
    public class ClassSelectionScreenController : MonoBehaviour
    {     
        private StartGameInteractor startGameInteractor;

        public void Start()
        {
            startGameInteractor = new StartGameInteractor();
        }

        public void OnClassConfirmed(CharacterClasses characterClass, string characterName)
        {
            if (CharacterNameValidator.Validate(characterName) != CharacterNameValidationResult.VALID)
            {
                return;
            }

            SceneManager.LoadScene("MainGame");
            startGameInteractor.CreateCharacterAndStartGame(characterClass, characterName);
        }
    }
}
