namespace AdventOfCode2025.Tools;

public static class PipeOperator
{
    extension<TSource, TResult>(TSource)
    {
        public static TResult operator >> (TSource source, Func<TSource, TResult> func) => func(source);
    }
}