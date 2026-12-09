using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace darts
{
    public class DartsPlayer
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("birth_date")]
        public string BirthDate { get; set; } = string.Empty;

        [JsonPropertyName("world_ch_won")]
        public int WorldChWon { get; set; }

        [JsonPropertyName("profile_url")]
        public string ProfileUrl { get; set; } = string.Empty;

        [JsonPropertyName("image_url")]
        public string ImageUrl { get; set; } = string.Empty;
    }
}