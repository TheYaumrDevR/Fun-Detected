using System;

using Org.Ethasia.Fundetected.Ioadapters.Technical;

namespace Org.Ethasia.Fundetected.Technical.Mocks
{
    public class MainMenuWindowMock : IMainMenuWindow
    {
        public event Action SaveClicked;
        public event Action QuitClicked;

        public void RaiseSaveClicked()
        {
            SaveClicked?.Invoke();
        }

        public void RaiseQuitClicked()
        {
            QuitClicked?.Invoke();
        }
    }
}