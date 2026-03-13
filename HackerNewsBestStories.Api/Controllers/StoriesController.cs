using HackerNewsBestStories.Application.Abstractions.Messaging;
using HackerNewsBestStories.Application.Features.Stories.Dtos;
using HackerNewsBestStories.Application.Features.Stories.Queries;
using HackerNewsBestStories.BuildingBlocks.Results;
using Microsoft.AspNetCore.Mvc;

namespace HackerNewsBestStories.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class StoriesController(
    IRequestHandler<GetBestStoriesQuery, OperationResult<IReadOnlyCollection<BestStoryDto>>> handler) : ControllerBase
{
    [HttpGet("best")]
    [ProducesResponseType(typeof(IReadOnlyCollection<BestStoryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetBestStories([FromQuery] int n, CancellationToken cancellationToken)
    {
        var result = await handler.Handle(new GetBestStoriesQuery(n), cancellationToken);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result.Data);
    }
}
