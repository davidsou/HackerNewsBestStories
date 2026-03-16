FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY HackerNewsBestStories.sln ./
COPY HackerNewsBestStories.Api/HackerNewsBestStories.Api.csproj HackerNewsBestStories.Api/
COPY HackerNewsBestStories.Application/HackerNewsBestStories.Application.csproj HackerNewsBestStories.Application/
COPY HackerNewsBestStories.BuildingBlocks/HackerNewsBestStories.BuildingBlocks.csproj HackerNewsBestStories.BuildingBlocks/
COPY HackerNewsBestStories.Domain/HackerNewsBestStories.Domain.csproj HackerNewsBestStories.Domain/
COPY HackerNewsBestStories.Infrastructure/HackerNewsBestStories.Infrastructure.csproj HackerNewsBestStories.Infrastructure/
COPY HackerNewsBestStories.Infrastructure.Ioc/HackerNewsBestStories.Infrastructure.Ioc.csproj HackerNewsBestStories.Infrastructure.Ioc/

RUN dotnet restore HackerNewsBestStories.sln

COPY . .
RUN dotnet publish HackerNewsBestStories.Api/HackerNewsBestStories.Api.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "HackerNewsBestStories.Api.dll"]
