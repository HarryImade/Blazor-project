using System.Text.Json.Serialization;

namespace Gamehub.Models
{
    public class Game
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; } = "";

        [JsonPropertyName("thumbnail")]
        public string Thumbnail { get; set; } = "";

        [JsonPropertyName("short_description")]
        public string ShortDescription { get; set; } = "";

        [JsonPropertyName("description")]
        public string Description { get; set; } = "";

        [JsonPropertyName("game_url")]
        public string GameUrl { get; set; } = "";

        [JsonPropertyName("genre")]
        public string Genre { get; set; } = "";

        [JsonPropertyName("platform")]
        public string Platform { get; set; } = "";

        [JsonPropertyName("publisher")]
        public string Publisher { get; set; } = "";

        [JsonPropertyName("developer")]
        public string Developer { get; set; } = "";

        [JsonPropertyName("release_date")]
        public string ReleaseDate { get; set; } = "";

        [JsonPropertyName("screenshots")]
        public List<GameScreenshot> Screenshots { get; set; } = new();

        public class GameScreenshot
        {
            [JsonPropertyName("id")]
            public int Id { get; set; }

            [JsonPropertyName("image")]
            public string Image { get; set; } = "";
        }
    }
}