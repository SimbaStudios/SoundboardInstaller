using System;
using System.IO;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SoundboardInstaller
{
    public class GoogleDriveDownloader
    {
        public static async Task DownloadFile(string fileId, string destinationPath, Action<long, long> progressCallback = null)
        {
            string downloadUrl = $"https://drive.google.com/uc?export=download&id={fileId}";

            using (var handler = new HttpClientHandler { AllowAutoRedirect = true })
            using (var client = new HttpClient(handler))
            {
                client.Timeout = TimeSpan.FromMinutes(30);
                client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");

                var response = await client.GetAsync(downloadUrl, HttpCompletionOption.ResponseHeadersRead);

                var contentType = response.Content.Headers.ContentType?.MediaType;
                if (contentType == "text/html")
                {
                    string htmlContent = await response.Content.ReadAsStringAsync();

                    var match = Regex.Match(htmlContent, @"confirm=([^&]+)");
                    if (match.Success)
                    {
                        string confirmCode = match.Groups[1].Value;
                        downloadUrl = $"https://drive.google.com/uc?export=download&id={fileId}&confirm={confirmCode}";

                        response.Dispose();
                        response = await client.GetAsync(downloadUrl, HttpCompletionOption.ResponseHeadersRead);
                    }
                    else
                    {
                        downloadUrl = $"https://drive.google.com/uc?export=download&id={fileId}&confirm=t";
                        response.Dispose();
                        response = await client.GetAsync(downloadUrl, HttpCompletionOption.ResponseHeadersRead);
                    }
                }

                response.EnsureSuccessStatusCode();

                var totalBytes = response.Content.Headers.ContentLength ?? -1L;

                using (var contentStream = await response.Content.ReadAsStreamAsync())
                using (var fileStream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None, 8192, true))
                {
                    var buffer = new byte[8192];
                    long totalRead = 0;
                    int bytesRead;

                    while ((bytesRead = await contentStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
                    {
                        await fileStream.WriteAsync(buffer, 0, bytesRead);
                        totalRead += bytesRead;

                        progressCallback?.Invoke(totalRead, totalBytes);
                    }
                }
            }
        }
        public static string ExtractFileId(string url)
        {

            var match = Regex.Match(url, @"[?&]id=([^&]+)");
            if (match.Success)
                return match.Groups[1].Value;


            match = Regex.Match(url, @"/file/d/([^/]+)");
            if (match.Success)
                return match.Groups[1].Value;


            match = Regex.Match(url, @"open\?id=([^&]+)");
            if (match.Success)
                return match.Groups[1].Value;
            return url;
        }
    }
}
