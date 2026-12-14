using System.Text;
using BenchmarkDotNet.Attributes;
using SearchString;

namespace SearchString.Benchmarks;

[MemoryDiagnoser]
public class BoyerMooreBenchmarks
{
    private string _text = string.Empty;
    private string _pattern = string.Empty;
    private BoyerMoore _searcher = null!;

    [GlobalSetup]
    public void Setup()
    {
        _text = CreateText(1_000_000);
        _pattern = "the quick brown";
        _searcher = new BoyerMoore(_pattern);
    }

    [Benchmark(Baseline = true)]
    public int[] BoyerMooreFindAll() => _searcher.FindAll(_text);

    [Benchmark]
    public int[] ExtensionFindAll() => _text.FindAll(_pattern);

    [Benchmark]
    public int[] StringIndexOfOrdinal()
    {
        var positions = new List<int>();
        int index = -1;

        while ((index = _text.IndexOf(_pattern, index + 1, StringComparison.Ordinal)) >= 0)
            positions.Add(index);

        return positions.ToArray();
    }

    private static string CreateText(int length)
    {
        var random = new Random(42);
        const string alphabet = "abcdefghij klmnopqrstuvwxyz";
        var builder = new StringBuilder(length);

        for (int i = 0; i < length; i++)
            builder.Append(alphabet[random.Next(alphabet.Length)]);

        string needle = "the quick brown";
        for (int i = 0; i < length - needle.Length; i += 100_000)
        {
            for (int k = 0; k < needle.Length; k++)
                builder[i + k] = needle[k];
        }

        return builder.ToString();
    }
}
