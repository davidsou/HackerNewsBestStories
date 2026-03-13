using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerNewsBestStories.Domain.Entities;


public sealed class Story
{
    public int Id { get; private set; }
    public string Title { get; private set; }
    public string Uri { get; private set; }
    public string PostedBy { get; private set; }
    public DateTimeOffset Time { get; private set; }
    public int Score { get; private set; }
    public int CommentCount { get; private set; }

    public Story(
        int id,
        string title,
        string uri,
        string postedBy,
        DateTimeOffset time,
        int score,
        int commentCount)
    {
        Id = id;
        Title = title;
        Uri = uri;
        PostedBy = postedBy;
        Time = time;
        Score = score;
        CommentCount = commentCount;
    }
}
