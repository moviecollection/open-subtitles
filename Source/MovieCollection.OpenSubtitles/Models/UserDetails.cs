namespace MovieCollection.OpenSubtitles.Models
{
    using Newtonsoft.Json;

    public class UserDetails : User
    {
        [JsonProperty("downloads_count")]
        public int DownloadsCount { get; set; }

        [JsonProperty("remaining_downloads")]
        public int RemainingDownloads { get; set; }

        [JsonProperty("username")]
        public string? Username { get; set; }
    }
}
