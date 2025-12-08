namespace AdventOfCode2025;

public class Day08 : BaseDay
{
    public record struct Point3d(long X, long Y, long Z)
    {
        public double DistanceTo(Point3d other)
        {
            return Math.Sqrt(Math.Pow(X - other.X, 2) + Math.Pow(Y - other.Y, 2) + Math.Pow(Z - other.Z, 2));
        }
    }
    
    private readonly Point3d[] _input;
    private readonly int _pairCount = 1000;

    public Day08()
    {
        _input = ParseInput(File.ReadAllLines(InputFilePath));
    }

    public Point3d[] ParseInput(string[] lines)
    {
        return lines
            .Select(l => l.Split(',').Select(long.Parse).ToArray())
            .Select(s => new Point3d(s[0], s[1], s[2]))
            .ToArray();
    }
    
    public override async ValueTask<string> Solve_1()
    {
        var distances = _input
            .SelectMany(x => _input, (first, second) => (first, second, Distance: first.DistanceTo(second)))
            .Where(x => x.first != x.second)
            .DistinctBy(x => (x.first, x.second), new PointPairComparer())
            .OrderBy(x => x.Distance)
            .Take(_pairCount)
            .ToArray();

        List<HashSet<Point3d>> circuits = new();
        foreach (var (first, second, _) in distances)
        {
            var firstCircuit = circuits.FirstOrDefault(x => x.Contains(first));
            var secondCircuit = circuits.FirstOrDefault(x => x.Contains(second));

            if (firstCircuit is null && secondCircuit is null)
            {
                circuits.Add([first, second]);
            }
            else if (firstCircuit is null)
            {
                secondCircuit.Add(first);
            }
            else if (secondCircuit is null)
            {
                firstCircuit.Add(second);
            }
            else if (firstCircuit != secondCircuit)
            {
                firstCircuit.UnionWith(secondCircuit);
                circuits.Remove(secondCircuit);
            }
        }

        return circuits
            .Select(c => c.LongCount())
            .OrderByDescending(c => c)
            .Take(3)
            .Aggregate((a, b) => a * b)
            .ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var distances = _input
            .SelectMany(x => _input, (first, second) => (first, second, Distance: first.DistanceTo(second)))
            .Where(x => x.first != x.second)
            .DistinctBy(x => (x.first, x.second), new PointPairComparer())
            .OrderBy(x => x.Distance)
            .ToArray();
        
        List<HashSet<Point3d>> circuits = new();
        var lastDistance = 0L;
        
        foreach (var (first, second, _) in distances)
        {
            var firstCircuit = circuits.FirstOrDefault(x => x.Contains(first));
            var secondCircuit = circuits.FirstOrDefault(x => x.Contains(second));

            if (firstCircuit is null || secondCircuit is null || firstCircuit != secondCircuit)
            {
                lastDistance = first.X * second.X;
            }
            
            if (firstCircuit is null && secondCircuit is null)
            {
                circuits.Add([first, second]);
            }
            else if (firstCircuit is null)
            {
                secondCircuit.Add(first);
            }
            else if (secondCircuit is null)
            {
                firstCircuit.Add(second);
            }
            else if (firstCircuit != secondCircuit)
            {
                firstCircuit.UnionWith(secondCircuit);
                circuits.Remove(secondCircuit);
            }
        }
        
        return lastDistance.ToString();
    }

    private sealed class PointPairComparer : IEqualityComparer<(Point3d, Point3d)>
    {
        public bool Equals((Point3d, Point3d) x, (Point3d, Point3d) y)
        {
            return x.Item1.Equals(y.Item1) && x.Item2.Equals(y.Item2)
                   || x.Item1.Equals(y.Item2) && x.Item2.Equals(y.Item1);
        }

        public int GetHashCode((Point3d, Point3d) obj)
        {
            var hash = obj.Item1.GetHashCode() ^ obj.Item2.GetHashCode();
            return hash;
        }
    }
}