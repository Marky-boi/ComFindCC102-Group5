using System.Text.Json;

namespace ComFind.Api.Services;

public class SearXNGService
{
    private readonly HttpClient _httpClient;

    public SearXNGService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<SearchResult>> SearchAsync(string query)
    {
        var searchUrl =
            $"search?q={Uri.EscapeDataString(query)} computer memory&format=json";

        var response = await _httpClient.GetAsync(searchUrl);

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        using var document = JsonDocument.Parse(json);

        var results = new List<SearchResult>();

        if (!document.RootElement.TryGetProperty("results", out var items))
        {
            return results;
        }

        foreach (var item in items.EnumerateArray())
        {
            var result = new SearchResult
            {
                Title = item.TryGetProperty("title", out var title)
                    ? title.GetString() ?? ""
                    : "",

                Url = item.TryGetProperty("url", out var url)
                    ? url.GetString() ?? ""
                    : "",

                Snippet = item.TryGetProperty("content", out var content)
                    ? content.GetString() ?? ""
                    : ""
            };

            // Validate website URL
            if (!Uri.TryCreate(result.Url, UriKind.Absolute, out var websiteUri))
            {
                continue;
            }

            if (websiteUri.Scheme != Uri.UriSchemeHttp &&
                websiteUri.Scheme != Uri.UriSchemeHttps)
            {
                continue;
            }

            // Detect RAM truck results
            string titleText = result.Title.ToLowerInvariant();

            string text = $"{result.Title} {result.Url} {result.Snippet}"
                .ToLowerInvariant();

            bool isTruckResult =
                titleText.Contains("ram truck") ||
                titleText.Contains("dodge ram") ||
                titleText.Contains("ram 1500") ||
                titleText.Contains("ram 2500") ||
                titleText.Contains("ram 3500") ||
                text.Contains("pickup truck") ||
                text.Contains("vehicle dependability") ||
                text.Contains("light duty truck") ||
                text.Contains("j.d. power") ||
                text.Contains("jdpower");

            // Skip truck-related results
            if (isTruckResult)
            {
                continue;
            }

            results.Add(result);
        }

        return results;
    }
}

public class SearchResult
{
    public string Title { get; set; } = "";
    public string Url { get; set; } = "";
    public string Snippet { get; set; } = "";
}
