using UnityEngine;
using UnityEngine.UIElements;

namespace Org.Ethasia.Fundetected.Technical
{
    [RequireComponent(typeof(UIDocument))]
    public class CharacterLoadingScreen : MonoBehaviour
    {
        void Start()
        {
            VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        }
    }
}