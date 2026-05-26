// ----------------------------------------------------------
// Author: Tim Harvey
// Created: 5/26/26
// 
// Summary: Filter pipeline to handle filters and apply them.
// ----------------------------------------------------------

using System.Text.RegularExpressions;

public class StringFilterPipeline
{
    private readonly IEnumerable<IStringFilter> _filters;

    public StringFilterPipeline (IEnumerable<IStringFilter> filters)
    {
        _filters = filters;
    }

    public string Filter(string input)
    {
        //Regex search string and apply filters in designated order.
        return Regex.Replace(input, @"\b\w+(?:'\w+)?\b", match =>
        {
            string word = match.Value;

            foreach (var filter in _filters)
            {
                if (filter.ShouldFilter(word))
                    return "";
            }

            return word;
        });
    }
}

