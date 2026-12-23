namespace Org.Ethasia.Fundetected.Core
{
    public enum CharacterNameValidationResult 
    { 
        VALID, 
        EMPTY, 
        TOO_LONG, 
        INVALID_CHARACTERS 
    }

    public static class CharacterNameValidator
    {
        public const int MAX_LENGTH = 20;

        public static CharacterNameValidationResult Validate(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return CharacterNameValidationResult.EMPTY;
            }

            if (name.Length > MAX_LENGTH) 
            {
                return CharacterNameValidationResult.TOO_LONG;
            }

            foreach (char character in name)
            {
                if (!char.IsLetter(character) && character != ' ')
                {
                    return CharacterNameValidationResult.INVALID_CHARACTERS;
                }
            }

            return CharacterNameValidationResult.VALID;
        }
    }
}