using HackerNewsBestStories.Application.Abstractions.Caching;
using HackerNewsBestStories.BuildingBlocks.Constants;
using HackerNewsBestStories.Domain.Entities;
using HackerNewsBestStories.Infrastructure.Configuration;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace HackerNewsBestStories.Infrastructure.Caching;

public sealed class StoryCacheService : IStoryCacheService
{
    private readonly IMemoryCache _cache;
    private readonly HackerNewsOptions _options;

    public StoryCacheService(IMemoryCache cache, IOptions<HackerNewsOptions> options)
    {
        _cache = cache;
        _options = options.Value;
    }

    public Task<IReadOnlyCollection<int>?> GetBestStoryIdsAsync(CancellationToken cancellationToken)
    {
        _cache.TryGetValue(CacheKeys.BestStoriesIds, out IReadOnlyCollection<int>? ids);
        return Task.FromResult(ids);
    }

    public Task SetBestStoryIdsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken)
    {
        _cache.Set(
            CacheKeys.BestStoriesIds,
            ids,
            TimeSpan.FromMinutes(_options.BestStoriesCacheMinutes));

        return Task.CompletedTask;
    }

    public Task<Story?> GetStoryAsync(int id, CancellationToken cancellationToken)
    {
        _cache.TryGetValue(CacheKeys.StoryById(id), out Story? story);
        return Task.FromResult(story);
    }

    public Task SetStoryAsync(Story story, CancellationToken cancellationToken)
    {
        _cache.Set(
            CacheKeys.StoryById(story.Id),
            story,
            TimeSpan.FromMinutes(_options.StoryCacheMinutes));

        return Task.CompletedTask;
    }
}
