using HackerNewsBestStories.Domain.Entities;

namespace HackerNewsBestStories.Application.Abstractions.Caching;

public interface IStoryCacheService
{
    Task<IReadOnlyCollection<int>?> GetBestStoryIdsAsync(CancellationToken cancellationToken);
    Task SetBestStoryIdsAsync(IReadOnlyCollection<int> ids, CancellationToken cancellationToken);

    Task<Story?> GetStoryAsync(int id, CancellationToken cancellationToken);
    Task SetStoryAsync(Story story, CancellationToken cancellationToken);
}
