using UnityEngine;
using UnityEngine.UIElements;

using Org.Ethasia.Fundetected.Ioadapters;
using Org.Ethasia.Fundetected.Technical.UIToolkit;

namespace Org.Ethasia.Fundetected.Technical
{
    [RequireComponent(typeof(UIDocument))]
    public class CharacterCreationScreen : MonoBehaviour
    {
        [SerializeField]
        private ClassSelectionScreenController classSelectionScreenController;

        void Start()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            CharacterCreationWindow characterCreationWindow = root.Q<CharacterCreationWindow>("CharacterCreationWindow");

            characterCreationWindow.ClassConfirmed += classSelectionScreenController.OnClassConfirmed;
        }
    }
}