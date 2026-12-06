using System.Globalization;

namespace Book;

/// <summary>
/// Opcionalni zapis izračunatih vremenskih serija u CSV datoteke.
/// Uključuje se prekidačem <c>--csv &lt;direktorij&gt;</c> na komandnoj liniji.
/// Iz tih datoteka se crtaju slike u folderu <c>py_plot</c>.
/// </summary>
internal static class Csv
{
    private static readonly Dictionary<string, StreamWriter> Writers = [];

    /// <summary>Direktorij u koji se zapisuju CSV datoteke (null = zapis je isključen).</summary>
    public static string? OutputDirectory { get; set; }

    /// <summary>Dodaje jedan red u CSV datoteku; zaglavlje se piše pri prvom pozivu.</summary>
    public static void Row(string fileName, string header, params double[] values)
    {
        if (OutputDirectory is null)
            return;

        if (!Writers.TryGetValue(fileName, out var writer))
        {
            writer = new StreamWriter(Path.Combine(OutputDirectory, fileName + ".csv"));
            writer.WriteLine(header);
            Writers[fileName] = writer;
        }

        writer.WriteLine(string.Join(';',
            values.Select(value => value.ToString("G17", CultureInfo.InvariantCulture))));
    }

    /// <summary>Zatvara sve otvorene datoteke.</summary>
    public static void Close()
    {
        foreach (var writer in Writers.Values)
            writer.Dispose();

        Writers.Clear();
    }
}
