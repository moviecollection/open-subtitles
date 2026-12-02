using Newtonsoft.Json;

namespace MovieCollection.OpenSubtitles.Models
{
    public class PagedResponse<T> : ListResponse<T>
    {
        [JsonProperty("total_pages")]
        public int TotalPages { get; set; }

        [JsonProperty("total_count")]
        public int TotalCount { get; set; }

        [JsonProperty("per_page")]
        public int PerPage { get; set; }

        [JsonProperty("page")]
        public int Page { get; set; }
    }
}
