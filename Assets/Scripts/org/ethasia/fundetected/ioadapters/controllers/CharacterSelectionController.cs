using System.Collections.Generic;

using Org.Ethasia.Fundetected.Core.Map;
using Org.Ethasia.Fundetected.Ioadapters.Technical;

namespace Org.Ethasia.Fundetected.Ioadapters.Controllers
{
    public class CharacterSelectionController
    {
        private const string TITLE_SCENE = "MainMenu";

        private ISceneLoader sceneLoader;

        public CharacterSelectionController(ICharacterSelectionPanel characterSelectionPanel)
        {
            sceneLoader = TechnicalFactory.GetInstance().CreateSceneLoader();

            characterSelectionPanel.CancelClicked += OnCancelClicked;
        }

        private void OnCancelClicked()
        {
            sceneLoader.LoadScene(TITLE_SCENE);
        }
    }
}