using System.Globalization;
using System.Text;

namespace Book;

/// <summary>
/// Ulazna tačka aplikacije „ht-fem-book“.
/// Program prikazuje meni sa zadacima iz knjige i izvršava izabrani zadatak,
/// tako da se svi primjeri mogu pokrenuti iz jednog izvršnog fajla.
/// </summary>
internal static class Program
{
    /// <summary>Jedan zadatak iz knjige koji se može pokrenuti iz menija.</summary>
    private sealed record TaskItem(int Chapter, int Number, string Title, Action Run)
    {
        public string Id => string.Create(CultureInfo.InvariantCulture, $"{Chapter}.{Number:00}");
    }

    private static readonly TaskItem[] Tasks =
    [
        new(3, 1, "Izoparametarska formulacija — koordinate i Jacobian", Chapter3.Example1),
        new(3, 2, "Krivolinijski integral — dužina luka", Chapter3.Example2),

        new(4, 2, "Višeslojni zid sa tri sloja", Chapter4.Zadatak_04_02),
        new(4, 5, "Ravni zid sa unutrašnjim izvorom toplote", Chapter4.Zadatak_04_05),
        new(4, 7, "Cilindrična izolacija cijevi — dva sloja", Chapter4.Zadatak_04_07),
        new(4, 9, "Konusno rebro promjenjivog presjeka", Chapter4.Zadatak_04_09),

        new(5, 2, "Kvadratna ploča — 8 trouglova", Chapter5.Zadatak_05_02),
        new(5, 4, "Pravougaona ploča — 2 četvorougla", Chapter5.Zadatak_05_04),
        new(5, 6, "Ploča sa promjenjivom debljinom", Chapter5.Zadatak_05_06),

        new(6, 2, "Osno-simetrični cilindar", Chapter6.Zadatak_06_02),
        new(6, 4, "3D kocka sa mješovitim graničnim uvjetima", Chapter6.Zadatak_06_04),

        new(7, 2, "1D nestacionarni štap — theta-metoda", Chapter7.Zadatak_07_02),
        new(7, 3, "Sistem s koncentrisanim kapacitetom — čelična kugla", Chapter7.Zadatak_07_03),
        new(7, 4, "2D nestacionarna ploča — 8 trouglova", Chapter7.Zadatak_07_04),
        new(7, 5, "Kaljenje čeličnog cilindra — osno-simetrično", Chapter7.Zadatak_07_05),
    ];

    private static readonly Dictionary<int, string> ChapterTitles = new()
    {
        [3] = "Izoparametarska formulacija i numerička integracija",
        [4] = "Jednodimenzionalni stacionarni problemi",
        [5] = "Dvodimenzionalni problemi",
        [6] = "Osno-simetrični i 3D problemi",
        [7] = "Nestacionarni problemi prelaza toplote",
    };

    private const int Width = 68;

    private static int Main(string[] args)
    {
        ConfigureConsole();

        return args.Length > 0
            ? RunCommandLine(args)
            : RunInteractive();
    }

    // ------------------------------------------------------------------
    // Interaktivni režim
    // ------------------------------------------------------------------
    private static int RunInteractive()
    {
        PrintBanner();
        PrintMenu();

        while (true)
        {
            Console.WriteLine();
            Console.Write("Unesite broj zadatka (npr. 4.02) ili 'q' za izlaz: ");

            var raw = Console.ReadLine();
            if (raw is null)
            {
                Console.WriteLine();
                Console.WriteLine("Nema više unosa — program se zatvara.");
                return 0;
            }

            var input = raw.Trim();
            if (input.Length == 0)
                continue;

            if (IsQuit(input))
            {
                Console.WriteLine("Doviđenja!");
                return 0;
            }

            if (IsHelp(input))
            {
                PrintMenu();
                PrintHelp();
                continue;
            }

            var selection = Resolve(input);
            if (selection.Count == 0)
            {
                Console.WriteLine($"  ✗ Zadatak '{input}' nije pronađen. Unesite npr. 4.02 ili 'p' za pomoć.");
                continue;
            }

            foreach (var task in selection)
                Run(task);

            Console.Write("\nPritisnite Enter za novi izbor... ");
            if (Console.ReadLine() is null)
                return 0;
        }
    }

    // ------------------------------------------------------------------
    // Režim sa argumentima komandne linije
    // ------------------------------------------------------------------
    private static int RunCommandLine(string[] args)
    {
        // Opcija --csv <direktorij> uključuje zapis vremenskih serija za crtanje slika.
        var options = new List<string>();
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] is "--csv" or "-c")
            {
                if (i + 1 >= args.Length)
                {
                    Console.Error.WriteLine("Nedostaje direktorij za opciju --csv.");
                    return 1;
                }

                Csv.OutputDirectory = args[++i];
                Directory.CreateDirectory(Csv.OutputDirectory);
                continue;
            }

            options.Add(args[i]);
        }

        args = options.ToArray();
        var selected = new List<TaskItem>();

        foreach (var arg in args)
        {
            var argument = arg.Trim();
            if (argument.Length == 0)
                continue;

            if (argument is "--list" or "-l" or "--tasks" or "list")
            {
                PrintBanner();
                PrintMenu();
                return 0;
            }

            if (argument is "--help" or "-h" or "-?" or "/?" or "help")
            {
                PrintBanner();
                PrintMenu();
                PrintHelp();
                return 0;
            }

            if (IsAll(argument))
            {
                selected.AddRange(Tasks);
                continue;
            }

            var resolved = Resolve(argument);
            if (resolved.Count == 0)
            {
                Console.Error.WriteLine($"Nepoznat zadatak: '{arg}'.");
                Console.Error.WriteLine("Dozvoljeni argumenti: broj zadatka (npr. 4.02), broj poglavlja (npr. 5), 'sve', '--list'.");
                return 1;
            }

            selected.AddRange(resolved);
        }

        if (selected.Count == 0)
        {
            PrintBanner();
            PrintMenu();
            PrintHelp();
            return 0;
        }

        var tasks = selected
            .GroupBy(task => task.Id)
            .Select(group => group.First());

        var allSucceeded = true;
        foreach (var task in tasks)
            allSucceeded &= Run(task);

        if (Csv.OutputDirectory is not null)
            Console.WriteLine($"\nCSV datoteke su zapisane u: {Path.GetFullPath(Csv.OutputDirectory)}");

        Csv.Close();
        return allSucceeded ? 0 : 1;
    }

    // ------------------------------------------------------------------
    // Izvršavanje zadatka
    // ------------------------------------------------------------------
    private static bool Run(TaskItem task)
    {
        // Svaki zadatak sam ispisuje svoj naslov i rezultat, pa se ovdje
        // dodaje samo vizuelni razdjelnik između uzastopnih zadataka.
        Console.WriteLine();
        Console.WriteLine(new string('─', Width));

        try
        {
            task.Run();
            return true;
        }
        catch (Exception exception)
        {
            Console.WriteLine();
            Console.WriteLine($"  ✗ Greška pri izvršavanju zadatka {task.Id}: {exception.Message}");
            return false;
        }
    }

    // ------------------------------------------------------------------
    // Razrješavanje korisničkog unosa
    // ------------------------------------------------------------------
    private static List<TaskItem> Resolve(string input)
    {
        if (IsAll(input))
            return [.. Tasks];

        // Prihvata: "4.02", "4,02", "4 02", " 4.2 ", "04.02", "402".
        var normalized = new string(input.Replace(',', '.').Where(c => char.IsDigit(c) || c == '.').ToArray())
            .Trim('.');

        if (normalized.Length == 0)
            return [];

        var parts = normalized.Split('.', StringSplitOptions.RemoveEmptyEntries);
        int chapter;
        int number;

        // Pun oblik: poglavlje.zadatak
        if (parts.Length >= 2)
            return TryParse(parts[0], parts[1], out chapter, out number)
                ? FindById(chapter, number)
                : [];

        if (!int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out var value))
            return [];

        // Sam broj poglavlja: "6" -> svi zadaci poglavlja 6
        var chapterTasks = Tasks.Where(task => task.Chapter == value).ToList();
        if (chapterTasks.Count > 0)
            return chapterTasks;

        // Zapis bez tačke: "402" -> 4.02
        if (parts[0].Length >= 3
            && TryParse(parts[0][..^2], parts[0][^2..], out chapter, out number))
        {
            return FindById(chapter, number);
        }

        return [];
    }

    private static bool TryParse(string chapterText, string numberText, out int chapter, out int number)
    {
        chapter = 0;
        number = 0;

        return int.TryParse(chapterText, NumberStyles.None, CultureInfo.InvariantCulture, out chapter)
            && int.TryParse(numberText, NumberStyles.None, CultureInfo.InvariantCulture, out number);
    }

    private static List<TaskItem> FindById(int chapter, int number) =>
        Tasks.Where(task => task.Chapter == chapter && task.Number == number).ToList();

    private static bool IsQuit(string input)
    {
        var value = input.ToLowerInvariant();
        return value is "q" or "quit" or "exit" or "x" or "0";
    }

    private static bool IsHelp(string input)
    {
        var value = input.ToLowerInvariant();
        return value is "p" or "pomoc" or "pomoć" or "help" or "h" or "?";
    }

    private static bool IsAll(string input)
    {
        var value = input.Trim().ToLowerInvariant();
        return value is "sve" or "all" or "a" or "*";
    }

    // ------------------------------------------------------------------
    // Ispis
    // ------------------------------------------------------------------
    private static void PrintBanner()
    {
        Console.WriteLine();
        Console.WriteLine(new string('═', Width));
        Console.WriteLine("  METODA KONAČNIH ELEMENATA KOD PRELAZA TOPLOTE");
        Console.WriteLine("  Riješeni zadaci iz knjige — interaktivni pregled");
        Console.WriteLine(new string('═', Width));
    }

    private static void PrintMenu()
    {
        Console.WriteLine();

        foreach (var group in Tasks.GroupBy(task => task.Chapter))
        {
            var title = ChapterTitles.TryGetValue(group.Key, out var chapterTitle)
                ? chapterTitle
                : "Zadaci";

            Console.WriteLine($"  POGLAVLJE {group.Key} — {title}");
            foreach (var task in group)
                Console.WriteLine($"     {task.Id}   {task.Title}");

            Console.WriteLine();
        }

        Console.WriteLine("  'sve' = pokreni sve zadatke · 'p' = pomoć · 'q' = izlaz");
    }

    private static void PrintHelp()
    {
        Console.WriteLine();
        Console.WriteLine("  Uputstvo za unos:");
        Console.WriteLine("     4.02, 4,02, 4 02   -> pokreće zadatak 4.02");
        Console.WriteLine("     4.2                -> isto kao 4.02");
        Console.WriteLine("     4                  -> svi zadaci iz poglavlja 4");
        Console.WriteLine("     sve / all          -> svi zadaci iz svih poglavlja");
        Console.WriteLine("     p / ?              -> ponovo prikaži meni i uputstvo");
        Console.WriteLine("     q                  -> izlaz iz programa");
        Console.WriteLine();
        Console.WriteLine("  Bez menija (iz korijena repozitorija):");
        Console.WriteLine("     dotnet run --project book -- 5.04");
        Console.WriteLine("     dotnet run --project book -- sve");
        Console.WriteLine("     dotnet run --project book -- --list");
        Console.WriteLine();
        Console.WriteLine("  Zapis vremenskih serija za slike (CSV):");
        Console.WriteLine("     dotnet run --project book -- 7.05 --csv ../py_plot/Zad_07_05");
    }

    private static void ConfigureConsole()
    {
        try
        {
            Console.OutputEncoding = Encoding.UTF8;
        }
        catch (Exception exception) when (exception is IOException or PlatformNotSupportedException)
        {
            // Konzola ne podržava promjenu kodne strane — ispis nastavlja s podrazumijevanim kodiranjem.
        }

        // Brojevi se uvijek ispisuju s decimalnom tačkom, neovisno o lokalnim postavkama OS-a.
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
    }
}
