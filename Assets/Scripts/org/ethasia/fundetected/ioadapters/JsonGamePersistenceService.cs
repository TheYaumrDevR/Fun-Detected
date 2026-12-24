using System;
using System.Collections.Generic;
using System.IO;

using Org.Ethasia.Fundetected.Interactors.Persistence;
using Org.Ethasia.Fundetected.Ioadapters.Technical;

namespace Org.Ethasia.Fundetected.Ioadapters
{
    public class JsonGamePersistenceService : IGamePersistenceService
    {
        private const string FILE_EXTENSION = ".json";
        private const string SAVE_DIRECTORY_NAME = "SaveGames";

        public void Save(GamePersistenceContext context)
        {
            if (string.IsNullOrEmpty(context.Player.Id))
            {
                throw new ArgumentException("Player persistence context needs a player with a unique id.");
            }

            TechnicalFactory technicalFactory = TechnicalFactory.GetInstance();

            IJsonSerializer jsonSerializer = technicalFactory.GetJsonSerializerInstance();
            string json = jsonSerializer.Serialize(context.Player, true);

            string directory = Path.Combine(technicalFactory.GetSaveLocationProviderInstance().GetBaseSaveDirectory(), SAVE_DIRECTORY_NAME);

            technicalFactory.GetFileStoreInstance().Save(directory, context.Player.Id + FILE_EXTENSION, json);
        }

        public List<GamePersistenceContext> LoadAll()
        {
            TechnicalFactory technicalFactory = TechnicalFactory.GetInstance();
            IJsonSerializer jsonSerializer = technicalFactory.GetJsonSerializerInstance();

            string directory = Path.Combine(technicalFactory.GetSaveLocationProviderInstance().GetBaseSaveDirectory(), SAVE_DIRECTORY_NAME);
            List<GamePersistenceContext> result = new List<GamePersistenceContext>();

            foreach (string json in technicalFactory.GetFileStoreInstance().LoadAll(directory, FILE_EXTENSION))
            {
                if (TryDeserializePlayer(jsonSerializer, json, out PlayerCharacterPersistenceContext player))
                {
                    result.Add(new GamePersistenceContext { Player = player });
                }
            }

            return result;
        }

        private static bool TryDeserializePlayer(IJsonSerializer jsonSerializer, string json, out PlayerCharacterPersistenceContext player)
        {
            player = default;

            if (string.IsNullOrWhiteSpace(json))
            {
                return false;
            }

            try
            {
                player = jsonSerializer.Deserialize<PlayerCharacterPersistenceContext>(json);
            }
            catch (ArgumentException)
            {
                return false;
            }

            return !string.IsNullOrEmpty(player.Id);
        }
    }
}