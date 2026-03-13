using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HackerNewsBestStories.Application.Features.Stories.Validators;

public static class GetBestStoriesQueryValidator
{
    public static string[] Validate(int n)
    {
        var errors = new List<string>();

        if (n <= 0)
            errors.Add("The parameter must not be lower or equal zero.");

        if (n > 200)
            errors.Add(" The parameter must not be higher than 200.");

        return errors.ToArray();
    }
}
