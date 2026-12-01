var days = args.Length > 0 ? args.Select(int.Parse).ToList() : Enumerable.Range(1, 12).ToList();

foreach (var day in days)
{
    var input = File.ReadAllText($"Day{day:00}/input.txt");

    object result = day switch
    {
        1 => ("Part 1: " + Day01.PartOne(input),"Part 2:" + Day01.PartTwo(input)),
        // 2 => ("Part 1: " + Day02.PartOne(input),"Part 2:" + Day02.PartTwo(input)),
        // 3 => ("Part 1: " + Day03.PartOne(input),"Part 2:" + Day03.PartTwo(input)),
        // 4 => ("Part 1: " + Day04.PartOne(input),"Part 2:" + Day04.PartTwo(input)),
        // 5 => ("Part 1: " + Day05.PartOne(input),"Part 2:" + Day05.PartTwo(input)),
        // 6 => ("Part 1: " + Day06.PartOne(input),"Part 2:" + Day06.PartTwo(input)),
        // 7 => ("Part 1: " + Day07.PartOne(input),"Part 2:" + Day07.PartTwo(input)),
        // 8 => ("Part 1: " + Day08.PartOne(input),"Part 2:" + Day08.PartTwo(input)),
        // 9 => ("Part 1: " + Day09.PartOne(input),"Part 2:" + Day09.PartTwo(input)),
        // 10 => ("Part 1: " + Day10.PartOne(input),"Part 2:" + Day10.PartTwo(input)),
        // 11 => ("Part 1: " + Day11.PartOne(input),"Part 2:" + Day11.PartTwo(input)),
        // 12 => ("Part 1: " + Day12.PartOne(input),"Part 2:" + Day12.PartTwo(input)),
        _ => throw new ArgumentException($"Day {day} not implemented (yet)"),
    };

    Console.WriteLine($"Day {day}: {result}");
}
