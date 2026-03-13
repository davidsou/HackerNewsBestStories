using HackerNewsBestStories.Application.Abstractions.Caching;
using HackerNewsBestStories.Application.Abstractions.ExternalServices;
using HackerNewsBestStories.Infrastructure.Caching;
using HackerNewsBestStories.Infrastructure.Clients;
using HackerNewsBestStories.Infrastructure.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace HackerNewsBestStories.Infrastructure.Ioc.DependencyInjection;

public static class InfrastructureDependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<HackerNewsOptions>(
            configuration.GetSection(HackerNewsOptions.SectionName));

        services.AddMemoryCache();

        services.AddHttpClient<IHackerNewsClient, HackerNewsClient>((serviceProvider, client) =>
        {
            var options = serviceProvider
                .GetRequiredService<IOptions<HackerNewsOptions>>()
                .Value;

            client.BaseAddress = new Uri(options.BaseUrl);
            client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
        });

        services.AddScoped<IStoryCacheService, StoryCacheService>();

        return services;
    }
}