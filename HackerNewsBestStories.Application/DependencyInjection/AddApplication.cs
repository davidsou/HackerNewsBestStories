using HackerNewsBestStories.Application.Abstractions.Messaging;
using HackerNewsBestStories.Application.Features.Stories.Dtos;
using HackerNewsBestStories.Application.Features.Stories.Handlers;
using HackerNewsBestStories.Application.Features.Stories.Queries;
using HackerNewsBestStories.BuildingBlocks.Results;
using Microsoft.Extensions.DependencyInjection;

namespace HackerNewsBestStories.Application.DependencyInjection;

public static class ApplicationDependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<
            IRequestHandler<GetBestStoriesQuery, OperationResult<IReadOnlyCollection<BestStoryDto>>>,
            GetBestStoriesQueryHandler>();

        return services;
    }
}
