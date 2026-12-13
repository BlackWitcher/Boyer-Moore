using System;

namespace SearchString;

/// <summary>
/// Convenience extension methods for Boyer-Moore substring search.
/// </summary>
/// <remarks>
/// Each call creates a new <see cref="BoyerMoore"/> instance and therefore repeats the
/// preprocessing. When the same pattern is searched in many texts, create a
/// <see cref="BoyerMoore"/> instance once and reuse it.
/// </remarks>
public static class StringExtensions
{
    /// <summary>
    /// Finds all occurrences of <paramref name="pattern"/> in <paramref name="text"/>.
    /// </summary>
    /// <param name="text">The text to search.</param>
    /// <param name="pattern">The non-empty pattern to search for.</param>
    /// <param name="overlapping">
    /// If <see langword="true"/>, overlapping occurrences are returned; otherwise, the search
    /// continues after the end of each match.
    /// </param>
    /// <returns>
    /// Zero-based starting positions of all occurrences, in ascending order.
    /// Returns an empty array when there are no occurrences.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="text"/> or <paramref name="pattern"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException"><paramref name="pattern"/> is empty.</exception>
    public static int[] FindAll(this string text, string pattern, bool overlapping = true)
    {
        ArgumentNullException.ThrowIfNull(text);
        return new BoyerMoore(pattern).FindAll(text, overlapping);
    }

    /// <summary>
    /// Returns the zero-based index of the first occurrence of <paramref name="pattern"/>
    /// in <paramref name="text"/>.
    /// </summary>
    /// <param name="text">The text to search.</param>
    /// <param name="pattern">The non-empty pattern to search for.</param>
    /// <param name="startIndex">The zero-based index at which to start searching.</param>
    /// <returns>The index of the first occurrence, or -1 if the pattern was not found.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="text"/> or <paramref name="pattern"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="ArgumentException"><paramref name="pattern"/> is empty.</exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="startIndex"/> is negative or greater than the length of <paramref name="text"/>.
    /// </exception>
    public static int FindFirst(this string text, string pattern, int startIndex = 0)
    {
        ArgumentNullException.ThrowIfNull(text);
        return new BoyerMoore(pattern).IndexOf(text, startIndex);
    }
}
