var days = args.Length > 0 ? args.Select(int.Parse).ToList() : Enumerable.Range(1, 12).ToList();

foreach (var day in days)
{
    var input = File.ReadAllText($"Day{day:00}/input.txt");

    object result = day switch
    {
        1 => ("Part 1: " + Day01.PartOne(input),"Part 2:" + Day01.PartTwo(input)),
        // 2 => Day02.Solve(input),
        // 3 => Day03.Solve(input),
        // 4 => Day04.Solve(input),
        // 5 => Day05.Solve(input),
        // 6 => Day06.Solve(input),
        // 7 => Day07.Solve(input),
        // 8 => Day08.Solve(input),
        // 9 => Day09.Solve(input),
        // 10 => Day10.Solve(input),
        // 11 => Day11.Solve(input),
        // 12 => Day12.Solve(input),
        _ => throw new ArgumentException($"Day {day} not implemented (yet)"),
    };

    Console.WriteLine($"Day {day}: {result}");
}
