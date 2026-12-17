using UnityEngine;
using UnityEngine.UIElements;

using Org.Ethasia.Fundetected.Interactors.Initialization;
using Org.Ethasia.Fundetected.Ioadapters;
using Org.Ethasia.Fundetected.Technical.UIToolkit;

namespace Org.Ethasia.Fundetected.Technical
{
    [RequireComponent(typeof(UIDocument))]
    public class CharacterCreationScreen : MonoBehaviour
    {
        [SerializeField]
        private ClassSelectionScreenController classSelectionScreenController;
        private CharacterCreationStatsInformationInteractor statsInteractor;

        void Start()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            CharacterCreationWindow characterCreationWindow = root.Q<CharacterCreationWindow>("CharacterCreationWindow");
            CharacterCreationStatsPanel statsPanel = root.Q<CharacterCreationStatsPanel>("character-creation-stats-panel");

            characterCreationWindow.ClassConfirmed += classSelectionScreenController.OnClassConfirmed;
            CharacterCreationStatsPresenter.View = statsPanel;

            statsInteractor = new CharacterCreationStatsInformationInteractor();
            characterCreationWindow.ClassSelected += statsInteractor.UpdateStartingStatsInformationForCharacterClass;
        }
    }
}