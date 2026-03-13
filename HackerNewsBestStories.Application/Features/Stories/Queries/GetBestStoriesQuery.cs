using HackerNewsBestStories.Application.Abstractions.Messaging;
using HackerNewsBestStories.Application.Features.Stories.Dtos;
using HackerNewsBestStories.BuildingBlocks.Results;

namespace HackerNewsBestStories.Application.Features.Stories.Queries;

public sealed record GetBestStoriesQuery(int N)
    : IQuery<OperationResult<IReadOnlyCollection<BestStoryDto>>>;
