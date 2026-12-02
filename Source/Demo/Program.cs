using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using MovieCollection.OpenSubtitles;
using MovieCollection.OpenSubtitles.Models;

namespace Demo
{
    class Program
    {
        // HttpClient is intended to be instantiated once per application, rather than per-use.
        // See https://docs.microsoft.com/en-us/dotnet/api/system.net.http.httpclient
        private static readonly HttpClient _httpClient = new HttpClient();

        private static OpenSubtitlesOptions _options;
        private static OpenSubtitlesService _service;

        private static string _token;

        private static async Task Main(string[] args)
        {
            _options = new OpenSubtitlesOptions
            {
                ApiKey = "your-api-key",
                ProductInformation = new ProductHeaderValue("your-app-name", "your-app-version"),
            };

            _service = new OpenSubtitlesService(_httpClient, _options);

            await InitializeMenu();
        }

        private static async Task InitializeMenu()
        {
Start:
            Console.Clear();
            Console.WriteLine("Welcome to the 'Open Subtitles' demo.\n");

            if (!string.IsNullOrEmpty(_token))
            {
                Console.WriteLine($"Token: {_token}\n");
            }

            Console.WriteLine("1. Get Subtitle Formats");
            Console.WriteLine("2. Get User Info");
            Console.WriteLine("3. Get Subtitle Languages");
            Console.WriteLine("4. Login");
            Console.WriteLine("5. Logout");
            Console.WriteLine("6. Get Popular Featuers");
            Console.WriteLine("7. Get Latest Subtitles");
            Console.WriteLine("8. Get Most Downloaded Subtitles");
            Console.WriteLine("9. Get Subtitles By ImdbId");
            Console.WriteLine("10. Get Subtitles By Hash");
            Console.WriteLine("11. Get Subtitles By Name");
            Console.WriteLine("12. Get Subtitles By Name And Episode");
            Console.WriteLine("13. Search Features");
            Console.WriteLine("14. Guessit");
            Console.WriteLine("15. Download Subtitle");

            Console.Write("\nPlease select an option: ");
            int input = Convert.ToInt32(Console.ReadLine());

            Console.Clear();

            var task = input switch
            {
                1 => GetSubtitleFormats(),
                2 => GetUserInfo(),
                3 => GetSubtitleLanguages(),
                4 => Login(),
                5 => Logout(),
                6 => GetPopularFeatuers(),
                7 => GetLatestSubtitles(),
                8 => GetMostDownloadedSubtitles(),
                9 => GetSubtitlesByImdbId(),
                10 => GetSubtitlesByHash(),
                11 => GetSubtitlesByName(),
                12 => GetSubtitlesByNameAndEpisode(),
                13 => SearchFeatures(),
                14 => Guessit(),
                15 => DownloadSubtitle(),
                _ => null,
            };

            if (task != null)
            {
                await task;
            }

            Console.WriteLine("\nPress any key to go back to the menu...");
            Console.ReadKey();

            goto Start;
        }

        private static async Task GetSubtitleFormats()
        {
            var result = await _service.GetSubtitleFormatsAsync();

            Console.WriteLine($"IsSuccessStatusCode: {result.IsSuccessStatusCode}");
            Console.WriteLine($"StatusCode: {result.StatusCode}");

            if (!result.IsSuccessStatusCode || result.Response?.Data is null)
            {
                return;
            }

            foreach (var item in result.Response.Data.OutputFormats)
            {
                Console.WriteLine(item);
            }
        }

        private static async Task GetUserInfo()
        {
            if (string.IsNullOrEmpty(_token))
            {
                Console.WriteLine("Please login first.");
                return;
            }

            var result = await _service.GetUserInformationAsync(_token);

            Console.WriteLine($"AllowedTranslations: {result.Response.Data.AllowedTranslations}");
            Console.WriteLine($"AllowedDownloads: {result.Response.Data.AllowedDownloads}");
            Console.WriteLine($"Level: {result.Response.Data.Level}");
            Console.WriteLine($"UserId: {result.Response.Data.UserId}");
            Console.WriteLine($"ExtInstalled: {result.Response.Data.ExtInstalled}");
            Console.WriteLine($"Vip: {result.Response.Data.Vip}");
            Console.WriteLine($"DownloadsCount: {result.Response.Data.DownloadsCount}");
            Console.WriteLine($"RemainingDownloads: {result.Response.Data.RemainingDownloads}");
            Console.WriteLine($"Username: {result.Response.Data.Username}");
            Console.WriteLine();
        }

        private static async Task GetSubtitleLanguages()
        {
            var result = await _service.GetSubtitleLanguagesAsync();

            foreach (var item in result.Response.Data)
            {
                Console.WriteLine($"LanguageCode: {item.LanguageCode}");
                Console.WriteLine($"LanguageName: {item.LanguageName}");
                Console.WriteLine();
            }
        }

        private static async Task Login()
        {
            if (!string.IsNullOrEmpty(_token))
            {
                Console.WriteLine("Already logged in.");
                return;
            }

            Console.WriteLine("Please enter your username:");
            var username = Console.ReadLine();

            if (string.IsNullOrEmpty(username))
            {
                return;
            }

            Console.WriteLine("Please enter your password:");
            var password = Console.ReadLine();

            if (string.IsNullOrEmpty(password))
            {
                return;
            }

            Console.Clear();

            var login = new NewLogin
            {
                Username = username,
                Password = password,
            };

            var result = await _service.LoginAsync(login);

            Console.WriteLine($"Status: {result.Response.Status}");

            if (result.Response.Status == 200)
            {
                // Login was successful, save the token.
                _token = result.Response.Token;

                Console.WriteLine($"Token: {result.Response.Token}");
                Console.WriteLine($"AllowedDownloads: {result.Response.User.AllowedDownloads}");
                Console.WriteLine($"Level: {result.Response.User.Level}");
                Console.WriteLine($"UserId: {result.Response.User.UserId}");
                Console.WriteLine($"ExtInstalled: {result.Response.User.ExtInstalled}");
                Console.WriteLine($"Vip: {result.Response.User.Vip}");
            }
            else
            {
                // Login failed, show the error message.
                Console.WriteLine($"Message: {result.Response.Message}");
            }
        }

        private static async Task Logout()
        {
            if (string.IsNullOrEmpty(_token))
            {
                Console.WriteLine("Please login first.");
                return;
            }

            var logout = await _service.LogoutAsync(_token);

            Console.WriteLine($"Status: {logout.Response.Status}");
            Console.WriteLine($"Message: {logout.Response.Message}");

            _token = string.Empty;
        }

        private static async Task GetPopularFeatuers()
        {
            var result = await _service.GetPopularFeaturesAsync();

            foreach (var item in result.Response.Data)
            {
                Console.WriteLine($"Id: {item.Id}");
                Console.WriteLine($"Type: {item.Type}");

                Console.WriteLine($"Title: {item.Attributes.Title}");
                Console.WriteLine($"OriginalTitle: {item.Attributes.OriginalTitle}");
                Console.WriteLine($"ImdbId: {item.Attributes.ImdbId}");
                Console.WriteLine($"TmdbId: {item.Attributes.TmdbId}");
                Console.WriteLine($"FeatureId: {item.Attributes.FeatureId}");
                Console.WriteLine($"Year: {item.Attributes.Year}");
                Console.WriteLine($"Url: {item.Attributes.Url}");
                Console.WriteLine($"ImageUrl: {item.Attributes.ImageUrl}");

                Console.WriteLine();
            }
        }

        private static async Task GetLatestSubtitles()
        {
            var result = await _service.GetLatestSubtitlesAsync();

            foreach (var item in result.Response.Data)
            {
                Print(item);
            }
        }

        private static async Task GetMostDownloadedSubtitles()
        {
            var result = await _service.GetMostDownloadedSubtitlesAsync();

            foreach (var item in result.Response.Data)
            {
                Print(item);
            }
        }

        private static async Task GetSubtitlesByImdbId()
        {
            var search = new NewSubtitleSearch
            {
                ImdbId = 11204094,
                Languages = new[] { "en", "fa" },
            };

            var result = await _service.SearchSubtitlesAsync(search);

            foreach (var item in result.Response.Data)
            {
                Print(item);
            }
        }

        private static async Task GetSubtitlesByHash()
        {
            string filePath = "D:\\Iron.Man.2008.1080p.BluRay.6CH.x264.mkv";

            var search = new NewSubtitleSearch
            {
                Query = Path.GetFileName(filePath),
                MovieHash = "7f81042ca8139fbc",
                // MovieHash = OpenSubtitlesHasher.GetFileHash(filePath),
                Languages = ["en", "fa"],
            };

            var result = await _service.SearchSubtitlesAsync(search);

            foreach (var item in result.Response.Data)
            {
                Print(item);
            }
        }

        private static async Task GetSubtitlesByName()
        {
            var search = new NewSubtitleSearch
            {
                Query = "Iron Man",
                Year = 2008,
                Languages = ["en", "fa"],
            };

            var result = await _service.SearchSubtitlesAsync(search);

            foreach (var item in result.Response.Data)
            {
                Print(item);
            }
        }

        private static async Task GetSubtitlesByNameAndEpisode()
        {
            var search = new NewSubtitleSearch
            {
                Query = "Rick and Morty",
                SeasonNumber = 5,
                EpisodeNumber = 10,
                Languages = ["en", "fa"],
            };

            var result = await _service.SearchSubtitlesAsync(search);

            foreach (var item in result.Response.Data)
            {
                Print(item);
            }
        }

        public static async Task SearchFeatures()
        {
            var search = new NewFeatureSearch
            {
                Query = "Iron Man",
                Year = 2008,
            };

            var result = await _service.SearchFeaturesAsync(search);

            foreach (var item in result.Response.Data)
            {
                Console.WriteLine($"Id: {item.Id}");
                Console.WriteLine($"Type: {item.Type}");

                Console.WriteLine($"Title: {item.Attributes.Title}");
                Console.WriteLine($"OriginalTitle: {item.Attributes.OriginalTitle}");
                Console.WriteLine($"ImdbId: {item.Attributes.ImdbId}");
                Console.WriteLine($"TmdbId: {item.Attributes.TmdbId}");
                Console.WriteLine($"FeatureId: {item.Attributes.FeatureId}");
                Console.WriteLine($"Year: {item.Attributes.Year}");
                Console.WriteLine($"Url: {item.Attributes.Url}");

                Console.WriteLine();
            }
        }

        public static async Task Guessit()
        {
            string filePath = "D:\\Clarksons.Farm.S01E01.720p.WEB-DL.2CH.x265.HEVC.mkv";
            string fileName = Path.GetFileName(filePath);

            var result = await _service.GuessitAsync(fileName);

            Console.WriteLine($"Title: {result.Response.Title}");
            Console.WriteLine($"Year: {result.Response.Year}");
            Console.WriteLine($"Season: {result.Response.Season}");
            Console.WriteLine($"Episode: {result.Response.Episode}");
            Console.WriteLine($"Language: {result.Response.Language}");
            Console.WriteLine($"SubtitleLanguage: {result.Response.SubtitleLanguage}");
            Console.WriteLine($"ScreenSize: {result.Response.ScreenSize}");
            Console.WriteLine($"StreamingService: {result.Response.StreamingService}");
            Console.WriteLine($"Source: {result.Response.Source}");
            Console.WriteLine($"Other: {result.Response.Other}");
            Console.WriteLine($"AudioCodec: {result.Response.AudioCodec}");
            Console.WriteLine($"AudioChannels: {result.Response.AudioChannels}");
            Console.WriteLine($"VideoCodec: {result.Response.VideoCodec}");
            Console.WriteLine($"ReleaseGroup: {result.Response.ReleaseGroup}");
            Console.WriteLine($"Type: {result.Response.Type}");

            Console.WriteLine();
        }

        private static async Task DownloadSubtitle()
        {
            var download = new NewDownload
            {
                FileId = 3867953,
            };

            var result = await _service.GetSubtitleForDownloadAsync(download, _token);

            Console.WriteLine($"FileName: {result.Response.FileName}");
            Console.WriteLine($"Requests: {result.Response.Requests}");
            Console.WriteLine($"Remaining: {result.Response.Remaining}");
            Console.WriteLine($"Message: {result.Response.Message}");
            Console.WriteLine($"Link: {result.Response.Link}");

            var desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            var path = Path.Combine(desktop, result.Response.FileName);

            try
            {
                Console.WriteLine();
                Console.WriteLine($"Downloading to: {path}");

                var webClient = new WebClient();
                await webClient.DownloadFileTaskAsync(result.Response.Link, path);

                Console.WriteLine("Download was successful.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Download file error: {ex.Message}");
            }
        }

        private static void Print(AttributeResult<Subtitle> item)
        {
            Console.WriteLine($"SubtitleId: {item.Attributes.SubtitleId}");
            Console.WriteLine($"Language: {item.Attributes.Language}");
            Console.WriteLine($"DownloadCount: {item.Attributes.DownloadCount}");
            Console.WriteLine($"NewDownloadCount: {item.Attributes.NewDownloadCount}");
            Console.WriteLine($"Release: {item.Attributes.Release}");
            Console.WriteLine($"HearingImpaired: {item.Attributes.HearingImpaired}");

            Console.WriteLine();

            foreach (var file in item.Attributes.Files)
            {
                Console.WriteLine($"FileId: {file.FileId}");
                Console.WriteLine($"FileName: {file.FileName}");
                Console.WriteLine($"CD Number: {file.CdNumber}");
                Console.WriteLine();
            }

            Console.WriteLine("********************\n");
        }
    }
}
