# Boyer-Moore substring search for .NET

[![CI](https://github.com/BlackWitcher/Boyer-Moore/actions/workflows/ci.yml/badge.svg?branch=master)](https://github.com/BlackWitcher/Boyer-Moore/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/github/license/BlackWitcher/Boyer-Moore)](LICENSE)
[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)

Current release: [v1.0.0](https://github.com/BlackWitcher/Boyer-Moore/tree/v1.0.0)

A small, correct, and reusable implementation of the Boyer-Moore substring search
algorithm. It replaces the original `string.SearchString` extension, which could
return positions that were not matches and could miss valid occurrences.

The implementation uses both the bad-character and good-suffix heuristics. The
tables are built once per pattern and a `BoyerMoore` instance can be reused for
many texts and shared between threads.

> **Educational example.** This repository is intended for learning and
> demonstrating the Boyer-Moore algorithm, not as a production-ready
> replacement for the built-in .NET string APIs. For production use, prefer
> the highly optimized `string.IndexOf` family of methods.

## Features

- Correct Boyer-Moore search with bad-character and good-suffix shifts.
- All occurrences, including overlapping matches, by default.
- Reusable, immutable, thread-safe `BoyerMoore` searcher.
- Ordinal UTF-16 comparison, consistent with `StringComparison.Ordinal`.
- `string` and `ReadOnlySpan<char>` overloads.
- Empty array when nothing is found, never `[-1]`.
- Argument validation for `null` and empty patterns.

## Compatibility

The library, console application, tests, and benchmarks all target `net10.0`.
The project requires the [.NET 10 SDK](https://dotnet.microsoft.com/download),
version `10.0.100` or newer. Older target frameworks are not supported.

## Build from source

```powershell
git clone https://github.com/BlackWitcher/Boyer-Moore.git
cd Boyer-Moore
dotnet restore
dotnet build --configuration Release
dotnet test --configuration Release
```

There is no NuGet package. To use the library, reference
`SearchString/SearchString.csproj` from another project or copy the source.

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

## API behavior

| Method | Returns |
| --- | --- |
| `FindAll(string text, bool overlapping = true)` | All matching positions as `int[]` |
| `FindAll(ReadOnlySpan<char> text, bool overlapping = true)` | All matching positions as `int[]` |
| `IndexOf(string text, int startIndex = 0)` | First matching position, or `-1` |
| `IndexOf(ReadOnlySpan<char> text, int startIndex = 0)` | First matching position, or `-1` |
| `text.FindAll(pattern, overlapping)` | Extension wrapper around `FindAll` |
| `text.FindFirst(pattern, startIndex)` | Extension wrapper around `IndexOf` |

The extension methods create a new `BoyerMoore` instance for each call. Reuse a
`BoyerMoore` instance when searching for the same pattern repeatedly to avoid
rebuilding the tables.

## Correctness

The tests cover all short strings over a three-character alphabet, random
Unicode strings, overlapping and non-overlapping search modes, boundary cases,
invalid arguments, and concurrent reuse of one searcher. The implementation was
also checked against a naive search over more than 10 million text/pattern pairs
during development.

## Benchmarks

`benchmarks/SearchString.Benchmarks` contains a BenchmarkDotNet comparison of a
prebuilt `BoyerMoore` searcher, the extension method, and
`string.IndexOf(..., StringComparison.Ordinal)`. Run it locally:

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

## По-русски

Корректная реализация поиска подстроки алгоритмом Бойера — Мура. Используются
эвристики плохого символа и хорошего суффикса; таблицы строятся один раз для
шаблона. Экземпляр `BoyerMoore` можно переиспользовать и безопасно вызывать из
нескольких потоков.

Это учебный пример, предназначенный для изучения и демонстрации алгоритма
Бойера — Мура, а не production-ready замена встроенным строковым API .NET. В
реальных проектах рекомендуется использовать оптимизированные методы
`string.IndexOf`.

`FindAll` возвращает все вхождения, по умолчанию включая пересекающиеся, а при
отсутствии совпадений — пустой массив. `IndexOf` возвращает индекс первого
вхождения или `-1`. Пустой шаблон и `null` запрещены.

```csharp
using SearchString;

var searcher = new BoyerMoore("abra");
int[] all = searcher.FindAll("abracadabra"); // [0, 7]
int first = searcher.IndexOf("abracadabra"); // 0
```

Сборка и тесты:

```powershell
dotnet restore
dotnet test --configuration Release
```

Проект нацелен на .NET 10. NuGet-пакета нет.

## License

MIT. See [LICENSE](LICENSE).
