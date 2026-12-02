using System.Diagnostics;
using System.Globalization;
using System.Numerics;
using System.Numerics.Tensors;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics;
using AoC;
using AoC._2024;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Running;
using Spectre.Console;

AdventBase[] days2024 = [
    new Day01(),
    new Day02(),
    new Day03NoRegex(),
    new Day04(),
    new Day05(),
    new Day06(),
    new Day07Backwards(),
    new Day08(),
    new Day09(),
    new Day10(),
    new Day11(),
    new Day12(),
    new Day13(),
    new Day14(),
    new Day15(),
    new Day16(),
    new Day17(),
    new Day18(),
    new Day19(),
    new Day20(),
    new Day01(),
    new Day22(),
    new Day23(),
    new Day24(),
];

AdventBase[] days2025 =
[
    new AoC._2025.Day01(),
    new AoC._2025.Day02(),
    new AoC._2025.Day03(),
    new AoC._2025.Day04(),
    new AoC._2025.Day05(),
    new AoC._2025.Day06(),
    new AoC._2025.Day07(),
    new AoC._2025.Day08(),
    new AoC._2025.Day09(),
    new AoC._2025.Day10(),
    new AoC._2025.Day11(),
    new AoC._2025.Day12(),
];

AdventBase[] days2026 = [
    new AoC._2026.Day01(),
    new AoC._2026.Day02(),
    new AoC._2026.Day03(),
    new AoC._2026.Day04(),
    new AoC._2026.Day05(),
    new AoC._2026.Day06(),
    new AoC._2026.Day07(),
    new AoC._2026.Day08(),
    new AoC._2026.Day09(),
    new AoC._2026.Day10(),
    new AoC._2026.Day11(),
    new AoC._2026.Day12(),
];

var days = days2026;

var dayIdx = 1;
var day = days[dayIdx];

#if DEBUG
bool wasHotReloaded = false;
HotReloadHandler.OnHotReload += () => wasHotReloaded = true;

var rerunThread = Task.Run(async () =>
{
    while (true)
    {
        day.RunSafe();

        while (!wasHotReloaded)
        {
            await Task.Delay(10);
        }
        wasHotReloaded = false;
    }
});

while (true)
{
    Console.WriteLine($"""
    Currently watching {day.Year}.{day.Day}. What to do?
    a) Run all days
    b) Run benchmark
    <number>) Switch to that day
    """);

    switch ((Console.ReadLine() ?? "").Trim())
    {
        case "a":
            RunAllDays();
            break;
        case "b":
            day.Benchmark();
            break;
        case var maybe when int.TryParse(maybe, out var newDayNumber):
            day = days[newDayNumber - 1];
            wasHotReloaded = true;
            break;
    }
}
#else
day.Benchmark();
return;
#endif



void RunAllDays()
{
    var t = new Table()
        .AddColumn("Day")
        .AddColumn("P1 (Cold)")
        .AddColumn("P2 (Cold)")
        .AddColumn("P1")
        .AddColumn("P2");

    var dayInfos = new List<DayInfo>();

    foreach (var d in days)
    {
        t.AddRow(d.Day.ToString());
    }

    t.AddEmptyRow();
    t.AddRow("Total");


    var display = Spectre.Console.AnsiConsole.Live(t);
    display.Start(ctx =>
    {
        ctx.Refresh();
        foreach (var d in days)
        //Parallel.ForEach(days, d =>
        {
            _ = d.Input.Text;
            _ = d.Input.TextU8;
            var curr = Stopwatch.GetTimestamp();
            d.Part1();
            var p1Cold = Stopwatch.GetElapsedTime(curr);
            t.UpdateCell(d.Day - 1, 1, FormatTime(p1Cold, false));
            ctx.Refresh();
            
            curr = Stopwatch.GetTimestamp();
            d.Part2();
            var p2Cold = Stopwatch.GetElapsedTime(curr);
            t.UpdateCell(d.Day - 1, 2, FormatTime(p2Cold, false));
            ctx.Refresh();

            int iterations = 0;
            var warmupStart = Stopwatch.GetTimestamp();
            while (Stopwatch.GetElapsedTime(warmupStart).TotalSeconds < 2)
            {
                d.Part1();
                iterations++;
            }

            curr = Stopwatch.GetTimestamp();
            for (int i = 0; i < iterations; i++)
                d.Part1();
            var p1 = Stopwatch.GetElapsedTime(curr) / iterations;
            t.UpdateCell(d.Day - 1, 3, FormatTime(p1, true));
            ctx.Refresh();
            
            iterations = 0;
            warmupStart = Stopwatch.GetTimestamp();
            while (Stopwatch.GetElapsedTime(warmupStart).TotalSeconds < 4)
            {
                d.Part2();
                iterations++;
            }
            
            curr = Stopwatch.GetTimestamp();
            for (int i = 0; i < iterations; i++)
                d.Part2();
            var p2 = Stopwatch.GetElapsedTime(curr) / iterations;
            t.UpdateCell(d.Day - 1, 4, FormatTime(p2, true));
            ctx.Refresh();
            
            dayInfos.Add(new DayInfo
            {
                Day = d,
                Part1 = p1,
                Part2 = p2,
                Part1Cold = p1Cold,
                Part2Cold = p2Cold,
            });


        }
        //);

        // Add total row
        var totalRowIdx = dayInfos.Count + 1;
        t.UpdateCell(totalRowIdx, 1, 
            FormatTimeMs(dayInfos.Select(d => d.Part1Cold).Aggregate(TimeSpan.Zero, (a,b)=>a + b), false));
        t.UpdateCell(totalRowIdx, 2, 
            FormatTimeMs(dayInfos.Select(d => d.Part2Cold).Aggregate(TimeSpan.Zero, (a,b)=>a + b), false));
        t.UpdateCell(totalRowIdx, 3, 
            FormatTimeMs(dayInfos.Select(d => d.Part1).Aggregate(TimeSpan.Zero, (a,b)=>a + b), false));
        t.UpdateCell(totalRowIdx, 4, 
            FormatTimeMs(dayInfos.Select(d => d.Part2).Aggregate(TimeSpan.Zero, (a,b)=>a + b), false));

        static string FormatTime(TimeSpan t, bool colored)
        {
            if (t.TotalMilliseconds > 1)
            {
                return FormatTimeMs(t, colored);
            }
            return @$"{(colored ? GetTimeColor(t) : "[white]")}{t.TotalMicroseconds.ToString(CultureInfo.InvariantCulture)}us[/]";
        }

        static string FormatTimeMs(TimeSpan t, bool colored)
        {
            return @$"{(colored ? GetTimeColor(t) : "[white]")}{t.TotalMilliseconds.ToString(CultureInfo.InvariantCulture)}ms[/]";
        }

        static string GetTimeColor(TimeSpan t) => t.TotalMicroseconds switch
        {
            < 50 => @"[green]",
            < 100 => @"[white]",
            _ => @"[red]",
        };
    });
}

struct DayInfo
{
    public AdventBase Day;
    
    public TimeSpan Part1;
    public TimeSpan Part2;

    public TimeSpan Part1Cold;
    public TimeSpan Part2Cold;
}
