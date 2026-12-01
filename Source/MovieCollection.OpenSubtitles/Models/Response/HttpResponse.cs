using System.Net;

namespace MovieCollection.OpenSubtitles.Models
{
    public class HttpResponse<T>
    {
        /// <summary>
        /// Gets the response content.
        /// </summary>
        public T? Response { get; internal set; }

        /// <summary>
        /// Gets a value that indicates if the HTTP response was successful.
        /// </summary>
        public bool IsSuccessStatusCode { get; internal set; }

        /// <summary>
        /// Gets the status code of the HTTP response.
        /// </summary>
        public HttpStatusCode StatusCode { get; internal set; }
    }
}
