using System.Text.RegularExpressions;

namespace AOC2018.Days;

public class Day3
{
    private int[][] _data = File.ReadAllLines("../../Data/2018/day3.txt")
        .Select(line => Regex.Matches(line, @"\d+").Select(match => int.Parse(match.Value)).ToArray())
        .ToArray();
    private int[,] _grid = new int[1000, 1000];
}