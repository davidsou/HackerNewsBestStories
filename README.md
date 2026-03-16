# HackerNewsBestStories

A RESTful ASP.NET Core API that returns the first **n** best stories from the Hacker News API, sorted by score in descending order.

The solution follows a lightweight Clean Architecture style inspired by the `MotoLocadora` project structure, with a stronger focus on:

- external API integration
- in-memory caching
- controlled concurrency
- performance
- code clarity

## Solution structure

```text
HackerNewsBestStories/
├─ HackerNewsBestStories.Api
├─ HackerNewsBestStories.Application
├─ HackerNewsBestStories.BuildingBlocks
├─ HackerNewsBestStories.Domain
├─ HackerNewsBestStories.Infrastructure
├─ HackerNewsBestStories.Infrastructure.Ioc
└─ HackerNewsBestStories.Tests
```

## Tech stack

- .NET 8
- ASP.NET Core Web API
- In-memory cache (`IMemoryCache`)
- `HttpClientFactory`
- Fixed-window rate limiting
- xUnit for unit tests

## Endpoint

### Get best stories

```http
GET /api/stories/best?n=10
```

### Sample response

```json
[
  {
    "title": "A uBlock Origin update was rejected from the Chrome Web Store",
    "uri": "https://github.com/uBlockOrigin/uBlock-issues/issues/745",
    "postedBy": "ismaildonmez",
    "time": "2019-10-12T13:43:01+00:00",
    "score": 1716,
    "commentCount": 572
  }
]
```

## How it works

1. The API fetches the list of best story IDs from Hacker News.
2. It takes the first `n` IDs returned by that endpoint.
3. It fetches each story detail.
4. It sorts the final result by `score` in descending order.
5. It returns the story data in the expected shape.

## Performance and API protection

To avoid overloading the Hacker News API, the solution uses:

- **in-memory caching** for the best story IDs
- **in-memory caching** for individual story details
- **controlled concurrency** with `SemaphoreSlim`
- **`HttpClientFactory`** for outbound HTTP calls
- **rate limiting** on the public API endpoint

## Assumptions

- `n` must be greater than `0` and less than or equal to `200`.
- If a single story cannot be retrieved, the request still succeeds and skips that story.
- Story URLs may be empty if Hacker News does not provide a `url` field.
- This solution does not use a database because the challenge only requires external API aggregation.

## Running locally

### Prerequisites

- .NET 8 SDK

### Run the API

```bash
dotnet restore
dotnet build
dotnet run --project HackerNewsBestStories.Api
```

By default, Swagger UI should be available locally once the API starts.

## Running with Docker

### Build and start

```bash
docker compose up --build
```

The API will be available at:

```text
http://localhost:8080
```

Swagger will be available at:

```text
http://localhost:8080/swagger
```

### Stop containers

```bash
docker compose down
```

## Running tests

```bash
dotnet test
```

The test project currently contains unit tests for:

- **Application**: query handler behavior
- **API**: controller action behavior
- **Domain**: core model/value object behavior

## Configuration

The main settings live in:

```text
HackerNewsBestStories.Api/appsettings.json
```

Example:

```json
{
  "HackerNews": {
    "BaseUrl": "https://hacker-news.firebaseio.com/v0/",
    "TimeoutSeconds": 10,
    "BestStoriesCacheMinutes": 5,
    "StoryCacheMinutes": 10
  }
}
```

## Future improvements

Given more time, the next improvements would be:

- Redis distributed cache for multi-instance deployments
- resilience policies with retry/backoff and circuit breaker
- structured logging with Serilog
- integration tests for the HTTP pipeline
- container health checks
- OpenTelemetry metrics and tracing
- CI pipeline for build, test, and image publishing

## Notes

This project intentionally keeps the architecture lightweight:

- no repository pattern, because there is no database
- CQRS is present in a minimal and explicit form
- the domain is intentionally small and focused

That keeps the implementation aligned with the scope of the challenge while still preserving a clean separation of responsibilities.
