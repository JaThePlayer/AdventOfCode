using System.Text;

namespace AoC._2026;

/*
Initial (bruteforce)
| Method | Mean          | Error       | StdDev      | Gen0      | Gen1      | Gen2     | Allocated   |
|------- |--------------:|------------:|------------:|----------:|----------:|---------:|------------:|
| Part1  |      8.888 us |   0.1768 us |   0.3449 us |    2.3193 |    0.0458 |        - |    19.05 KB |
| Part2  | 26,278.149 us | 513.8996 us | 844.3519 us | 2937.5000 | 1062.5000 | 625.0000 | 24487.14 KB |
*/
public class Day05 : AdventBase
{
    abstract class Button
    {
        public abstract string Press(string x);
    }

    sealed class NumberButton(string number, bool limited) : Button()
    {
        public override string Press(string x)
        {
            if (x == "0")
                return number;
            if (limited && x.Length == 4)
                return x;
            return x + number;
        }
    }

    sealed class MultNumberButton(long number, bool limited) : Button()
    {
        public override string Press(string x)
        {
            var ret = (long.Parse(x) * number).ToString();

            return limited && ret.Length > 4 ? x : ret;
        }
    }

    sealed class DivNumberButton(long number) : Button()
    {
        public override string Press(string x)
        {
            return (long.Parse(x) / number).ToString();
        }
    }

    sealed class ReplaceNumberButton(char from, char to) : Button()
    {
        public override string Press(string x)
        {
            return x.Replace(from, to);
        }
    }

    sealed class OctButton(bool limited) : Button()
    {
        public static string ToOctalString(long value)
        {
            if (value == 0)
                return "0";

            ulong n = (ulong)value;

            var result = new StringBuilder();

            while (n > 0)
            {
                result.Insert(0, (char)('0' + n % 8));
                n /= 8;
            }

            return result.ToString();
        }

        public override string Press(string x)
        {
            var ret = ToOctalString(long.Parse(x));
            return limited && ret.Length > 4 ? x : ret;
        }
    }

    sealed class BackspaceButton : Button
    {
        public override string Press(string x)
        {
            if (x.Length == 1)
                return "0";
            return x[..^1];
        }
    }

    List<Button> ParseButtons(bool limited) => Input.Text.TrimStart('[').TrimEnd(']').Split("] [").Select(Button (string s) => s switch
        {
            ['o', 'c', 't'] => new OctButton(limited),
            ['b', 'k', 's', 'p'] => new BackspaceButton(),
            [ '/', .. var rest] => new DivNumberButton(long.Parse(rest)),
            [ '*', .. var rest] => new MultNumberButton(long.Parse(rest), limited),
            [ var from, '-', '>', var to] => new ReplaceNumberButton(from, to),
            _ => new NumberButton(s, limited),
        }).ToList();

    protected override object Part1Impl()
    {
        var buttons = ParseButtons(limited: false);

        var afterOne = buttons.Select(b => b.Press("0")).ToHashSet();
        var afterTwo = afterOne.SelectMany(n => buttons.Select(b =>  b.Press(n))).ToHashSet();
        var afterThree = afterTwo.SelectMany(n => buttons.Select(b =>  b.Press(n))).ToHashSet();

        return afterThree.Sum(long.Parse); // 27409
    }

    protected override object Part2Impl()
    {
        var buttons = ParseButtons(limited: true);

        var curr = buttons.Select(b => b.Press("0")).ToHashSet();

        var i = 0;
        while (true)
        {
            var next = curr.SelectMany(n => buttons.Select(b =>  b.Press(n))).ToHashSet();

            if (curr.SetEquals(next))
                break;
            curr = next;
            i++;
        }

        return curr.Sum(long.Parse); // 40426197
    }
}
