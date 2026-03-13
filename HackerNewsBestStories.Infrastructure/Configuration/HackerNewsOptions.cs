namespace HackerNewsBestStories.Infrastructure.Configuration;

public sealed class HackerNewsOptions
{
    public const string SectionName = "HackerNews";

    public string BaseUrl { get; set; } = "https://hacker-news.firebaseio.com/v0/";
    public int TimeoutSeconds { get; set; } = 10;
    public int BestStoriesCacheMinutes { get; set; } = 5;
    public int StoryCacheMinutes { get; set; } = 10;
}
