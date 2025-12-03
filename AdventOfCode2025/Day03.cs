namespace AdventOfCode2025;

public class Day03 : BaseDay
{
    private readonly int[][] _input;
    private long?[][] _memoiy;
    
    public Day03()
    {
        _input = File.ReadAllLines(InputFilePath)
            .Select(line => line.Select(c => c - '0').ToArray())
            .ToArray();
    }
    
    public override async ValueTask<string> Solve_1()
    {
        return FindJolts(2).ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        return FindJolts(12).ToString();
    }

    private void SetupMemoiy()
    {
        _memoiy = new long?[_input.Length][];
        var width = _input[0].Length;
        for (var i = 0; i < _memoiy.Length; i++)
        {
            _memoiy[i] = new long?[width];
        }
    }

    private long FindJolts(int length)
    {
        var sum = 0L;
        foreach (var bank in _input)
        {
            var nextIndex = 0;
            for (var i = length - 1; i >= 0; i--)
            {
                var found = bank
                    .Index()
                    .Skip(nextIndex)
                    .SkipLast(i)
                    .MaxBy(x => x.Item);

                nextIndex = found.Index + 1;
                sum += found.Item * (long) Math.Pow(10d, i);
            }
        }
        return sum;
    }
}