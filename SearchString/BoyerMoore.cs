using System;
using System.Collections.Generic;

namespace SearchString;

/// <summary>
/// Performs Boyer-Moore substring search for a fixed pattern.
/// </summary>
/// <remarks>
/// <para>
/// The searcher is immutable after construction and can be shared by multiple threads.
/// The bad-character and good-suffix tables are built once per pattern, so repeated
/// searches with the same pattern do not repeat the preprocessing.
/// </para>
/// <para>
/// Comparisons are ordinal and operate on UTF-16 code units, matching the semantics of
/// <see cref="string.IndexOf(string, StringComparison)"/> with <see cref="StringComparison.Ordinal"/>.
/// </para>
/// </remarks>
public sealed class BoyerMoore
{
    private readonly string _pattern;
    private readonly int[] _lastOccurrence;
    private readonly int[] _goodSuffix;

    /// <summary>
    /// Initializes a new searcher for the specified pattern.
    /// </summary>
    /// <param name="pattern">The non-empty pattern to search for.</param>
    /// <exception cref="ArgumentNullException"><paramref name="pattern"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="pattern"/> is empty.</exception>
    public BoyerMoore(string pattern)
    {
        ArgumentNullException.ThrowIfNull(pattern);
        if (pattern.Length == 0)
            throw new ArgumentException("Pattern must not be empty.", nameof(pattern));

        _pattern = pattern;
        _lastOccurrence = BuildLastOccurrenceTable(pattern);
        _goodSuffix = BuildGoodSuffixTable(pattern);
    }

    /// <summary>
    /// Gets the pattern this searcher was created for.
    /// </summary>
    public string Pattern => _pattern;

    /// <summary>
    /// Finds all occurrences of the pattern in the specified text.
    /// </summary>
    /// <param name="text">The text to search.</param>
    /// <param name="overlapping">
    /// If <see langword="true"/>, overlapping occurrences are returned; otherwise, the search
    /// continues after the end of each match.
    /// </param>
    /// <returns>
    /// Zero-based starting positions of all occurrences, in ascending order.
    /// Returns an empty array when there are no occurrences.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    public int[] FindAll(string text, bool overlapping = true)
    {
        ArgumentNullException.ThrowIfNull(text);
        return FindAll(text.AsSpan(), overlapping);
    }

    /// <summary>
    /// Finds all occurrences of the pattern in the specified text span.
    /// </summary>
    /// <param name="text">The text to search.</param>
    /// <param name="overlapping">
    /// If <see langword="true"/>, overlapping occurrences are returned; otherwise, the search
    /// continues after the end of each match.
    /// </param>
    /// <returns>
    /// Zero-based starting positions of all occurrences, in ascending order.
    /// Returns an empty array when there are no occurrences.
    /// </returns>
    public int[] FindAll(ReadOnlySpan<char> text, bool overlapping = true)
    {
        int m = _pattern.Length;
        if (text.Length < m)
            return Array.Empty<int>();

        var positions = new List<int>();
        int j = 0;
        int lastStart = text.Length - m;

        while (j <= lastStart)
        {
            int i = m - 1;
            while (i >= 0 && _pattern[i] == text[j + i])
                i--;

            if (i < 0)
            {
                positions.Add(j);
                j += overlapping ? _goodSuffix[0] : m;
                continue;
            }

            char c = text[j + i];
            int lastOccurrence = c < _lastOccurrence.Length ? _lastOccurrence[c] : -1;
            int badCharacterShift = i - lastOccurrence;
            j += Math.Max(_goodSuffix[i], badCharacterShift);
        }

        return positions.Count == 0 ? Array.Empty<int>() : positions.ToArray();
    }

    /// <summary>
    /// Returns the zero-based index of the first occurrence of the pattern in the specified text.
    /// </summary>
    /// <param name="text">The text to search.</param>
    /// <param name="startIndex">The zero-based index at which to start searching.</param>
    /// <returns>The index of the first occurrence, or -1 if the pattern was not found.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> is negative or greater than the length of <paramref name="text"/>.
    /// </exception>
    public int IndexOf(string text, int startIndex = 0)
    {
        ArgumentNullException.ThrowIfNull(text);
        return IndexOf(text.AsSpan(), startIndex);
    }

    /// <summary>
    /// Returns the zero-based index of the first occurrence of the pattern in the specified text span.
    /// </summary>
    /// <param name="text">The text to search.</param>
    /// <param name="startIndex">The zero-based index at which to start searching.</param>
    /// <returns>The index of the first occurrence, or -1 if the pattern was not found.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> is negative or greater than the length of <paramref name="text"/>.
    /// </exception>
    public int IndexOf(ReadOnlySpan<char> text, int startIndex = 0)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(startIndex);
        if (startIndex > text.Length)
            throw new ArgumentOutOfRangeException(nameof(startIndex), startIndex, "Start index must be within the text.");

        int m = _pattern.Length;
        if (text.Length - startIndex < m)
            return -1;

        int lastStart = text.Length - m;
        int j = startIndex;

        while (j <= lastStart)
        {
            int i = m - 1;
            while (i >= 0 && _pattern[i] == text[j + i])
                i--;

            if (i < 0)
                return j;

            char c = text[j + i];
            int lastOccurrence = c < _lastOccurrence.Length ? _lastOccurrence[c] : -1;
            j += Math.Max(_goodSuffix[i], i - lastOccurrence);
        }

        return -1;
    }

    private static int[] BuildLastOccurrenceTable(string pattern)
    {
        int m = pattern.Length;
        int maxChar = 0;
        for (int i = 0; i < m; i++)
        {
            if (pattern[i] > maxChar)
                maxChar = pattern[i];
        }

        // The table is sized to the largest character in the pattern. Characters above
        // this range cannot occur in the pattern, so they are treated as absent.
        var lastOccurrence = new int[maxChar + 1];
        Array.Fill(lastOccurrence, -1);
        for (int i = 0; i < m - 1; i++)
            lastOccurrence[pattern[i]] = i;

        return lastOccurrence;
    }

    private static int[] BuildGoodSuffixTable(string pattern)
    {
        int m = pattern.Length;
        var suffix = new int[m];
        var shift = new int[m];

        // suffix[i] is the length of the longest suffix of pattern[0..i] that is also
        // a suffix of the whole pattern.
        suffix[m - 1] = m;
        int g = m - 1;
        int f = 0;

        for (int i = m - 2; i >= 0; i--)
        {
            if (i > g && suffix[i + m - 1 - f] < i - g)
            {
                suffix[i] = suffix[i + m - 1 - f];
            }
            else
            {
                if (i < g)
                    g = i;

                f = i;
                while (g >= 0 && pattern[g] == pattern[g + m - 1 - f])
                    g--;

                suffix[i] = f - g;
            }
        }

        for (int i = 0; i < m; i++)
            shift[i] = m;

        // Case 1: a suffix of the pattern matches a suffix of the text read so far.
        int j = 0;
        for (int i = m - 1; i >= 0; i--)
        {
            if (suffix[i] == i + 1)
            {
                for (; j < m - 1 - i; j++)
                {
                    if (shift[j] == m)
                        shift[j] = m - 1 - i;
                }
            }
        }

        // Case 2: a suffix of the pattern matches a substring inside the pattern.
        for (int i = 0; i <= m - 2; i++)
            shift[m - 1 - suffix[i]] = m - 1 - i;

        return shift;
    }
}
