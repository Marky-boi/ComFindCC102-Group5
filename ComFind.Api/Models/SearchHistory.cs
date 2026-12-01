namespace ComFind.Api.Models;

public class SearchHistory
{
    public int Id { get; set; }

    public string Query { get; set; } = string.Empty;

    public string WebsiteTitle { get; set; } = string.Empty;

    public string WebsiteUrl { get; set; } = string.Empty;

    public DateTime SearchedAt { get; set; }
}
