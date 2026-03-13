using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerNewsBestStories.BuildingBlocks.Constants;

public static class CacheKeys
{
    public const string BestStoriesIds = "hn:beststories:ids";
    public static string StoryById(int id) => $"hn:story:{id}";
}
