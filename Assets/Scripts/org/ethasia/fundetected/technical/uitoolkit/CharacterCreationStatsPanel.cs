using UnityEngine;
using UnityEngine.UIElements;

using Org.Ethasia.Fundetected.Interactors.Initialization;
using Org.Ethasia.Fundetected.Ioadapters;

namespace Org.Ethasia.Fundetected.Technical.UIToolkit
{
    [UxmlElement]
    public partial class CharacterCreationStatsPanel : VisualElement, ICharacterCreationStatsView
    {
        private const string EMPTY_VALUE = "-";

        private Label strengthLabel;
        private Label agilityLabel;
        private Label intelligenceLabel;
        private Label maxLifeLabel;
        private Label maxManaLabel;
        private Label accuracyLabel;
        private Label evasionLabel;

        public CharacterCreationStatsPanel()
        {
            var visualTree = Resources.Load<VisualTreeAsset>("UIElements/CharacterCreationStatsPanel");
            visualTree.CloneTree(this);

            strengthLabel = this.Q<Label>("stats-strength");
            agilityLabel = this.Q<Label>("stats-agility");
            intelligenceLabel = this.Q<Label>("stats-intelligence");
            maxLifeLabel = this.Q<Label>("stats-max-life");
            maxManaLabel = this.Q<Label>("stats-max-mana");
            accuracyLabel = this.Q<Label>("stats-accuracy");
            evasionLabel = this.Q<Label>("stats-evasion");

            ShowEmptyStats();
        }

        public void ShowStats(CharacterCreationStatsResult stats)
        {
            SetStats
            (
                new AttributeStats { Strength = stats.Strength, Agility = stats.Agility, Intelligence = stats.Intelligence },
                new ResourceStats { MaxLife = stats.MaxLife, MaxMana = stats.MaxMana },
                new CombatStats { Accuracy = stats.Accuracy, Evasion = stats.Evasion }
            );
        }

        private void SetStats(AttributeStats attributes, ResourceStats resources, CombatStats combat)
        {
            strengthLabel.text = attributes.Strength.ToString();
            agilityLabel.text = attributes.Agility.ToString();
            intelligenceLabel.text = attributes.Intelligence.ToString();
            maxLifeLabel.text = resources.MaxLife.ToString();
            maxManaLabel.text = resources.MaxMana.ToString();
            accuracyLabel.text = combat.Accuracy.ToString();
            evasionLabel.text = combat.Evasion.ToString();
        }

        private void ShowEmptyStats()
        {
            Label[] statLabels = new[] 
            { 
                strengthLabel, 
                agilityLabel, 
                intelligenceLabel, 
                maxLifeLabel, 
                maxManaLabel, 
                accuracyLabel, 
                evasionLabel 
            };

            foreach (Label label in statLabels)
            {
                label.text = EMPTY_VALUE;
            }
        }
    }
}