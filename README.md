# Boyer-Moore substring search for .NET

A small, correct, and reusable implementation of the Boyer-Moore substring search
algorithm. It replaces the original `string.SearchString` extension, which could
return positions that were not matches and could miss valid occurrences.

The implementation uses both the bad-character and good-suffix heuristics. The
tables are built once per pattern and a `BoyerMoore` instance can be reused for
many texts and shared between threads.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download) or newer

## Build and test

```powershell
dotnet restore
dotnet build --configuration Release
dotnet test --configuration Release
```

Run the console sample:

```powershell
dotnet run --project Searcher -- "abracadabra" "abra"
```

The command prints `0, 7`. With no arguments the console application starts an
interactive loop.

## Usage

```csharp
using SearchString;

var searcher = new BoyerMoore("abra");

// All occurrences, including overlapping ones.
int[] all = searcher.FindAll("abracadabra"); // [0, 7]

// The first occurrence, or -1 when the pattern is absent.
int first = searcher.IndexOf("abracadabra"); // 0

// Overlapping matches are enabled by default; disable them when needed.
int[] nonOverlapping = searcher.FindAll("aaaaa", overlapping: false); // [0, 2]

// Convenience extensions create a searcher for each call.
int[] viaExtension = "abracadabra".FindAll("abra"); // [0, 7]
int firstViaExtension = "abracadabra".FindFirst("abra"); // 0
```

`FindAll` returns an empty array when there are no matches. It never returns
`[-1]`. A `null` text or pattern throws `ArgumentNullException`, and an empty
pattern throws `ArgumentException`.

The `ReadOnlySpan<char>` overloads avoid allocating a string when the input is
already a slice:

```csharp
ReadOnlySpan<char> text = "xxabracadabra".AsSpan(2);
int[] positions = new BoyerMoore("abra").FindAll(text); // [0, 7]
```

## Correctness

The tests cover all short strings over a three-character alphabet, random
Unicode strings, overlapping and non-overlapping search modes, boundary cases,
invalid arguments, and concurrent reuse of one searcher. The implementation was
also checked against a naive search over more than 10 million text/pattern pairs
during development.

## Benchmarks

`benchmarks/SearchString.Benchmarks` contains BenchmarkDotNet benchmarks that
compare this implementation with `string.IndexOf(..., StringComparison.Ordinal)`
on a one-million-character text:

```powershell
dotnet run --configuration Release --project benchmarks/SearchString.Benchmarks
```

## Project layout

| Path | Description |
| --- | --- |
| `SearchString/` | Library with `BoyerMoore` and `StringExtensions` |
| `Searcher/` | Console application |
| `tests/SearchString.Tests/` | xUnit tests |
| `benchmarks/SearchString.Benchmarks/` | BenchmarkDotNet benchmarks |

## Migrating from the old API

| Old API | New API |
| --- | --- |
| `text.SearchString(pattern)` | `new BoyerMoore(pattern).FindAll(text)` or `text.FindAll(pattern)` |
| `[-1]` when nothing was found | Empty array `[]` |
| No argument validation | `ArgumentNullException` / `ArgumentException` |
| Tables rebuilt inside every search | Tables built once in `BoyerMoore` |

## License

MIT. See [LICENSE](LICENSE).
