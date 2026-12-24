using System;
using System.Collections.Generic;

using Org.Ethasia.Fundetected.Core.Map;

namespace Org.Ethasia.Fundetected.Ioadapters.Technical
{
    public struct CharacterListEntry
    {
        public string Id
        {
            get;
            private set;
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

        public class Builder
        {
            private string id;
            private string characterName;
            private int level;
            private CharacterClasses characterClass;
            private string mapName;

            public Builder SetId(string value)
            {
                id = value;
                return this;
            }

            public Builder SetCharacterName(string value)
            {
                characterName = value;
                return this;
            }

            public Builder SetLevel(int value)
            {
                level = value;
                return this;
            }

            public Builder SetCharacterClass(CharacterClasses value)
            {
                characterClass = value;
                return this;
            }

            public Builder SetMapName(string value)
            {
                mapName = value;
                return this;
            }

            public CharacterListEntry Build()
            {
                return new CharacterListEntry
                {
                    Id = id,
                    CharacterName = characterName,
                    Level = level,
                    CharacterClass = characterClass,
                    MapName = mapName
                };
            }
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