namespace AdventOfCode2025.Tools;

public static class ArrayExtensions
{
    public static T[][] Copy<T>(this T[][] input)
    {
        return input.Select(x => x.ToArray()).ToArray();
    }
    
    
}