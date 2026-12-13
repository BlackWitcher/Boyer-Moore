using SearchString;

if (args.Length == 2)
    return RunSearch(args[0], args[1]);

if (args.Length != 0)
{
    Console.Error.WriteLine("Usage: Searcher [<text> <pattern>]");
    return 2;
}

return RunInteractive();

static int RunSearch(string text, string pattern)
{
    if (pattern.Length == 0)
    {
        Console.Error.WriteLine("Pattern must not be empty.");
        return 2;
    }

    int[] positions = new BoyerMoore(pattern).FindAll(text);
    if (positions.Length == 0)
    {
        Console.WriteLine($"Pattern \"{pattern}\" was not found.");
        return 1;
    }

    Console.WriteLine($"Pattern \"{pattern}\" was found at positions: {string.Join(", ", positions)}");
    return 0;
}

static int RunInteractive()
{
    Console.WriteLine("Boyer-Moore string search");

    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("Enter text (empty line to exit):");
        string? text = Console.ReadLine();
        if (string.IsNullOrEmpty(text))
            return 0;

        Console.WriteLine("Enter pattern (empty line to exit):");
        string? pattern = Console.ReadLine();
        if (string.IsNullOrEmpty(pattern))
            return 0;

        RunSearch(text, pattern);
    }
}
