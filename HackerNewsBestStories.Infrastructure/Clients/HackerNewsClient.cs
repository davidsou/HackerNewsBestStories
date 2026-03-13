using HackerNewsBestStories.Application.Abstractions.ExternalServices;
using HackerNewsBestStories.Domain.Entities;
using HackerNewsBestStories.Infrastructure.Clients.Models;
using HackerNewsBestStories.Infrastructure.Mappers;
using System.Text.Json;

namespace HackerNewsBestStories.Infrastructure.Clients;

public sealed class HackerNewsClient : IHackerNewsClient
{
    private readonly HttpClient _httpClient;

    public HackerNewsClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyCollection<int>> GetBestStoryIdsAsync(CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync("beststories.json", cancellationToken);
        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);

        var ids = await JsonSerializer.DeserializeAsync<List<int>>(stream, cancellationToken: cancellationToken);
        return ids ?? [];
    }

    public async Task<Story?> GetStoryByIdAsync(int id, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync($"item/{id}.json", cancellationToken);

        if (!response.IsSuccessStatusCode)
            return null;

        await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);

        var item = await JsonSerializer.DeserializeAsync<HackerNewsItemResponse>(stream, cancellationToken: cancellationToken);
        return StoryMapper.ToDomain(item);
    }
}
