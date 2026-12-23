using Org.Ethasia.Fundetected.Core;

namespace Org.Ethasia.Fundetected.Interactors.Initialization
{
    public class CharacterNameValidationInteractor
    {
        private ICharacterNameValidationPresenter nameValidationPresenter;

        public CharacterNameValidationInteractor()
        {
            nameValidationPresenter = IoAdaptersFactoryForInteractors.GetInstance().GetCharacterNameValidationPresenterInstance();
        }

        public void ValidateCharacterName(string name)
        {
            nameValidationPresenter.PresentValidationResult(CharacterNameValidator.Validate(name));
        }
    }
}