using System.Text.RegularExpressions;

namespace AdventOfCode2025;

public sealed partial class Day05 : BaseDay
{
    private readonly (long Start, long End)[] _ranges;
    private readonly long[] _ids;

    [GeneratedRegex(@"^(\d+)-(\d+)$")]
    private partial Regex _rangeRegex();

    [GeneratedRegex(@"^\d+$")]
    private partial Regex _idRegex();
    
    public Day05()
    {
        (_ranges, _ids) = ParseInput(File.ReadAllLines(InputFilePath));
    }

    public ((long Start, long End)[] Ranges, long[] Ids) ParseInput(string[] inputLines)
    {
        var rangeRegex = _rangeRegex();
        var ranges = inputLines
            .Select(l => rangeRegex.Match(l))
            .TakeWhile(m => m.Success)
            .Select(m => (long.Parse(m.Groups[1].Value), long.Parse(m.Groups[2].Value)))
            .ToArray();
        
        var idRegex = _idRegex();
        var ids = inputLines
            .Reverse()
            .Select(l => idRegex.Match(l))
            .TakeWhile(m => m.Success)
            .Select(m => m.Value)
            .Select(long.Parse)
            .ToArray();
        
        return (ranges, ids);
    }
    
    public override async ValueTask<string> Solve_1()
    {
        return _ids
            .Count(id => _ranges.Any(range => range.Start <= id && id <= range.End))
            .ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var ranges = _ranges
            .OrderBy(range => range.Start)
            .ThenBy(range => range.End)
            .ToArray();

        var count = 0L;

        for (var i = 0; i < ranges.Length; i++)
        {
            var current = ranges[i];
            int j;
            
            for (j = 1; i + j < ranges.Length && ranges[i + j].Start <= current.End; j++)
            {
                var next = ranges[i + j];
                if (next.End < current.End) continue;
                current.End = Math.Max(current.End, next.End);
            }

            i += j - 1;
            
            count += current.End - current.Start + 1;
        }
        
        return count.ToString();
    }
}