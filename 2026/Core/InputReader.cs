namespace AoC26.Core;

/// <summary>
/// Finds puzzle input files in the Inputs folder by name and reads them.
/// </summary>
public static class InputReader
{
    private const string Folder = "Inputs";

    /// <summary>
    /// Reads a whole input file as text.
    /// </summary>
    /// <param name="name">The file name, with or without the .txt extension (e.g., "day01" or "day01-example.txt").</param>
    /// <returns>The contents of the file.</returns>
    /// <exception cref="FileNotFoundException">Thrown if the file does not exist in the Inputs folder.</exception>
    public static string ReadText(string name)
    {
        var fileName = Path.HasExtension(name) ? name : $"{name}.txt";
        var relativePath = Path.Combine(Folder, fileName);

        // Next to the project when started from its folder, next to the executable otherwise
        var path = File.Exists(relativePath) ? relativePath : Path.Combine(AppContext.BaseDirectory, relativePath);

        if (!File.Exists(path))
        {
            throw new FileNotFoundException(
                $"Input file not found: {relativePath}\n" +
                $"Save it as {Folder}/{fileName} in the 2026 project folder.");
        }

        return File.ReadAllText(path);
    }

    /// <summary>
    /// Reads an input file as a list of lines.
    /// </summary>
    /// <param name="name">The file name, with or without the .txt extension.</param>
    /// <returns>One string per line.</returns>
    public static List<string> ReadLines(string name) => ReadText(name).Lines();

    /// <summary>
    /// Reads an input file as a list with every line parsed to the given type.
    /// </summary>
    /// <typeparam name="T">The type of one line, e.g. long, int or ulong.</typeparam>
    /// <param name="name">The file name, with or without the .txt extension.</param>
    /// <returns>One parsed value per line.</returns>
    public static List<T> ReadLines<T>(string name) where T : IParsable<T> => ReadText(name).Lines<T>();
}
