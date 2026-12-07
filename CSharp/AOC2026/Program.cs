using AOC2026;
using AOC2026.Days;
using System.Diagnostics;

Stopwatch sw = new();

// Day 1
sw.Start();
Day1 day1 = new Day1();
int part1 = day1.PartOne();
int part2 = day1.PartTwo();
sw.Stop();
Console.WriteLine($"The solutions for day one:\nPart 1: {part1}\nPart 2: {part2}");
Console.WriteLine($"Time: {sw.ElapsedMilliseconds}");

// Day 2
sw.Restart();
Day2 day2 = new Day2();
part1 = day2.PartOne();
part2 = day2.PartTwo();
sw.Stop();
Console.WriteLine($"The solutions for day two:\nPart 1: {part1}\nPart 2: {part2}");
Console.WriteLine($"Time: {sw.ElapsedMilliseconds}");

// Day 3
sw.Restart();
Day3 day3 = new Day3();
part1 = day3.PartOne();
part2 = day3.PartTwo();
sw.Stop();
Console.WriteLine($"The solutions for day three:\nPart 1: {part1}\nPart 2: {part2}");
Console.WriteLine($"Time: {sw.ElapsedMilliseconds}");

// Day 4
sw.Restart();
Day4 day4 = new Day4();
part1 = day4.PartOne();
part2 = day4.PartTwo();
sw.Stop();
Console.WriteLine($"The solutions for day four:\nPart 1: {part1}\nPart 2: {part2}");
Console.WriteLine($"Time: {sw.ElapsedMilliseconds}");

// Day 5
sw.Restart();
Day5 day5 = new Day5();
part1 = day5.PartOne();
part2 = day5.PartTwo();
sw.Stop();
Console.WriteLine($"The solutions for day five:\nPart 1: {part1}\nPart 2: {part2}");
Console.WriteLine($"Time: {sw.ElapsedMilliseconds}");

// Day 6
sw.Restart();
Day6 day6 = new Day6();
part1 = day6.PartOne();
part2 = day6.PartTwo();
sw.Stop();
Console.WriteLine($"The solutions for day six:\nPart 1: {part1}\nPart 2: {part2}");
Console.WriteLine($"Time: {sw.ElapsedMilliseconds}");