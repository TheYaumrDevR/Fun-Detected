using System;
using System.Collections.Generic;

using Org.Ethasia.Fundetected.Core.Map;

namespace Org.Ethasia.Fundetected.Ioadapters.Technical
{
    public struct CharacterListEntry
    {
        public CharacterListEntry(string characterName, int level, CharacterClasses characterClass, string mapName)
        {
            CharacterName = characterName;
            Level = level;
            CharacterClass = characterClass;
            MapName = mapName;
        }

        public string CharacterName 
        { 
            get; 
            private set;
        }

        public int Level 
        { 
            get; 
            private set;
        }

        public CharacterClasses CharacterClass 
        { 
            get; 
            private set;
        }

        public string MapName 
        { 
            get; 
            private set;
        }
    }

    public interface ICharacterSelectionPanel
    {
        event Action<CharacterListEntry?> LoadClicked;
        event Action<CharacterListEntry?> DeleteClicked;
        event Action CancelClicked;

        void ShowCharacters(IReadOnlyList<CharacterListEntry> characters);
    }
}