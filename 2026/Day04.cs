namespace AoC._2026;

/*
| Method | Mean       | Error    | StdDev   | Gen0     | Gen1     | Allocated  |
|------- |-----------:|---------:|---------:|---------:|---------:|-----------:|
| Part1  |   127.6 us |  2.12 us |  1.88 us |  30.7617 |        - |  252.02 KB |
| Part2  | 1,397.3 us | 18.43 us | 16.34 us | 761.7188 | 107.4219 | 6237.47 KB |
*/
public class Day04 : AdventBase
{
    protected override object Part1Impl()
    {
        var sum  = 0;
        foreach (var barcode in Input.Text.EnumerateLines())
        {
            for (int i = 1; i < barcode.Length + 1; i++) {
                var pattern = barcode[..i].ToArray();

                var valid = true;
                for (int j = i; j < barcode.Length; j++)
                {
                    var b = barcode[j];
                    ref var p = ref pattern[j % pattern.Length];

                    if (b == '?' || p == '?' || b == p)
                    {
                        if (p == '?')
                        {
                            p = b;
                        }
                        continue;
                    }
                    
                    
                    valid = false;
                    break;
                }

                if (valid)
                {
                    sum += pattern.Length;
                    break;
                }
            }
        }

        return sum; // 7956
    }

    protected override object Part2Impl()
    {
        var sum = 0;
        var barcode = Input.Text.Replace("\n", "");
        for (int i = 1; i < barcode.Length + 1; i++) {
            var pattern = barcode[..i].ToArray();

            var valid = true;
            for (int j = i; j < barcode.Length; j++)
            {
                var b = barcode[j];
                ref var p = ref pattern[j % pattern.Length];

                if (b == '?' || p == '?' || b == p)
                {
                    if (p == '?')
                    {
                        p = b;
                    }
                    continue;
                }
                    
                    
                valid = false;
                break;
            }

            if (valid)
            {
                sum += pattern.Length;
                break;
            }
        }

        return sum; // 1768
    }
}
