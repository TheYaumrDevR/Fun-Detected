using NUnit.Framework;

namespace Org.Ethasia.Fundetected.Core.Tests
{
    public class CharacterNameValidatorTest
    {
        [Test]
        public void TestValidateNullNameIsEmpty()
        {
            CharacterNameValidationResult result = CharacterNameValidator.Validate(null);

            Assert.That(result, Is.EqualTo(CharacterNameValidationResult.EMPTY));
        }

        [TestCase("")]
        [TestCase(" ")]
        [TestCase("     ")]
        [TestCase("\t")]
        public void TestValidateEmptyOrWhitespaceNameIsEmpty(string name)
        {
            CharacterNameValidationResult result = CharacterNameValidator.Validate(name);

            Assert.That(result, Is.EqualTo(CharacterNameValidationResult.EMPTY));
        }

        [Test]
        public void TestValidateNameWithMaximumLengthIsValid()
        {
            string name = new string('a', CharacterNameValidator.MAX_LENGTH);

            CharacterNameValidationResult result = CharacterNameValidator.Validate(name);

            Assert.That(result, Is.EqualTo(CharacterNameValidationResult.VALID));
        }

        [TestCase(1)]
        [TestCase(10)]
        public void TestValidateNameExceedingMaximumLengthIsTooLong(int excessCharacters)
        {
            string name = new string('a', CharacterNameValidator.MAX_LENGTH + excessCharacters);

            CharacterNameValidationResult result = CharacterNameValidator.Validate(name);

            Assert.That(result, Is.EqualTo(CharacterNameValidationResult.TOO_LONG));
        }

        [Test]
        public void TestValidateTooLongNameWithInvalidCharactersIsTooLong()
        {
            string name = new string('1', CharacterNameValidator.MAX_LENGTH + 1);

            CharacterNameValidationResult result = CharacterNameValidator.Validate(name);

            Assert.That(result, Is.EqualTo(CharacterNameValidationResult.TOO_LONG));
        }

        [TestCase("Bob2")]
        [TestCase("1Bob")]
        [TestCase("B0b")]
        [TestCase("12345")]
        [TestCase("Bob!")]
        [TestCase("Bob_Smith")]
        [TestCase("Bob-Smith")]
        [TestCase("Bob.")]
        [TestCase("@Bob")]
        [TestCase("B#b$")]
        [TestCase("Bob\tSmith")]
        [TestCase("Bob\nSmith")]
        [TestCase("!?%&")]
        public void TestValidateNameWithNonLettersIsInvalidCharacters(string name)
        {
            CharacterNameValidationResult result = CharacterNameValidator.Validate(name);

            Assert.That(result, Is.EqualTo(CharacterNameValidationResult.INVALID_CHARACTERS));
        }

        [TestCase("Bob")]
        [TestCase("b")]
        [TestCase("BOB")]
        [TestCase("Anna Maria")]
        [TestCase("Sir Fun Enjoyer")]
        [TestCase("Jürgen")]
        [TestCase("Ægir")]
        public void TestValidateNameWithOnlyLettersAndSpacesIsValid(string name)
        {
            CharacterNameValidationResult result = CharacterNameValidator.Validate(name);

            Assert.That(result, Is.EqualTo(CharacterNameValidationResult.VALID));
        }
    }
}