using System;

namespace Org.Ethasia.Fundetected.Ioadapters.Technical
{
    public interface ITitleScreenMainMenu
    {
        event Action NewCharacterClicked;
        event Action LoadCharacterClicked;
        event Action QuitClicked;
    }
}