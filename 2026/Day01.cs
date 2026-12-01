namespace AoC._2026;

/*
.NET SDK 10.0.203
  [Host]     : .NET 10.0.7 (10.0.726.21808), X64 RyuJIT AVX2
  DefaultJob : .NET 10.0.7 (10.0.726.21808), X64 RyuJIT AVX2


| Method | Mean     | Error    | StdDev   | Gen0    | Gen1   | Allocated |
|------- |---------:|---------:|---------:|--------:|-------:|----------:|
| Part1  | 58.65 us | 1.152 us | 1.280 us | 14.6484 | 3.6621 |  119.9 KB |
| Part2  | 58.73 us | 1.060 us | 1.681 us | 14.6484 | 3.6011 |  119.9 KB |

.NET SDK 11.0.100
  [Host]     : .NET 11.0.0 (11.0.26.53018), X64 RyuJIT AVX2
  DefaultJob : .NET 11.0.0 (11.0.26.53018), X64 RyuJIT AVX2

Initial
| Method | Mean     | Error    | StdDev   | Gen0    | Gen1   | Allocated |
|------- |---------:|---------:|---------:|--------:|-------:|----------:|
| Part1  | 59.50 us | 0.683 us | 0.639 us | 14.6484 | 3.5400 |  119.9 KB |
| Part2  | 61.41 us | 1.167 us | 1.476 us | 14.6484 | 3.6011 |  119.9 KB |

ParseSplitsNoRef, u8, FastParseInt
| Method | Mean     | Error    | StdDev   | Gen0   | Gen1   | Allocated |
|------- |---------:|---------:|---------:|-------:|-------:|----------:|
| Part1  | 20.66 us | 0.203 us | 0.189 us | 5.1270 | 0.4272 |  42.07 KB |
| Part2  | 21.18 us | 0.407 us | 0.380 us | 5.1270 | 0.4272 |  42.07 KB |

(int Number, int Frequency)[]
| Method | Mean     | Error    | StdDev   | Gen0   | Gen1   | Allocated |
|------- |---------:|---------:|---------:|-------:|-------:|----------:|
| Part1  | 16.38 us | 0.147 us | 0.115 us | 2.6245 | 0.0916 |  21.48 KB |
*/
public class Day01 : AdventBase
{
    protected override object Part1Impl()
    {
        // 108962172
        (int Number, int Frequency)[] frequency = new (int, int)[900];

        var input = Input.TextU8;
        foreach (var number in input.ParseSplits((byte)'\n', 0, (s, _) => Util.FastParseInt<int>(s)))
        {
            ref var el = ref frequency[number - 100];
            el = (number, el.Frequency + 1);
        }

        return frequency.OrderByDescending(x=>x.Frequency)
            .Take(3)
            .Select(x=>x.Number)
            .Aggregate((a, b) => a * b);
    }

    protected override object Part2Impl()
    {
        // 7919340
        return Input.TextU8Array.ParseSplitsNoRef((byte)'\n', 0, (s, _) => Util.FastParseInt<int>(s))
            .CountBy(x=>x)
            .OrderBy(x=>x.Value)
            .Take(3)
            .Select(kv => kv.Key)
            .Aggregate((a, b) => a * b);
    }
}
