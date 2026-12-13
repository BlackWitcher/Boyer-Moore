using SearchString;

namespace SearchString.Tests;

public class BoyerMooreTests
{
    [Fact]
    public void FindAll_ReturnsAllOccurrences()
    {
        var searcher = new BoyerMoore("abra");

        Assert.Equal(new[] { 0, 7 }, searcher.FindAll("abracadabra"));
    }

    [Fact]
    public void FindAll_FindsOverlappingOccurrences()
    {
        var searcher = new BoyerMoore("aa");

        Assert.Equal(new[] { 0, 1, 2, 3 }, searcher.FindAll("aaaaa"));
    }

    [Fact]
    public void FindAll_NonOverlapping_ReturnsGreedyMatches()
    {
        var searcher = new BoyerMoore("aa");

        Assert.Equal(new[] { 0, 2 }, searcher.FindAll("aaaaa", overlapping: false));
    }

    [Fact]
    public void FindAll_DoesNotReportMissingPattern()
    {
        Assert.Empty(new BoyerMoore("ab").FindAll("aaaa"));
        Assert.Empty(new BoyerMoore("aba").FindAll("aaaa"));
        Assert.Empty(new BoyerMoore("ba").FindAll("abbb"));
    }

    [Fact]
    public void FindAll_FindsPatternAtBoundaries()
    {
        Assert.Equal(new[] { 0 }, new BoyerMoore("abc").FindAll("abc"));
        Assert.Equal(new[] { 0 }, new BoyerMoore("abc").FindAll("abcxx"));
        Assert.Equal(new[] { 2 }, new BoyerMoore("abc").FindAll("xxabc"));
    }

    [Fact]
    public void FindAll_SingleCharacterPattern()
    {
        Assert.Equal(new[] { 0, 2, 4 }, new BoyerMoore("a").FindAll("ababa"));
    }

    [Fact]
    public void FindAll_ReturnsEmptyForShortOrEmptyText()
    {
        Assert.Empty(new BoyerMoore("abc").FindAll(""));
        Assert.Empty(new BoyerMoore("abc").FindAll("ab"));
    }

    [Fact]
    public void FindAll_WorksWithUnicode()
    {
        Assert.Equal(new[] { 0, 13 }, new BoyerMoore("привет").FindAll("привет, мир! привет"));
        Assert.Equal(new[] { 1, 4 }, new BoyerMoore("😀").FindAll("a😀b😀"));
    }

    [Fact]
    public void FindAll_SpanOverload_Works()
    {
        var searcher = new BoyerMoore("aa");

        Assert.Equal(new[] { 1, 2 }, searcher.FindAll("baaa".AsSpan()));
    }

    [Fact]
    public void IndexOf_ReturnsFirstOccurrence()
    {
        var searcher = new BoyerMoore("aa");

        Assert.Equal(1, searcher.IndexOf("baaa"));
        Assert.Equal(2, searcher.IndexOf("baaa", startIndex: 2));
        Assert.Equal(-1, searcher.IndexOf("baa", startIndex: 2));
    }

    [Fact]
    public void IndexOf_ReturnsMinusOneWhenNotFound()
    {
        Assert.Equal(-1, new BoyerMoore("abc").IndexOf("ab"));
        Assert.Equal(-1, new BoyerMoore("abc").IndexOf(""));
        Assert.Equal(-1, new BoyerMoore("abc").IndexOf("abc", startIndex: 3));
    }

    [Fact]
    public void IndexOf_ThrowsForInvalidStartIndex()
    {
        var searcher = new BoyerMoore("a");

        Assert.Throws<ArgumentOutOfRangeException>(() => searcher.IndexOf("abc", -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => searcher.IndexOf("abc", 4));
    }

    [Fact]
    public void Constructor_ValidatesPattern()
    {
        Assert.Throws<ArgumentNullException>(() => new BoyerMoore(null!));
        Assert.Throws<ArgumentException>(() => new BoyerMoore(""));
    }

    [Fact]
    public void FindAll_ValidatesText()
    {
        var searcher = new BoyerMoore("a");

        Assert.Throws<ArgumentNullException>(() => searcher.FindAll((string)null!));
    }

    [Fact]
    public void ExtensionMethods_Work()
    {
        Assert.Equal(new[] { 0, 7 }, "abracadabra".FindAll("abra"));
        Assert.Equal(7, "abracadabra".FindFirst("abra", startIndex: 1));
        Assert.Throws<ArgumentNullException>(() => ((string)null!).FindAll("a"));
        Assert.Throws<ArgumentNullException>(() => "abc".FindAll(null!));
    }

    [Fact]
    public void PatternProperty_ReturnsPattern()
    {
        Assert.Equal("abc", new BoyerMoore("abc").Pattern);
    }

    [Fact]
    public void MatchesNaiveSearchForAllShortStrings()
    {
        char[] alphabet = ['a', 'b', 'c'];
        var searchers = new List<BoyerMoore>();

        for (int patternLength = 1; patternLength <= 5; patternLength++)
        {
            foreach (string pattern in EnumerateStrings(patternLength, alphabet))
                searchers.Add(new BoyerMoore(pattern));
        }

        for (int textLength = 0; textLength <= 6; textLength++)
        {
            foreach (string text in EnumerateStrings(textLength, alphabet))
            {
                foreach (BoyerMoore searcher in searchers)
                {
                    int[] expectedAll = NaiveFindAll(text, searcher.Pattern, overlapping: true);
                    int[] expectedNonOverlapping = NaiveFindAll(text, searcher.Pattern, overlapping: false);

                    Assert.Equal(expectedAll, searcher.FindAll(text, overlapping: true));
                    Assert.Equal(expectedNonOverlapping, searcher.FindAll(text, overlapping: false));
                    Assert.Equal(expectedAll.Length == 0 ? -1 : expectedAll[0], searcher.IndexOf(text));
                }
            }
        }
    }

    [Fact]
    public void MatchesNaiveSearchForRandomStrings()
    {
        var random = new Random(20261213);
        const string alphabet = "abcXYZ привет";

        for (int iteration = 0; iteration < 2_000; iteration++)
        {
            string text = RandomString(random, random.Next(0, 80), alphabet);
            string pattern = RandomString(random, random.Next(1, 12), alphabet);
            var searcher = new BoyerMoore(pattern);
            int[] expectedAll = NaiveFindAll(text, pattern, overlapping: true);

            Assert.Equal(expectedAll, searcher.FindAll(text));
            Assert.Equal(NaiveFindAll(text, pattern, overlapping: false), searcher.FindAll(text, overlapping: false));
            Assert.Equal(expectedAll.Length == 0 ? -1 : expectedAll[0], searcher.IndexOf(text));
        }
    }

    [Fact]
    public void Searcher_IsSafeForConcurrentUse()
    {
        var searcher = new BoyerMoore("aba");
        const string textA = "ababa";
        const string textB = "xxabaaba";

        Parallel.For(0, 10_000, i =>
        {
            if ((i & 1) == 0)
                Assert.Equal(new[] { 0, 2 }, searcher.FindAll(textA));
            else
                Assert.Equal(new[] { 2, 5 }, searcher.FindAll(textB));
        });
    }

    private static int[] NaiveFindAll(string text, string pattern, bool overlapping)
    {
        var result = new List<int>();
        int step = overlapping ? 1 : pattern.Length;
        int i = 0;

        while (i + pattern.Length <= text.Length)
        {
            bool match = true;
            for (int k = 0; k < pattern.Length; k++)
            {
                if (text[i + k] != pattern[k])
                {
                    match = false;
                    break;
                }
            }

            if (match)
            {
                result.Add(i);
                i += step;
            }
            else
            {
                i++;
            }
        }

        return result.ToArray();
    }

    private static IEnumerable<string> EnumerateStrings(int length, char[] alphabet)
    {
        int total = 1;
        for (int i = 0; i < length; i++)
            total *= alphabet.Length;

        for (int value = 0; value < total; value++)
        {
            var chars = new char[length];
            int current = value;
            for (int i = 0; i < length; i++)
            {
                chars[i] = alphabet[current % alphabet.Length];
                current /= alphabet.Length;
            }

            yield return new string(chars);
        }
    }

    private static string RandomString(Random random, int length, string alphabet)
    {
        var chars = new char[length];
        for (int i = 0; i < length; i++)
            chars[i] = alphabet[random.Next(alphabet.Length)];

        return new string(chars);
    }
}
