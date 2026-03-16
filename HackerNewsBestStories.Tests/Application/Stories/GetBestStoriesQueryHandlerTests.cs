using HackerNewsBestStories.Application.Abstractions.Caching;
using HackerNewsBestStories.Application.Abstractions.ExternalServices;
using HackerNewsBestStories.Application.Features.Stories.Handlers;
using HackerNewsBestStories.Application.Features.Stories.Queries;
using HackerNewsBestStories.Domain.Entities;
using Microsoft.Extensions.Logging.Abstractions;

namespace HackerNewsBestStories.Tests.Application.Stories;

public sealed class GetBestStoriesQueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_Return_Failure_When_Request_Is_Invalid()
    {
        var handler = new GetBestStoriesQueryHandler(
            new FakeHackerNewsClient(),
            new FakeStoryCacheService(),
            NullLogger<GetBestStoriesQueryHandler>.Instance);

        var result = await handler.Handle(new GetBestStoriesQuery(0), CancellationToken.None);

        Assert.False(result.Success);
        Assert.NotEmpty(result.Errors);
        Assert.Equal("Requisição inválida.", result.Message);
    }

    [Fact]
    public async Task Handle_Should_Use_Client_When_Ids_Are_Not_Cached_And_Order_By_Score_Descending()
    {
        var client = new FakeHackerNewsClient
        {
            BestStoryIds = new[] { 1, 2, 3 }
        };

        client.Stories[1] = new Story(1, "Story 1", "https://story1", "alice", DateTimeOffset.UtcNow, 10, 2);
        client.Stories[2] = new Story(2, "Story 2", "https://story2", "bob", DateTimeOffset.UtcNow, 50, 4);
        client.Stories[3] = new Story(3, "Story 3", "https://story3", "charlie", DateTimeOffset.UtcNow, 30, 1);

        var cache = new FakeStoryCacheService();

        var handler = new GetBestStoriesQueryHandler(
            client,
            cache,
            NullLogger<GetBestStoriesQueryHandler>.Instance);

        var result = await handler.Handle(new GetBestStoriesQuery(3), CancellationToken.None);

        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal(1, client.GetBestStoryIdsCallCount);
        Assert.Equal(3, client.GetStoryByIdCallCount);
        Assert.NotNull(cache.CachedBestStoryIds);

        var stories = result.Data!.ToArray();
        Assert.Equal(3, stories.Length);
        Assert.Equal(new[] { 50, 30, 10 }, stories.Select(x => x.Score).ToArray());
        Assert.Equal("Story 2", stories[0].Title);
    }

    [Fact]
    public async Task Handle_Should_Use_Cache_When_Available_And_Avoid_Client_Calls_For_Stories()
    {
        var client = new FakeHackerNewsClient
        {
            BestStoryIds = new[] { 1, 2 }
        };

        var cache = new FakeStoryCacheService
        {
            CachedBestStoryIds = new[] { 1, 2 }
        };

        cache.Stories[1] = new Story(1, "Cached 1", "https://cached1", "alice", DateTimeOffset.UtcNow, 5, 1);
        cache.Stories[2] = new Story(2, "Cached 2", "https://cached2", "bob", DateTimeOffset.UtcNow, 20, 3);

        var handler = new GetBestStoriesQueryHandler(
            client,
            cache,
            NullLogger<GetBestStoriesQueryHandler>.Instance);

        var result = await handler.Handle(new GetBestStoriesQuery(2), CancellationToken.None);

        Assert.True(result.Success);
        Assert.Equal(0, client.GetBestStoryIdsCallCount);
        Assert.Equal(0, client.GetStoryByIdCallCount);

        var stories = result.Data!.ToArray();
        Assert.Equal(new[] { 20, 5 }, stories.Select(x => x.Score).ToArray());
        Assert.Equal("Cached 2", stories[0].Title);
    }

    private sealed class FakeHackerNewsClient : IHackerNewsClient
    {
        public IReadOnlyCollection<int> BestStoryIds { get; set; } = Array.Empty<int>();
        public Dictionary<int, Story?> Stories { get; } = new();
        public int GetBestStoryIdsCallCount { get; private set; }
        public int GetStoryByIdCallCount { get; private set; }

        public Task<IReadOnlyCollection<int>> GetBestStoryIdsAsync(CancellationToken cancellationToken)
        {
            GetBestStoryIdsCallCount++;
            return Task.FromResult(BestStoryIds);
        }

        public Task<Story?> GetStoryByIdAsync(int id, CancellationToken cancellationToken)
        {
            GetStoryByIdCallCount++;
            Stories.TryGetValue(id, out var story);
            return Task.FromResult(story);
        }
    }

    private sealed class FakeStoryCacheService : IStoryCacheService
    {
        public IReadOnlyCollection<int>? CachedBestStoryIds { get; set; }
        public Dictionary<int, Story> Stories { get; } = new();

        public Task<IReadOnlyCollection<int>?> GetBestStoryIdsAsync(CancellationToken cancellationToken)
            => Task.FromResult(CachedBestStoryIds);

        public Task SetBestStoryIdsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken)
        {
            CachedBestStoryIds = ids;
            return Task.CompletedTask;
        }

        public Task<Story?> GetStoryAsync(int id, CancellationToken cancellationToken)
        {
            Stories.TryGetValue(id, out var story);
            return Task.FromResult<Story?>(story);
        }

        public Task SetStoryAsync(Story story, CancellationToken cancellationToken)
        {
            Stories[story.Id] = story;
            return Task.CompletedTask;
        }
    }
}
