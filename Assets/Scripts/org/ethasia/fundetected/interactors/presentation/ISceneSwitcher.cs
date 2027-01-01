namespace Org.Ethasia.Fundetected.Interactors.Presentation
{
    public interface ISceneSwitcher
    {
        void SwitchToMainMenu();
        void SwitchToCharacterCreation();
        void SwitchToCharacterSelection();
        void SwitchToGame();
    }
}