using System.Net;
using System.Text.RegularExpressions;

namespace AOC2026.Days;

public class Day6
{
    private string[] _data;
    private Dictionary<int, List<int>> _lights;

    public Day6()
    {
        _data = File.ReadAllLines("../../Data/2026/day6.txt");
        _lights = [];

        foreach (string d in _data)
        {
            int[] ids = Regex.Matches(d, @"\d+").Select(m => int.Parse(m.Value)).ToArray();
            
            if (_lights.ContainsKey(ids[0]))
            {
                foreach (int id in ids[1..])
                {
                    _lights[ids[0]].Add(id);
                }
            }
            else
            {
                _lights[ids[0]] = ids[1..].ToList();
            }

            foreach (int id in ids[1..])
            {
                if (_lights.ContainsKey(id))
                {
                    _lights[id].Add(ids[0]);
                }
                else
                {
                    _lights[id] = [ids[0]];
                }
            }
        }
    }

    public int PartOne()
    {
        Queue<int> lights = [];
        HashSet<int> visited = [];

        foreach (int light in _lights.Where(l => l.Value.Count == 2).Select(l => l.Key))
            lights.Enqueue(light);

        while (lights.Count > 1)
        {
            int next = lights.Dequeue();

            foreach (int n in _lights[next])
            {
                if (visited.Contains(n))
                    continue;
                lights.Enqueue(n);
                visited.Add(n);
            }
        }

        return lights.Dequeue();
    }

    public int PartTwo()
    {
        int dist1 = FindDistance(1, 2026);
        int dist2 = FindDistance(2, 2026);
        int dist3 = FindDistance(3, 2026);

        Console.WriteLine($"Distances: {dist1}, {dist2}, {dist3}");

        return 0;
    }

    private int FindDistance(int start, int end)
    {
        Queue<int> lights = [];
        HashSet<int> visited = [start];

        lights.Enqueue(start);

        for (int i = 0; i < 10000; ++i)
        {
            int count = lights.Count;

            while (count > 0)
            {
                int next = lights.Dequeue();

                if (next == end)
                    return i;

                foreach (int l in _lights[next])
                {
                    if (visited.Contains(l))
                        continue;
                    lights.Enqueue(l);
                    visited.Add(l);
                }

                count--;
            }
        }

        return -1;
    }
}