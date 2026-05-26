/// <summary>
/// Filters out words from a string that contain a vowel in the middle 1-2 letters.
/// </summary>
/// <param name="input"></param>
/// <returns></returns>
public class MiddleVowelFilter : IStringFilter
{
    private const string vowels = "aeiouAEIOU";
    public bool ShouldFilter(string value)
    {
        foreach (char c in GetMiddleLetters(value))
        {
            if (vowels.Contains(c))
            {
                return true;
            }
        }
        
        return false;
    }

    /// <summary>
    /// Efficient splitting of a word to get the 1-2 middle characters from a word.
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    private ReadOnlySpan<char> GetMiddleLetters(string value)
    {
        if (string.IsNullOrEmpty(value))
            return ReadOnlySpan<char>.Empty;

        int length = value.Length;
        int mid = length / 2;

        return (length % 2 == 0) ? value.AsSpan(mid - 1, 2) : value.AsSpan(mid, 1);
    }
}

