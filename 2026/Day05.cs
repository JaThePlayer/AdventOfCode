using System.Runtime.InteropServices;

namespace AoC._2026;

/*
Initial (bruteforce)
| Method | Mean          | Error       | StdDev      | Gen0      | Gen1      | Gen2     | Allocated   |
|------- |--------------:|------------:|------------:|----------:|----------:|---------:|------------:|
| Part1  |      8.888 us |   0.1768 us |   0.3449 us |    2.3193 |    0.0458 |        - |    19.05 KB |
| Part2  | 26,278.149 us | 513.8996 us | 844.3519 us | 2937.5000 | 1062.5000 | 625.0000 | 24487.14 KB |

Use ints instead of strings for button operations
| Method | Mean         | Error      | StdDev     | Gen0      | Gen1     | Gen2     | Allocated |
|------- |-------------:|-----------:|-----------:|----------:|---------:|---------:|----------:|
| Part1  |     4.390 us |  0.0876 us |  0.2098 us |    1.5182 |   0.0229 |        - |  12.44 KB |
| Part2  | 7,729.668 us | 96.2294 us | 90.0131 us | 1421.8750 | 703.1250 | 468.7500 |  10128 KB |

Non-naive search (Visit + seen hashset)
| Method | Mean       | Error      | StdDev     | Gen0    | Gen1    | Gen2    | Allocated |
|------- |-----------:|-----------:|-----------:|--------:|--------:|--------:|----------:|
| Part1  |   2.182 us |  0.0431 us |  0.1040 us |  1.0147 |  0.0191 |       - |   8.29 KB |
| Part2  | 830.686 us | 14.7117 us | 13.7613 us | 94.7266 | 94.7266 | 94.7266 | 527.24 KB |
*/
public class Day05 : AdventBase
{
    closed class Button
    {
        public abstract int Press(int x);
    }

    sealed class NumberButton(int number, bool limited) : Button()
    {
        public override int Press(int x)
        {
            if (limited && x > 999)
                return x;
            return x*10 + number;
        }
    }

    sealed class MultNumberButton(int number, bool limited) : Button()
    {
        public override int Press(int x)
        {
            var ret = x * number;

            return limited && ret > 9999 ? x : ret;
        }
    }

    sealed class DivNumberButton(int number) : Button()
    {
        public override int Press(int x)
        {
            return x / number;
        }
    }

    sealed class ReplaceNumberButton(int from, int to) : Button()
    {
        public override int Press(int x)
        {
            if (x == 0)
                return from == 0 ? to : 0;

            var result = 0;
            var powerOfTen = 1;
            while (x > 0)
            {
                var digit = x % 10;
                if (digit == from)
                    digit = to;
                result += powerOfTen * digit;
                powerOfTen *= 10;
                x /= 10;
            }

            return result;
        }
    }

    sealed class OctButton(bool limited) : Button()
    {
        public static int ToOctal(int n)
        {
            if (n == 0)
                return 0;

            var result = 0;
            var powerOfTen = 1;
            while (n > 0)
            {
                result += powerOfTen * (n % 8);
                powerOfTen *= 10;
                n /= 8;
            }

            return result;
        }

        public override int Press(int x)
        {
            var ret = ToOctal(x);
            return limited && ret > 9999 ? x : ret;
        }
    }

    sealed class BackspaceButton : Button
    {
        public override int Press(int x)
        {
            return x / 10;
        }
    }

    List<Button> ParseButtons(bool limited) => Input.Text.TrimStart('[').TrimEnd(']').Split("] [").Select(Button (string s) => s switch
        {
            ['o', 'c', 't'] => new OctButton(limited),
            ['b', 'k', 's', 'p'] => new BackspaceButton(),
            [ '/', .. var rest] => new DivNumberButton(int.Parse(rest)),
            [ '*', .. var rest] => new MultNumberButton(int.Parse(rest), limited),
            [ var from, '-', '>', var to] => new ReplaceNumberButton(from - '0', to - '0'),
            _ => new NumberButton(int.Parse(s), limited),
        }).ToList();

    protected override object Part1Impl()
    {
        var buttons = ParseButtons(limited: false);
        
        HashSet<int> seen = [];
        HashSet<int> lastSeen = [ 0 ];

        for (int i = 0; i < 3; i++)
        {
            foreach (var number in lastSeen)
                foreach (var b in buttons)
                    seen.Add(b.Press(number));

            (seen, lastSeen) = (lastSeen, seen);
            seen.Clear();
        }

        return lastSeen.Sum(); // 27409
    }

    protected override object Part2Impl()
    {
        var buttons = ParseButtons(limited: true);
        var seen = new HashSet<int>();
        var sum = 0;

        void Visit(int number)
        {
            if (!seen.Add(number))
                return;
            sum += number;
            
            foreach (var b in buttons)
                Visit(b.Press(number));
        }

        Visit(0);
        return sum; // 40426197
    }
}
