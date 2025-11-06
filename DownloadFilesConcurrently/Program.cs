using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        await DownloadFilesConcurrently();
    }

    static async Task DownloadFilesConcurrently()
    {
        // Step 1: Define a list of URLs
        List<string> urls = new List<string>
        {
            "https://example-files.online-convert.com/image/jpeg/example_small.jpg",
            "https://example-files.online-convert.com/document/pdf/example.pdf",
            "https://jsonplaceholder.typicode.com/posts/1",
            "https://jsonplaceholder.typicode.com/posts/2"
        };

        using HttpClient httpClient = new HttpClient();

        Stopwatch stopwatch = Stopwatch.StartNew();

        // Step 2: Start download tasks
        List<Task> downloadTasks = new List<Task>();
        int index = 1;
        foreach (var url in urls)
        {
            string fileName = $"File_{index++}" + GetFileExtension(url);
            downloadTasks.Add(DownloadFileAsync(httpClient, url, fileName));
        }

        // Step 3: Wait for all downloads
        await Task.WhenAll(downloadTasks);

        // Step 4: Display total time
        stopwatch.Stop();
        Console.WriteLine($"\nAll downloads completed in {stopwatch.ElapsedMilliseconds} ms");
    }

    static async Task DownloadFileAsync(HttpClient client, string url, string fileName)
    {
        try
        {
            Console.WriteLine($"Starting download: {url}");
            var response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsByteArrayAsync();
            await File.WriteAllBytesAsync(fileName, content);

            Console.WriteLine($" Download complete: {fileName}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Error downloading {url}: {ex.Message}");
        }
    }

    static string GetFileExtension(string url)
    {
        if (url.EndsWith(".jpg")) return ".jpg";
        if (url.EndsWith(".pdf")) return ".pdf";
        if (url.EndsWith(".json")) return ".json";
        return ".dat";
    }
}