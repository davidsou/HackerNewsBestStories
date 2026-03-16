using HackerNewsBestStories.Domain.Entities;
using HackerNewsBestStories.Domain.ValueObjects;

namespace HackerNewsBestStories.Tests.Domain;

public sealed class StoryTests
{
    [Fact]
    public void Constructor_Should_Assign_All_Properties()
    {
        var time = new DateTimeOffset(2024, 1, 2, 3, 4, 5, TimeSpan.Zero);

        var story = new Story(
            123,
            "Example title",
            "https://example.com",
            "david",
            time,
            77,
            9);

        Assert.Equal(123, story.Id);
        Assert.Equal("Example title", story.Title);
        Assert.Equal("https://example.com", story.Uri);
        Assert.Equal("david", story.PostedBy);
        Assert.Equal(time, story.Time);
        Assert.Equal(77, story.Score);
        Assert.Equal(9, story.CommentCount);
    }

    [Fact]
    public void StoryScore_Should_Convert_Implicitly_From_And_To_Int()
    {
        StoryScore score = 42;
        int value = score;

        Assert.Equal(42, score.Value);
        Assert.Equal(42, value);
    }
}
