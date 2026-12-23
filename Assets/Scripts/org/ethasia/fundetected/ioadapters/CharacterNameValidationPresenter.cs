using Org.Ethasia.Fundetected.Core;
using Org.Ethasia.Fundetected.Interactors.Initialization;

namespace Org.Ethasia.Fundetected.IoAdapters
{ 
    public class CharacterNameValidationPresenter : ICharacterNameValidationPresenter
    {
        public static ICharacterNameInputView CharacterCreationNameView { get; set; }

        public void PresentValidationResult(CharacterNameValidationResult result)
        {
            CharacterCreationNameView?.ShowNameValidation(result == CharacterNameValidationResult.VALID, GetMessageKeyForValidationResult(result));
        }

        private static string GetMessageKeyForValidationResult(CharacterNameValidationResult result)
        {
            switch (result)
            {
                case CharacterNameValidationResult.EMPTY: 
                    return "character-name-validation-empty";
                case CharacterNameValidationResult.TOO_LONG: 
                    return "character-name-validation-too-long";
                case CharacterNameValidationResult.INVALID_CHARACTERS: 
                    return "character-name-validation-invalid-characters";
                default: 
                    return string.Empty;
            }
        }
    }
}