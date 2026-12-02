namespace MovieCollection.OpenSubtitles.Models
{
    using System;
    using Newtonsoft.Json;

    public class Download : Response
    {
        [JsonProperty("link")]
        public Uri? Link { get; set; }

        [JsonProperty("file_name")]
        public string? FileName { get; set; }

        [JsonProperty("requests")]
        public int Requests { get; set; }

        [JsonProperty("remaining")]
        public int Remaining { get; set; }

        [JsonProperty("reset_time")]
        public string? ResetTime { get; set; }

        [JsonProperty("reset_time_utc")]
        public DateTimeOffset? ResetTimeUtc { get; set; }
    }
}
