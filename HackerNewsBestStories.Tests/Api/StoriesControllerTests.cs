using HackerNewsBestStories.Api.Controllers;
using HackerNewsBestStories.Application.Abstractions.Messaging;
using HackerNewsBestStories.Application.Features.Stories.Dtos;
using HackerNewsBestStories.Application.Features.Stories.Queries;
using HackerNewsBestStories.BuildingBlocks.Results;
using Microsoft.AspNetCore.Mvc;

namespace HackerNewsBestStories.Tests.Api;

public sealed class StoriesControllerTests
{
    [Fact]
    public async Task GetBestStories_Should_Return_Ok_When_Handler_Succeeds()
    {
        var expected = new[]
        {
            new BestStoryDto
            {
                Title = "Story 1",
                Uri = "https://story1",
                PostedBy = "alice",
                Time = DateTimeOffset.UtcNow,
                Score = 99,
                CommentCount = 10
            }
        };

        var handler = new FakeHandler(OperationResult<IReadOnlyCollection<BestStoryDto>>.Ok(expected));
        var controller = new StoriesController(handler);

        var result = await controller.GetBestStories(1, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        var payload = Assert.IsAssignableFrom<IReadOnlyCollection<BestStoryDto>>(ok.Value);
        Assert.Single(payload);
        Assert.Equal("Story 1", payload.First().Title);
    }

    [Fact]
    public async Task GetBestStories_Should_Return_BadRequest_When_Handler_Fails()
    {
        var handler = new FakeHandler(
            OperationResult<IReadOnlyCollection<BestStoryDto>>.Fail("Invalid request.", "n must be greater than zero"));

        var controller = new StoriesController(handler);

        var result = await controller.GetBestStories(0, CancellationToken.None);

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        var payload = Assert.IsType<OperationResult<IReadOnlyCollection<BestStoryDto>>>(badRequest.Value);
        Assert.False(payload.Success);
        Assert.Equal("Invalid request.", payload.Message);
    }

    private sealed class FakeHandler : IRequestHandler<GetBestStoriesQuery, OperationResult<IReadOnlyCollection<BestStoryDto>>>
    {
        private readonly OperationResult<IReadOnlyCollection<BestStoryDto>> _result;

        public FakeHandler(OperationResult<IReadOnlyCollection<BestStoryDto>> result)
        {
            _result = result;
        }

        public Task<OperationResult<IReadOnlyCollection<BestStoryDto>>> Handle(GetBestStoriesQuery request, CancellationToken cancellationToken)
            => Task.FromResult(_result);
    }
}
