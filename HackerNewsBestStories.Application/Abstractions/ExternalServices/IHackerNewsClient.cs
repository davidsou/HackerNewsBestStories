using HackerNewsBestStories.Domain.Entities;

namespace HackerNewsBestStories.Application.Abstractions.ExternalServices;

public interface IHackerNewsClient
{
    Task<IReadOnlyCollection<int>> GetBestStoryIdsAsync(CancellationToken cancellationToken);
    Task<Story?> GetStoryByIdAsync(int id, CancellationToken cancellationToken);
}
