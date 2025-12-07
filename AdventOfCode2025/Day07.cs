namespace AdventOfCode2025;

public class Day07 : BaseDay
{
    private readonly (char Character, long Beams)[][] _input;

    public Day07()
    {
        _input = ParseInput(File.ReadAllLines(InputFilePath));
    }
    
    public (char Character, long Beams)[][] ParseInput(string[] lines)
    {
        return lines
            .Select(line => line.Select(c => (c, c == 'S' ? 1L : 0L)).ToArray())
            .ToArray();
    }

    public override async ValueTask<string> Solve_1()
    {
        var input = _input.Copy();
        var splits = 0L;
        
        foreach (var line in input.SkipLast(1).Index())
        {
            foreach (var c in line.Item.Index().Where(c => c.Item.Beams > 0))
            {
                var below = input[line.Index + 1][c.Index];
                if (below.Character == '^')
                {
                    splits++;
                    input[line.Index + 1][c.Index - 1] = input[line.Index + 1][c.Index - 1] with { Beams = 1 };
                    input[line.Index + 1][c.Index + 1] = input[line.Index + 1][c.Index + 1] with { Beams = 1 };
                }
                else if (below.Character == '.')
                {
                    input[line.Index + 1][c.Index] = input[line.Index + 1][c.Index] with { Beams = 1 };
                }
            }
        }

        return splits.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var input = _input.Copy();
        
        foreach (var line in input.SkipLast(1).Index())
        {
            foreach (var current in line.Item.Index().Where(c => c.Item.Beams > 0))
            {
                var below = input[line.Index + 1][current.Index];
                if (below.Character == '^')
                {
                    var one = input[line.Index + 1][current.Index - 1];
                    var two = input[line.Index + 1][current.Index + 1];
                    input[line.Index + 1][current.Index - 1] = one with { Beams = one.Beams + current.Item.Beams };
                    input[line.Index + 1][current.Index + 1] = two with { Beams = two.Beams + current.Item.Beams };
                }
                else if (below.Character == '.')
                {
                    var next = input[line.Index + 1][current.Index];
                    input[line.Index + 1][current.Index] = next with { Beams = next.Beams + current.Item.Beams };
                }
            }
        }

        return input
            .Last()
            .Sum(c => c.Beams)
            .ToString();
    }
}