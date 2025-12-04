namespace AdventOfCode2025;

public sealed class Day04 : BaseDay
{
    private readonly bool[][] _input;
    
    public Day04()
    {
        _input = ParseInput(File.ReadAllLines(InputFilePath));
    }

    public bool[][] ParseInput(string[] inputLines)
    {
        return inputLines
            .Select(line => line.Select(c => c == '@').ToArray())
            .ToArray();
    }
    
    public override async ValueTask<string> Solve_1()
    {
        var count = 0;
        
        for (var i = 0; i < _input.Length; i++)
        {
            for (var j = 0; j < _input[i].Length; j++)
            {
                if (!_input[i][j])
                    continue;
                
                if (GetNeighbours(i, j).Count(n => _input[n.X][n.Y]) < 4)
                    count++;
            }
        }
        return count.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var count = 0;
        var queue = new Queue<(int X, int Y)>();

        for (var i = 0; i < _input.Length; i++)
        {
            for (var j = 0; j < _input[i].Length; j++)
            {
                if (_input[i][j])
                    queue.Enqueue((i, j));
            }
        }

        var input = _input;

        while (true)
        {
            var newQueue = new HashSet<(int X, int Y)>();
            var oldCount = count;
            var nextInput = input.Copy();

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                if (!input[current.X][current.Y]) continue;

                var filledNeighbours = GetNeighbours(current.X, current.Y)
                    .Where(n => input[n.X][n.Y])
                    .ToArray();

                if (filledNeighbours.Length < 4)
                {
                    count++;
                    newQueue.UnionWith(filledNeighbours);

                    nextInput[current.X][current.Y] = false;
                }
            }

            if (oldCount == count)
                break;

            queue = new Queue<(int X, int Y)>(newQueue);
            input = nextInput;
        }

        return count.ToString();
    }

    private IEnumerable<(int X, int Y)> GetNeighbours(int i, int j)
    {
        if (i > 0 && j > 0) yield return (i - 1, j - 1);
        if (i > 0) yield return (i - 1, j);
        if (j > 0) yield return (i, j - 1);
        if (i < _input.Length - 1 && j < _input[i].Length - 1) yield return (i + 1, j + 1);
        if (i < _input.Length - 1) yield return (i + 1, j);
        if (j < _input[i].Length - 1) yield return (i, j + 1);
        if (i > 0 && j < _input[i].Length - 1) yield return (i - 1, j + 1);
        if (i < _input.Length - 1 && j > 0) yield return (i + 1, j - 1);
    }
}