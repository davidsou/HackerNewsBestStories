using HackerNewsBestStories.Application.Abstractions.Caching;
using HackerNewsBestStories.Application.Abstractions.ExternalServices;
using HackerNewsBestStories.Application.Abstractions.Messaging;
using HackerNewsBestStories.Application.Features.Stories.Dtos;
using HackerNewsBestStories.Application.Features.Stories.Queries;
using HackerNewsBestStories.Application.Features.Stories.Validators;
using HackerNewsBestStories.BuildingBlocks.Results;
using HackerNewsBestStories.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace HackerNewsBestStories.Application.Features.Stories.Handlers;

public sealed class GetBestStoriesQueryHandler
    : IRequestHandler<GetBestStoriesQuery, OperationResult<IReadOnlyCollection<BestStoryDto>>>
{
    private readonly IHackerNewsClient _hackerNewsClient;
    private readonly IStoryCacheService _storyCacheService;
    private readonly ILogger<GetBestStoriesQueryHandler> _logger;

    public GetBestStoriesQueryHandler(
        IHackerNewsClient hackerNewsClient,
        IStoryCacheService storyCacheService,
        ILogger<GetBestStoriesQueryHandler> logger)
    {
        _hackerNewsClient = hackerNewsClient;
        _storyCacheService = storyCacheService;
        _logger = logger;
    }

    public async Task<OperationResult<IReadOnlyCollection<BestStoryDto>>> Handle(
        GetBestStoriesQuery request,
        CancellationToken cancellationToken)
    {
        var validationErrors = GetBestStoriesQueryValidator.Validate(request.N);
        if (validationErrors.Length > 0)
            return OperationResult<IReadOnlyCollection<BestStoryDto>>
                .Fail("Requisição inválida.", validationErrors);

        var bestIds = await _storyCacheService.GetBestStoryIdsAsync(cancellationToken);
        if (bestIds is null || bestIds.Count == 0)
        {
            bestIds = await _hackerNewsClient.GetBestStoryIdsAsync(cancellationToken);
            await _storyCacheService.SetBestStoryIdsAsync(bestIds, cancellationToken);
        }

        var selectedIds = bestIds.Take(request.N).ToArray();

        var semaphore = new SemaphoreSlim(8, 8);

        var tasks = selectedIds.Select(async id =>
        {
            await semaphore.WaitAsync(cancellationToken);
            try
            {
                var cachedStory = await _storyCacheService.GetStoryAsync(id, cancellationToken);
                if (cachedStory is not null)
                    return cachedStory;

                var story = await _hackerNewsClient.GetStoryByIdAsync(id, cancellationToken);
                if (story is not null)
                    await _storyCacheService.SetStoryAsync(story, cancellationToken);

                return story;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Falha ao buscar story {StoryId}", id);
                return null;
            }
            finally
            {
                semaphore.Release();
            }
        });

        var stories = (await Task.WhenAll(tasks))
            .Where(x => x is not null)
            .Cast<Story>()
            .OrderByDescending(x => x.Score)
            .Select(x => new BestStoryDto
            {
                Title = x.Title,
                Uri = x.Uri,
                PostedBy = x.PostedBy,
                Time = x.Time,
                Score = x.Score,
                CommentCount = x.CommentCount
            })
            .ToArray();

        return OperationResult<IReadOnlyCollection<BestStoryDto>>.Ok(stories);
    }
}
