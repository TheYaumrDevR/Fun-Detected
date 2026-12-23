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

            { "ok-button-label", "OK" },
            { "cancel-button-label", "Cancel" },
            { "delete-button-label", "Delete" },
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

            { "play-button-label", "Play" },

            { "load-character-level-label", "Level: {0} {1}" },
            
            { "weapon-tooltip-phys-dam", "Physical Damage: <b>{0}-{1}</b>" },
            { "weapon-tooltip-spell-dam", "Spell Damage: <b>{0}-{1}</b>" },
            { "weapon-tooltip-crit-chance", "Critical Strike Chance: <b>{0}%</b>" },
            { "weapon-tooltip-skills-per-second", "Usages per Second: <b>{0}</b>" },
            { "armor-tooltip-armor", "Armor: <b>{0}</b>" },
            { "armor-tooltip-movement-speed", "Movement Speed: <b>{0}%</b>" },
            { "life-potion-tooltip-heal-value", "Recovers <b>{0}</b> Life on Use" },
            { "life-potion-tooltip-usages", "Maximum Usages: <b>{0}</b>" },

            { "singleplayer-character-creation-title", "New singleplayer mercenary" },
            { "character-creation-choose-class-title", "Choose Class" },
            { "character-creation-stats-title", "Starting Stats" },
            { "character-creation-class-description-title", "Class Description" },
            { "character-creation-character-name", "Character Name:" },

            { "character-name-validation-empty", "Please enter a name for your mercenary." },
            { "character-name-validation-too-long", "The name may not be longer than 20 characters." },
            { "character-name-validation-invalid-characters", "The name may only contain letters and spaces." },

            { "class-name-jock", "Jock" },
            { "class-name-duelist", "Duelist" },
            { "class-name-battlemage", "Battlemage" },
            { "class-name-zoomer", "Zoomer" },
            { "class-name-magician", "Magician" },
            { "class-name-cuck", "Cuck" },

            { "character-creation-stats-strength", "Strength:" },
            { "character-creation-stats-agility", "Agility:" },
            { "character-creation-stats-intelligence", "Intelligence:" },
            { "character-creation-stats-max-life", "Maximum Life:" },
            { "character-creation-stats-max-mana", "Maximum Mana:" },
            { "character-creation-stats-accuracy", "Accuracy:" },
            { "character-creation-stats-evasion", "Evasion Rating:" },

            { "class-description-jock", "Jock has a big ego. He used to bully cucks in school. Skipped every lecture, never skipped leg day. The Jock solves problems by hitting them very hard in melee, and his bulging health pool lets him shrug off whatever hits back." },
            { "class-description-duelist", "Part athlete, part show-off. The Duelist combines solid melee damage with sharp accuracy and nimble evasion, landing clean strikes while making opponents look foolish." },
            { "class-description-zoomer", "Attention span of a hummingbird, reflexes to match. The Zoomer is nearly impossible to pin down and rarely misses, dodging attacks with ease, as long as nothing actually connects." },
            { "class-description-cuck", "Used to be bullied by jocks in school. The Cuck slips away from danger, picks his moments with precision and has a respectable mana reserve built up from all that waiting." },
            { "class-description-magician", "Frail of body, vast of mind. The Magician commands the deepest mana pool of any class and can keep casting long after others run dry, but one good punch is a serious problem." },
            { "class-description-battlemage", "Why choose between a sword and a spell? The Battlemage wades into melee with sturdy health and hefty blows, backed by enough mana to make things explode when muscle isn't enough." },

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