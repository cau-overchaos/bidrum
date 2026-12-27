using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace BidrumStar.Songs
{
    public static class SongJsonParser
    {
        private static readonly JsonSerializerSettings Settings = new()
        {
            Converters = { new StringEnumConverter { AllowIntegerValues = false } },
        };

        /// <exception cref="JsonException">The JSON is malformed or doesn't match the song schema.</exception>
        public static SongData Parse(string json)
        {
            return JsonConvert.DeserializeObject<SongData>(json, Settings)
                ?? throw new JsonSerializationException("Song JSON is empty or null.");
        }
    }
}
