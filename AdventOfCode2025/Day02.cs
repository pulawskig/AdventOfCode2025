using System.Text.RegularExpressions;

namespace AdventOfCode2025;

public partial class Day02 : BaseDay
{
    private readonly (long, long)[] _input;

    [GeneratedRegex(@"(\d+)-(\d+)")]
    private static partial Regex RangeRegex();

    [GeneratedRegex(@"^(\d+)\1$")]
    private static partial Regex SequenceRegexPart1();

    [GeneratedRegex(@"^(\d+)\1+$")]
    private static partial Regex SequenceRegexPart2();

    public Day02()
    {
        _input = RangeRegex()
            .Matches(File.ReadAllText(InputFilePath))
            .Select(match => (long.Parse(match.Groups[1].ValueSpan), long.Parse(match.Groups[2].ValueSpan)))
            .ToArray();;
    }
    
    public override async ValueTask<string> Solve_1()
    {
        return Solve(SequenceRegexPart1()).ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        return Solve(SequenceRegexPart2()).ToString();
    }

    private long Solve(Regex regex)
    {
        var sum = 0L;

        foreach (var range in _input)
        {
            for (var i = range.Item1; i <= range.Item2 + 1; i++)
            {
                if (regex.IsMatch(i.ToString())) sum += i;
            }
        }

        return sum;
    }
}