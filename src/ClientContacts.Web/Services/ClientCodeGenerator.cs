using System.Text;

namespace ClientContacts.Web.Services;

/// <summary>
/// Pure rules for client codes: 3 uppercase letters + 3 digits, e.g. FNB001.
/// No database access here, so every rule can be unit tested.
/// See README "Assumptions" for the rules in plain words.
/// </summary>
public static class ClientCodeGenerator
{
    public const int MaxNumber = 999;
    private const int PrefixLength = 3;

    /// <summary>
    /// First National Bank -> FNB (3+ words: initials). Protea -> PRO (else: first 3 letters).
    /// IT -> ITA, X -> XAB (padded with A, B, C...). Only A-Z count; digits and punctuation are dropped.
    /// </summary>
    public static string BuildPrefix(string name)
    {
        var words = name
            .ToUpperInvariant()
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .Select(word => new string(word.Where(IsAsciiLetter).ToArray()))
            .Where(word => word.Length > 0)
            .ToList();

        var letters = words.Count >= PrefixLength
            ? string.Concat(words.Take(PrefixLength).Select(word => word[0]))
            : string.Concat(words);

        var prefix = new StringBuilder(letters.Length > PrefixLength ? letters[..PrefixLength] : letters);
        for (var pad = 'A'; prefix.Length < PrefixLength; pad++)
        {
            prefix.Append(pad);
        }

        return prefix.ToString();
    }

    /// <summary>The lowest number from 1 to 999 not in <paramref name="usedNumbers"/>, or null if all are used.</summary>
    public static int? LowestFreeNumber(IEnumerable<int> usedNumbers)
    {
        var used = usedNumbers.ToHashSet();
        for (var number = 1; number <= MaxNumber; number++)
        {
            if (!used.Contains(number))
            {
                return number;
            }
        }

        return null;
    }

    public static string Format(string prefix, int number) => $"{prefix}{number:D3}";

    private static bool IsAsciiLetter(char c) => c is >= 'A' and <= 'Z';
}
