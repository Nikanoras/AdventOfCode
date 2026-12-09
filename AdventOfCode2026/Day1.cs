namespace AdventOfCode2026;

public class Day1
{
    public int GetThreeMostCommonNumbersMultipliedResult(int[] arr)
    {
        var num = GetOrderByMostCommonNumbers(arr).Take(3);

        return MultiplyNums(num);
    }

    public int GetThreeLeastCommonNumbersMultipliedResult(int[] arr)
    {
        var num = GetOrderByMostCommonNumbers(arr)[^3..];

        return MultiplyNums(num);
    }

    private static int MultiplyNums(IEnumerable<int> num)
    {
        return num.Aggregate(1, (total, next) => total * next);
    }
    
    public int[] GetOrderByMostCommonNumbers(int[] arr)
    {
        var dict = new Dictionary<int, int>();
        foreach (var n in arr)
        {
            if (dict.TryGetValue(n, out _))
            {
                dict[n] += 1;
            }
            else
            {
                dict[n] = 1;
            }
        }

        var ordered = dict
            .OrderByDescending(x => x.Value)
            .Select(x => x.Key)
            .ToArray();

        return ordered;
    }
}