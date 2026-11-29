using Org.Ethasia.Fundetected.Ioadapters.Technical;

namespace Org.Ethasia.Fundetected.Technical.Mocks
{
    public class ApplicationQuitActionMock : IApplicationQuitAction
    {
        public bool QuitWasCalled
        {
            get;
            private set;
        }

        public void Quit()
        {
            QuitWasCalled = true;
        }
    }
}