using Org.Ethasia.Fundetected.Core;
using Org.Ethasia.Fundetected.Core.Map;
using Org.Ethasia.Fundetected.Interactors.Initialization;
using Org.Ethasia.Fundetected.Ioadapters.Technical;

namespace Org.Ethasia.Fundetected.Ioadapters
{
    public class ClassSelectionScreenController
    {     
        private StartGameInteractor startGameInteractor;

        public ClassSelectionScreenController()
        {
            startGameInteractor = new StartGameInteractor();
        }

        public void OnClassConfirmed(CharacterClasses characterClass, string characterName)
        {
            if (CharacterNameValidator.Validate(characterName) != CharacterNameValidationResult.VALID)
            {
                return;
            }

            startGameInteractor.CreateCharacterAndStartGame(characterClass, characterName);
        }
    }
}
