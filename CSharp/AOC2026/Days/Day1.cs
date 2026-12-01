using AOC2026;

namespace AOC2026.Days;

public class Day1
{
    private int[] _data = GetData().Select(d => int.Parse(d)).ToArray();

    public int PartOne()
    {
        int[] highest = _data
            .GroupBy(n => n)
            .Select(g => new { Value = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Select(x => x.Value)
            .Take(3)
            .ToArray();
        return highest[0] * highest[1] * highest[2];
    }

    public int PartTwo()
    {
        int[] lowest = _data
            .GroupBy(n => n)
            .Select(g => new { Value = g.Key, Count = g.Count() })
            .OrderBy(x => x.Count)
            .Select(x => x.Value)
            .Take(3)
            .ToArray();
        return lowest.Aggregate(1, (a, b) => a * b);
    }

    private static string[] GetData() => File.ReadAllLines("../../Data/2026/day1.txt");
}