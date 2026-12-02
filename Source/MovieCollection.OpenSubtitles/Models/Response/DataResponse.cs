using Newtonsoft.Json;

namespace MovieCollection.OpenSubtitles.Models
{
    public class DataResponse<T> : Response
    {
        [JsonProperty("data")]
        public T? Data { get; set; }
    }
}
