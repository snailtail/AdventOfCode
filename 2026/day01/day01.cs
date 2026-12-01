using System.Collections.Immutable;

int[] data = System.IO.File.ReadAllLines("testinput.txt").Select(int.Parse).ToArray();
var grouped = data.GroupBy(x => x).Select(g => new { Value = g.Key, Count = g.Count() }).ToList();
grouped.Sort((a, b) => a.Count.CompareTo(b.Count));
var part1Result = grouped.TakeLast(3).Select(x => x.Value).Aggregate(1, (a, b) => a * b);
var part2Result = grouped.Take(3).Select(x => x.Value).Aggregate(1, (a, b) => a * b);
Console.WriteLine($"Part 1: {part1Result}");
Console.WriteLine($"Part 2: {part2Result}");