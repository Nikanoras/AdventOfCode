using System.Text;

namespace AdventOfCode2026;

public class Day4
{
    public int Calculate(string[] input)
    {
        var result = 0;

        foreach (var se in input)
        {
            var uniqueCombinations = GenerateUnique(se);
            var shortest = int.MaxValue;
            foreach (var combination in uniqueCombinations)
            {
                var items = 1;
                while (true)
                {
                    var sub = string.Join("", combination.Take(items));

                    var isFullMatch = true;
                    for (var i = 0; i < combination.Length; i++)
                    {
                        if (combination[i] != sub[i % sub.Length])
                        {
                            isFullMatch = false;
                        }
                    }

                    if (isFullMatch && sub.Length < shortest)
                    {
                        shortest = sub.Length;
                        break;
                    }

                    if (items == combination.Length)
                    {
                        break;
                    }

                    items++;
                }
            }

            result += shortest;
        }

        return result;
    }

    private List<string> GenerateUnique(string input)
    {
        if (!input.Contains('?')) return [input];
        var uniqueChars = input.Where(x => x != '?').Distinct().ToList();

        if (uniqueChars.Count == 0)
        {
            uniqueChars.Add('r');
        }

        var words = new List<string>();
        FillUniqueCombinationsRecursivly(input, uniqueChars, words, 0);
        return words;

    }

    private static void FillUniqueCombinationsRecursivly(string input, List<char> uniqueChars, List<string> words, int index)
    {
        for (var i = index; i < input.Length; i++)
        {
            if (input[i] != '?') continue;
            foreach (var uniqueChar in uniqueChars)
            {
                var branch = new StringBuilder(input)
                {
                    [i] = uniqueChar
                };
                FillUniqueCombinationsRecursivly(branch.ToString(), uniqueChars, words, i + 1);
            }

            return;
        }

        words.Add(input);
    }
}