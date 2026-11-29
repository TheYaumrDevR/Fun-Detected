using System;

namespace Org.Ethasia.Fundetected.Ioadapters.Technical
{
    public interface IMainMenuWindow
    {
        event Action SaveClicked;
        event Action QuitClicked;
    }
}