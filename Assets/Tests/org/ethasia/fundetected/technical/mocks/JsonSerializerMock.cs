using System;
using System.Collections.Generic;

using Org.Ethasia.Fundetected.Ioadapters.Technical;

namespace Org.Ethasia.Fundetected.Technical.Mocks
{
    public class JsonSerializerMock : IJsonSerializer
    {
        public Dictionary<string, object> ValuesByJson { get; } = new Dictionary<string, object>();
        public List<string> DeserializedJsons { get; } = new List<string>();

        public string Serialize<T>(T value, bool prettyPrint)
        {
            return string.Empty;
        }

        public T Deserialize<T>(string json)
        {
            DeserializedJsons.Add(json);

            if (ValuesByJson.TryGetValue(json, out object value))
            {
                return (T) value;
            }

            throw new ArgumentException("JSON parse error");
        }
    }
}