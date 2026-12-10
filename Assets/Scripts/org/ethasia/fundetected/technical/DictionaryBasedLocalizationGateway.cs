using System.Collections.Generic;

using Org.Ethasia.Fundetected.Ioadapters.Presentation;

namespace Org.Ethasia.Fundetected.Technical
{
    // Can be used if no proper localization is implemented
    public class DictionaryBasedLocalizationGateway : ILocalizationGateway
    {
        private Dictionary<string, string> localizedStrings = new Dictionary<string, string>
        {
            { "inventory-window-title", "Inventory" },
            { "main-menu-window-title", "Game Menu" },
            { "main-menu-save-button-label", "Save" },
            { "main-menu-quit-button-label", "Quit" },
            { "title-screen-main-menu-title", "Main Menu" },
            { "main-menu-new-character-button-label", "New Character" },
            { "main-menu-load-character-button-label", "Select Character" },
            { "confirmation-dialog-no-button-label", "No" },
            { "confirmation-dialog-yes-button-label", "Yes" },
            { "death-screen-title", "You have died" },
            { "death-screen-continue-hint", "Press Esc to continue" },
            { "death-screen-continue-hint-hc", "Press Esc to return to the main menu" },
            { "death-screen-loss-hint", "Death takes its toll of {0} experience points" },
            { "death-screen-loss-hint-hc", "The afterlife permanently claims your character" },
            { "death-screen-hc-remembrance-text", "Your fellow mercenaries will remember your deeds" },
            { "quit-game-confirmation-title", "Quit Game?" },
            { "quit-game-confirmation-text", "Are you sure you want to quit the game? All unsaved progress will be lost." },
            { "save-game-confirmation-title", "Save Game" },
            { "save-game-confirmation-text", "Saving the game will overwrite your last save. Are you sure?" },
            { "weapon-tooltip-phys-dam", "Physical Damage: <b>{0}-{1}</b>" },
            { "weapon-tooltip-spell-dam", "Spell Damage: <b>{0}-{1}</b>" },
            { "weapon-tooltip-crit-chance", "Critical Strike Chance: <b>{0}%</b>" },
            { "weapon-tooltip-skills-per-second", "Usages per Second: <b>{0}</b>" },
            { "armor-tooltip-armor", "Armor: <b>{0}</b>" },
            { "armor-tooltip-movement-speed", "Movement Speed: <b>{0}%</b>" },
            { "life-potion-tooltip-heal-value", "Recovers <b>{0}</b> Life on Use" },
            { "life-potion-tooltip-usages", "Maximum Usages: <b>{0}</b>" },

            { "PlusStrengthAffix", "+{0} to Strength" },
            { "PlusAgilityAffix", "+{0} to Agility" },
            { "PlusIntelligenceAffix", "+{0} to Intelligence" },
            { "IncreasedGlobalPhysicalDamageAffix", "+{0}% to Global Physical Damage Increase" },
            { "IncreasedPhysicalDamageWithAttacksAffix", "+{0}% to Global Physical Damage with Attacks Increase" },
            { "IncreasedGlobalArmourAffix", "+{0}% to Global Armour Increase" },
            { "PlusMinMaxGlobalPhysicalDamageWithAttacksAffix", "+{0} to {1} to Global Physical Damage with Attacks" },
            { "IncreasedAttackSpeedAffix", "+{0}% to Local Attack Speed Increase" },
            { "IncreasedGlobalAttackSpeedAffix", "+{0}% to Global Attack Speed Increase" },
            { "IncreasedLocalArmourAffix", "+{0}% to Local Armour Increase" },
            { "IncreasedLocalPhysicalDamageAffix", "+{0}% to Local Physical Damage Increase" },
            { "IncreasedMaximumLifeAffix", "+{0}% to Maximum Life Increase" },
            { "PlusGlobalArmorAffix", "+{0} to Global Armor" },
            { "PlusMaximumLifeAffix", "+{0} to Maximum Life" },
            { "PlusMaximumManaAffix", "+{0} to Maximum Mana" },
            { "PlusMinMaxPhysicalDamageAffix", "+{0} to {1} Local Physical Damage" }
        };

        public string GetLocalizedString(string key)
        {
            return localizedStrings.TryGetValue(key, out var value) ? value : key;
        }
    }
}