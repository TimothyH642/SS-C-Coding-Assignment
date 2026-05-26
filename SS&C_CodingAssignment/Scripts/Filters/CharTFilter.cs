/// <summary>
/// Filter out words with upper and lower case 't'.
/// </summary>
/// <param name="input"></param>
/// <returns></returns>
public class CharTFilter : IStringFilter
{
    public bool ShouldFilter(string value)
    {
        return value.IndexOf('t', StringComparison.OrdinalIgnoreCase) >= 0; 
    }
}
