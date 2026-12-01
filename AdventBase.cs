using System.Text;
using System.Text.RegularExpressions;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using CommunityToolkit.HighPerformance;

namespace AoC;

[MemoryDiagnoser]
[SimpleJob]
public abstract partial class AdventBase
{
    [GeneratedRegex(@"^AoC\._(\d+)\.Day\d+$")]
    private static partial Regex YearRegex {get;}

    public virtual int Year {get
        {
            try
            {
                return int.Parse(YearRegex.Match(GetType().FullName!).Groups[1].ValueSpan);
            } catch
            {
                return int.Parse(YearRegex.Match(GetType().BaseType!.FullName!).Groups[1].ValueSpan);
            }
            
        }
    }
    public virtual int Day
    {
        get
        {
            try
            {
                return int.Parse(GetType().Name.Replace("Day", ""));
            } catch
            {
                return int.Parse(GetType().BaseType!.Name.Replace("Day", ""));
            }
        }
    }

    private AdventFile? _input, _exampleInput;

    public AdventFile Input => _input ??= new($"{ProjectRoot}/{Year}/Inputs/{(Day >= 10 ? Day.ToString() : $"0{Day}")}.txt");
    public AdventFile ExampleInput => _exampleInput ??= new($"{ProjectRoot}/{Year}/Inputs/{(Day >= 10 ? Day.ToString() : $"0{Day}")}.example.txt");

    [Benchmark]
    public object Part1() => Part1Impl();
    
    protected abstract object Part1Impl();
    
    [Benchmark]
    public object Part2() => Part2Impl();
    
    protected abstract object Part2Impl();

    public void Benchmark()
    {
        BenchmarkRunner.Run(GetType());
    }

    private static string? _projectRoot;
    
    internal static string ProjectRoot
    {
        get
        {
            if (_projectRoot != null)
                return _projectRoot;
            for (var directoryInfo = new DirectoryInfo(Directory.GetCurrentDirectory()); directoryInfo != null; directoryInfo = directoryInfo.Parent)
            {
                var files = directoryInfo.GetFiles("*.csproj", SearchOption.TopDirectoryOnly);
                if (files.Length != 0)
                {
                    if (files[0].Name.StartsWith("BenchmarkDotNet"))
                    {
                        Console.SetOut(TextWriter.Null);
                    }
                    else
                    {
                        _projectRoot = Path.GetDirectoryName(files[0].FullName);
                        break;
                    }
                }
            }
            return _projectRoot ?? Directory.GetCurrentDirectory() ?? throw new DirectoryNotFoundException("Can't find project root.");
        }
    }

    public void RunSafe()
    {
        try
        {
            Console.WriteLine($"Part 1: {Part1()}");
        }
        catch (NotImplementedException)
        {
            Console.WriteLine("Part 1: Not implemented");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Part 1: Failed: {ex}");
        }
        
        try
        {
            Console.WriteLine($"Part 2: {Part2()}");
        }
        catch (NotImplementedException)
        {
            Console.WriteLine("Part 2: Not implemented");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Part 2: Failed: {ex}");
        }
    }
}

public sealed class AdventFile(string path)
{
    private byte[]? _textU8;
    
    public string Text => field ??= File.ReadAllText(path).ReplaceLineEndings("\n").TrimEnd();
    public ReadOnlySpan<byte> TextU8 => TextU8Array;
    public byte[] TextU8Array => _textU8 ??= Encoding.UTF8.GetBytes(Text);
    
    /// <summary>
    /// Creates a 2d map of the input. Dynamically checks the line size, which is uncached for fair benchmarks.
    /// </summary>
    public ReadOnlySpan2D<byte> Create2DMap()
    {
        var input = TextU8;
        var lineWidth = input.IndexOf((byte)'\n') + 1;
        
        return ReadOnlySpan2D<byte>.DangerousCreate(input[0], input.Length / lineWidth + 1, lineWidth, 0);
    }
    
    public Span2D<byte> Create2DMutMap()
    {
        var input = TextU8;
        Span<byte> inputMut = new byte[input.Length];
        input.CopyTo(inputMut);
        var lineWidth = input.IndexOf((byte)'\n') + 1;
        
        return Span2D<byte>.DangerousCreate(ref inputMut[0], input.Length / lineWidth + 1, lineWidth, 0);
    }
}