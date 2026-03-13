using HackerNewsBestStories.Domain.Entities;
using HackerNewsBestStories.Infrastructure.Clients.Models;

namespace HackerNewsBestStories.Infrastructure.Mappers;

public static class StoryMapper
{
    public static Story? ToDomain(HackerNewsItemResponse? item)
    {
        if (item is null)
            return null;

        if (!string.Equals(item.Type, "story", StringComparison.OrdinalIgnoreCase))
            return null;

        return new Story(
            item.Id,
            item.Title ?? string.Empty,
            item.Url ?? string.Empty,
            item.By ?? string.Empty,
            DateTimeOffset.FromUnixTimeSeconds(item.Time),
            item.Score ?? 0,
            item.Descendants ?? 0);
    }
}