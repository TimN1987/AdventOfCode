namespace AOC2026.Days;

public class Day2
{
    private int[] _directions;

    public Day2()
    {
        _directions = GetData()
            .Select(c => ConvertWayPoint(c))
            .ToArray();
    }

    public int PartOne() => CalculateSteps(_directions);
    
    public int PartTwo()
    {
        int[] directions = _directions;

        Array.Sort(directions, (a, b) =>
        {
            if (a == b) return 0;
            if (a == 1) return -1;
            if (b == 1) return 1;
            return b.CompareTo(a);
        });

        return CalculateSteps(directions);
    }

    private int CalculateSteps(int[] directions)
    {
        int difference = directions[0] - 1;
        int steps = difference > 0 ? difference : 6 + difference;

        for (int i = 1; i < directions.Length; ++i)
        {
            difference = directions[i] - directions[i - 1];

            if (difference > 0)
            {
                steps += difference;
            }
            else
            {
                steps += 6 + difference;
            }
        }

        return steps;
    }

    private static string GetData() => File.ReadAllText("../../Data/2026/day2.txt");

    private int ConvertWayPoint(char c) => c switch
    {
        'r' => 1,
        'o' => 2,
        'y' => 3,
        'g' => 4,
        'b' => 5,
        'v' => 6,
        _ => 0
    };
}