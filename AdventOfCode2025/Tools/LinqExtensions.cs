namespace AdventOfCode2025.Tools;

public static class LinqExtensions
{
    public static IEnumerable<T> Tap<T>(this IEnumerable<T> enumerable, Action<T> action)
    {
        foreach (var item in enumerable)
        {
            action(item);
            yield return item;
        }
    }
    
    public static IEnumerable<T> WrapInEnumerable<T>(this T item)
    {
        yield return item;
    }
}