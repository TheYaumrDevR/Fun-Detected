using UnityEngine;
using UnityEngine.SceneManagement;

using Org.Ethasia.Fundetected.Core.Map;
using Org.Ethasia.Fundetected.Interactors.Initialization;

namespace Org.Ethasia.Fundetected.Ioadapters
{
    public class ClassSelectionScreenController : MonoBehaviour
    {     
        private StartGameInteractor startGameInteractor;

        public void Start()
        {
            startGameInteractor = new StartGameInteractor();
        }

        public void OnClassConfirmed(CharacterClasses characterClass)
        {
            switch (characterClass)
            {
                case CharacterClasses.BATTLE_MAGE:
                    OnBattleMageSelected();
                    break;
                case CharacterClasses.JOCK:
                    OnJockSelected();
                    break;
                case CharacterClasses.DUELIST:
                    OnDuelistSelected();
                    break;
                case CharacterClasses.ZOOMER:
                    OnZoomerSelected();
                    break;
                case CharacterClasses.CUCK:
                    OnCuckSelected();
                    break;
                case CharacterClasses.MAGICIAN:
                    OnMagicianSelected();
                    break;
            }
        }

        public void OnBattleMageSelected()
        {
            SceneManager.LoadScene("MainGame");
            startGameInteractor.CreateCharacterAndStartGame(CharacterClasses.BATTLE_MAGE);
        }

        public void OnJockSelected()
        {
            SceneManager.LoadScene("MainGame");
            startGameInteractor.CreateCharacterAndStartGame(CharacterClasses.JOCK);
        }

        public void OnDuelistSelected()
        {
            SceneManager.LoadScene("MainGame");
            startGameInteractor.CreateCharacterAndStartGame(CharacterClasses.DUELIST);
        }

        public void OnZoomerSelected()
        {
            SceneManager.LoadScene("MainGame");
            startGameInteractor.CreateCharacterAndStartGame(CharacterClasses.ZOOMER);
        }

        public void OnCuckSelected()
        {
            SceneManager.LoadScene("MainGame");
            startGameInteractor.CreateCharacterAndStartGame(CharacterClasses.CUCK);
        }

        public void OnMagicianSelected()
        {
            SceneManager.LoadScene("MainGame");
            startGameInteractor.CreateCharacterAndStartGame(CharacterClasses.MAGICIAN);
        }
    }
}
