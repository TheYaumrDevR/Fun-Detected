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
            SetStats(
                new AttributeStats { Strength = stats.Strength, Agility = stats.Agility, Intelligence = stats.Intelligence },
                new ResourceStats { MaxLife = stats.MaxLife, MaxMana = stats.MaxMana },
                new CombatStats { Accuracy = stats.Accuracy, Evasion = stats.Evasion });
        }

        private void SetStats(AttributeStats attributes, ResourceStats resources, CombatStats combat)
        {
            Show(strengthLabel, "character-creation-stats-strength", attributes.Strength.ToString());
            Show(agilityLabel, "character-creation-stats-agility", attributes.Agility.ToString());
            Show(intelligenceLabel, "character-creation-stats-intelligence", attributes.Intelligence.ToString());
            Show(maxLifeLabel, "character-creation-stats-max-life", resources.MaxLife.ToString());
            Show(maxManaLabel, "character-creation-stats-max-mana", resources.MaxMana.ToString());
            Show(accuracyLabel, "character-creation-stats-accuracy", combat.Accuracy.ToString());
            Show(evasionLabel, "character-creation-stats-evasion", combat.Evasion.ToString());
        }

        private void ShowEmptyStats()
        {
            Show(strengthLabel, "character-creation-stats-strength", EMPTY_VALUE);
            Show(agilityLabel, "character-creation-stats-agility", EMPTY_VALUE);
            Show(intelligenceLabel, "character-creation-stats-intelligence", EMPTY_VALUE);
            Show(maxLifeLabel, "character-creation-stats-max-life", EMPTY_VALUE);
            Show(maxManaLabel, "character-creation-stats-max-mana", EMPTY_VALUE);
            Show(accuracyLabel, "character-creation-stats-accuracy", EMPTY_VALUE);
            Show(evasionLabel, "character-creation-stats-evasion", EMPTY_VALUE);
        }

        private static void Show(Label label, string key, string value)
        {
            label.text = string.Format(LocalizedTextProvider.GetText(key), value);
        }
    }
}