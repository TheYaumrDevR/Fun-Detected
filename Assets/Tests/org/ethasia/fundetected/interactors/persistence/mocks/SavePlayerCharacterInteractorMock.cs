namespace Org.Ethasia.Fundetected.Interactors.Persistence.Mocks
{
    public class SavePlayerCharacterInteractorMock : SavePlayerCharacterInteractor
    {
        public int SaveCallCount
        {
            get;
            private set;
        }

        public override void SaveActivePlayerCharacter()
        {
            SaveCallCount++;
        }
    }
}