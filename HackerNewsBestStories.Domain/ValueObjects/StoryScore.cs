using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerNewsBestStories.Domain.ValueObjects;

public readonly record struct StoryScore(int Value)
{
    public static implicit operator int(StoryScore score) => score.Value;
    public static implicit operator StoryScore(int value) => new(value);
}