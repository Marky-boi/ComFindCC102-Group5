using ComFind.Api.Data;
using ComFind.Api.Models;
using ComFind.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Database connection
builder.Services.AddDbContext<ComFindDbContext>(options =>
    options.UseSqlite("Data Source=../Database/comfind.db"));

// HTTP clients
builder.Services.AddHttpClient<CrawlerService>();

builder.Services.AddHttpClient<SearXNGService>(client =>
{
    client.BaseAddress = new Uri("http://localhost:8080/");
});

// Hardware filter service
builder.Services.AddScoped<HardwareFilterService>();

var app = builder.Build();

// Serve frontend files
app.UseDefaultFiles();
app.UseStaticFiles();

// HOME
app.MapGet("/", async (HttpContext context) =>
{
    await context.Response.SendFileAsync(
        Path.Combine(app.Environment.WebRootPath!, "index.html"));
});

// GET ALL WEBSITES
app.MapGet("/api/websites", async (ComFindDbContext db) =>
{
    var websites = await db.Websites.ToListAsync();
    return Results.Ok(websites);
});

// ADD WEBSITE
app.MapPost("/api/websites", async (
    Website website,
    ComFindDbContext db) =>
{
    db.Websites.Add(website);
    await db.SaveChangesAsync();

    return Results.Created($"/api/websites/{website.Id}", website);
});

// CRAWL WEBSITE
app.MapPost("/api/websites/{id}/crawl", async (
    int id,
    ComFindDbContext db,
    CrawlerService crawler) =>
{
    var website = await db.Websites.FindAsync(id);

    if (website is null)
        return Results.NotFound();

    await crawler.CrawlWebsiteAsync(website);

    return Results.Ok(new
    {
        message = "Crawl completed",
        websiteId = website.Id,
        website = website.Name
    });
});

// GET ALL WEBPAGES
app.MapGet("/api/webpages", async (ComFindDbContext db) =>
{
    var pages = await db.WebPages.ToListAsync();
    return Results.Ok(pages);
});

// DELETE WEBSITE
app.MapDelete("/api/websites/{id}", async (
    int id,
    ComFindDbContext db) =>
{
    var website = await db.Websites.FindAsync(id);

    if (website is null)
        return Results.NotFound();

    db.Websites.Remove(website);
    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        message = "Website deleted",
        websiteId = id
    });
});

// SEARCH USING SEARXNG + HARDWARE FILTER
app.MapGet("/api/search", async (
    string q,
    SearXNGService searXNG,
    HardwareFilterService hardwareFilter) =>
{
    if (string.IsNullOrWhiteSpace(q))
    {
        return Results.BadRequest(new
        {
            message = "Search query cannot be empty."
        });
    }

    if (!hardwareFilter.IsHardwareRelated(q))
    {
        return Results.BadRequest(new
        {
            message = "ComFind only supports computer hardware and peripheral searches."
        });
    }

    try
    {
        var searchResults = await searXNG.SearchAsync(q);

        return Results.Ok(new
        {
            query = q,
            results = searchResults
        });
    }
    catch (Exception ex)
    {
        Console.WriteLine($"SearXNG Search Error: {ex.Message}");

        return Results.Problem(
            title: "Unable to perform web search.",
            statusCode: 502
        );
    }
});

// SAVE VISITED WEBSITE TO SEARCH HISTORY
app.MapPost("/api/search/history", async (
    SearchHistory history,
    ComFindDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(history.Query) ||
        string.IsNullOrWhiteSpace(history.WebsiteUrl))
    {
        return Results.BadRequest(new
        {
            message = "Query and website URL are required."
        });
    }

    if (!Uri.TryCreate(history.WebsiteUrl, UriKind.Absolute, out var uri) ||
        (uri.Scheme != Uri.UriSchemeHttp &&
         uri.Scheme != Uri.UriSchemeHttps))
    {
        return Results.BadRequest(new
        {
            message = "Invalid website URL."
        });
    }

    var newHistory = new SearchHistory
    {
        Query = history.Query,
        WebsiteTitle = history.WebsiteTitle,
        WebsiteUrl = uri.ToString(),
        SearchedAt = DateTime.UtcNow
    };

    db.SearchHistories.Add(newHistory);
    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        message = "Website visit saved.",
        history = newHistory
    });
});

// GET SEARCH HISTORY - PHILIPPINE TIME SUPPORT
app.MapGet("/api/search/history", async (ComFindDbContext db) =>
{
    var history = await db.SearchHistories
        .OrderByDescending(search => search.SearchedAt)
        .ToListAsync();

    var response = history.Select(item => new
    {
        item.Id,
        item.Query,
        item.WebsiteTitle,
        item.WebsiteUrl,

        // Convert stored UTC time correctly
        SearchedAt = DateTime.SpecifyKind(
            item.SearchedAt,
            DateTimeKind.Utc
        )
    });

    return Results.Ok(response);
});

// DELETE ONE SEARCH HISTORY
app.MapDelete("/api/search/history/{id:int}", async (
    int id,
    ComFindDbContext db) =>
{
    var history = await db.SearchHistories.FindAsync(id);

    if (history is null)
        return Results.NotFound(new
        {
            message = "History entry not found."
        });

    db.SearchHistories.Remove(history);
    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        message = "History entry deleted.",
        historyId = id
    });
});

// CLEAR ALL SEARCH HISTORY
app.MapDelete("/api/search/history", async (
    ComFindDbContext db) =>
{
    var history = await db.SearchHistories.ToListAsync();

    if (history.Count == 0)
    {
        return Results.Ok(new
        {
            message = "Search history is already empty."
        });
    }

    db.SearchHistories.RemoveRange(history);
    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        message = "All search history deleted.",
        deletedCount = history.Count
    });
});

// DELETE WEBPAGE
app.MapDelete("/api/webpages/{id}", async (
    int id,
    ComFindDbContext db) =>
{
    var page = await db.WebPages.FindAsync(id);

    if (page is null)
        return Results.NotFound();

    db.WebPages.Remove(page);
    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        message = "WebPage deleted",
        pageId = id
    });
});

app.Run();
