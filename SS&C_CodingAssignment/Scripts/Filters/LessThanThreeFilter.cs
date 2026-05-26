/// <summary>
/// Filter out words from a string that have less than 3 characters.
/// </summary>
/// <param name="input"></param>
/// <returns></returns>
public class LessThanThreeFilter : IStringFilter
{
    public bool ShouldFilter(string value)
    {
        return value.Length < 3;
    }
}

