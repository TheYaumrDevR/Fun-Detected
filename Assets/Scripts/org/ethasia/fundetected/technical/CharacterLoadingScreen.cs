using UnityEngine;
using UnityEngine.UIElements;

using Org.Ethasia.Fundetected.Ioadapters.Controllers;
using Org.Ethasia.Fundetected.Technical.UIToolkit;

namespace Org.Ethasia.Fundetected.Technical
{
    [RequireComponent(typeof(UIDocument))]
    public class CharacterLoadingScreen : MonoBehaviour
    {
        private CharacterSelectionController characterSelectionController;

        void Start()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
            var window = root.Q<CharacterSelectionWindow>("CharacterSelectionWindow");

            characterSelectionController = new CharacterSelectionController(window.SelectionPanel);        
        }
    }
}