// <copyright file="PiiDetectorRedactor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace FatturaFacile.Domain.AiGovernance;

/// <summary>
/// The hybrid detector of personal data (Laravel "ReversiblePiiDetectorAndRedactor"): deterministic patterns with check digits (IBAN
/// mod 97, AVS EAN-13, UID mod 11, Codice Fiscale, Partita IVA, Luhn), the dictionary of names of the company and salutation and
/// company form heuristics. A detected value is replaced by a placeholder; the same value gets the same placeholder inside one text
/// ("[IBAN_1]" everywhere), so a model can still reason about "the same account". The mapping that reverses the replacement is
/// returned to the caller and <see cref="Rehydrate"/> applies it to an answer. The service is pure: no database, cache or framework.
/// </summary>
public static class PiiDetectorRedactor
{
    private const string NameChars = @"\p{L}\p{N}";

    private const string Salutations = @"Sig\.ra|Sig\.na|Sig\.|Sigg\.|Dott\.ssa|Dott\.|Dr\.|Avv\.|Ing\.|Prof\.|Herr|Frau|Monsieur|Madame|Mme|Mr\.?|Mrs\.?|Ms\.?";

    private const string CompanyForms = @"S\.p\.A\.|SpA|S\.r\.l\.|Srl|S\.n\.c\.|SNC|S\.a\.s\.|SAS|S\.A\.|SA|GmbH|AG|Sàrl|SARL|Sagl|Ltd|LLC";

    private const string Date = @"(?:0?[1-9]|[12]\d|3[01])[.\/\-](?:0?[1-9]|1[0-2])[.\/\-](?:19|20)\d{2}|(?:19|20)\d{2}-\d{2}-\d{2}";

    private const string Street = @"(?:Via|Viale|Piazza|Piazzale|Corso|Vicolo|Strada|Largo|Rue|Avenue|Chemin|Route|Place|Strasse|Straße|Gasse)\s+[\p{L}'.\-]+(?:\s+[\p{L}'.\-]+){0,3}?,?\s*(?:n\.\s*)?\d{1,4}[a-zA-Z]?(?![\p{L}\p{N}])";

    private static readonly TimeSpan MatchTimeout = TimeSpan.FromSeconds(2);

    private static readonly string TypeAlternation = string.Join('|', PiiEntityTypes.All);

    private static readonly Regex IbanPattern = Rx(@"(?<![A-Z0-9])[A-Z]{2}\d{2}(?:[ ]?[A-Z0-9]){11,30}");

    private static readonly Regex AvsPattern = Rx(@"(?<![\d.])756[.\s]?\d{4}[.\s]?\d{4}[.\s]?\d{2}(?!\d)");

    private static readonly Regex UidPattern = Rx(@"(?<![\p{L}\p{N}])CHE[-\s]?\d{3}[.\s]?\d{3}[.\s]?\d{3}(?:\s?(?:MWST|TVA|IVA|HR))?(?![\p{L}\p{N}])", RegexOptions.IgnoreCase);

    private static readonly Regex CodiceFiscalePattern = Rx(@"(?<![\p{L}\p{N}])[A-Z]{6}[0-9LMNPQRSTUV]{2}[A-EHLMPR-T][0-9LMNPQRSTUV]{2}[A-Z][0-9LMNPQRSTUV]{3}[A-Z](?![\p{L}\p{N}])", RegexOptions.IgnoreCase);

    private static readonly Regex PartitaIvaPattern = Rx(@"(?<![\d.\p{L}])(?:IT\s?)?\d{11}(?!\d)", RegexOptions.IgnoreCase);

    private static readonly Regex EmailPattern = Rx(@"[\p{L}\p{N}._%+\-]+@[\p{L}\p{N}.\-]+\.[\p{L}]{2,}");

    private static readonly Regex CardPattern = Rx(@"(?<![\d])(?:\d[ \-]?){13,19}(?!\d)");

    private static readonly Regex[] PhonePatterns =
    [
        Rx(@"(?<![\w.])(?:\+|00)\d{1,3}[\s.\-]?(?:\(0\)[\s.\-]?)?\d{1,4}(?:[\s.\-]?\d{2,4}){2,4}(?!\d)"),
        Rx(@"(?<![\w.+])0[1-9]\d[\s.\-]?\d{3}[\s.\-]?\d{2}[\s.\-]?\d{2}(?!\d)"),
        Rx(@"(?<![\w.+])3\d{2}[\s.\-]?\d{6,7}(?!\d)"),
    ];

    private static readonly Regex DateOfBirthPattern = Rx(@"(?:nato|nata|nascita|geboren|geb\.|né|née|naissance|born|birth|dob)[^\d\n]{0,25}(" + Date + ")", RegexOptions.IgnoreCase);

    private static readonly Regex Ipv4Pattern = Rx(@"(?<![\d.])(?:(?:25[0-5]|2[0-4]\d|1?\d?\d)\.){3}(?:25[0-5]|2[0-4]\d|1?\d?\d)(?!\d)(?!\.\d)");

    private static readonly Regex Ipv6Pattern = Rx(@"(?<![\p{L}\p{N}:])(?:[0-9a-f]{1,4}:){3,7}[0-9a-f]{1,4}(?![\p{L}\p{N}:])", RegexOptions.IgnoreCase);

    private static readonly Regex[] AddressPatterns =
    [
        Rx(@"(?<![\p{L}\p{N}])" + Street),
        Rx(@"(?<![\p{L}\p{N}])[\p{Lu}][\p{L}\-]+(?:strasse|straße|gasse|weg|platz)\s+\d{1,4}[a-zA-Z]?(?![\p{L}\p{N}])", RegexOptions.IgnoreCase),
        Rx(@"(?<![\p{L}\p{N}])(?:CAP|NPA|PLZ|CP|CH-|I-|D-)\s?\d{4,5}(?:\s+[\p{Lu}][\p{L}\-]+)?"),
    ];

    private static readonly Regex SalutedPersonPattern = Rx(@"(?<![\p{L}])(?:" + Salutations + @")\s+([\p{Lu}][\p{L}'\-]+(?:\s+[\p{Lu}][\p{L}'\-]+){0,2})");

    private static readonly Regex CompanyNamePattern = Rx(@"(?<![\p{L}\p{N}])((?:[\p{Lu}][\p{L}&'\-]*\s+){1,3}(?:" + CompanyForms + @"))(?![\p{L}\p{N}])");

    private static readonly Regex BracketedPlaceholderPattern = Rx(@"\\?\[\s*(" + TypeAlternation + @")[_\s\-]?(\d+)\s*\\?\]", RegexOptions.IgnoreCase);

    private static readonly Regex BarePlaceholderPattern = Rx(@"(?<![\p{L}\p{N}_\[])(" + TypeAlternation + @")_(\d+)(?![\p{L}\p{N}_\]])", RegexOptions.IgnoreCase);

    private static readonly Regex PlaceholderPattern = Rx(@"\[(?:" + TypeAlternation + @")_\d+\]");

    private static readonly Regex WhitespacePattern = Rx(@"\s+");

    /// <summary>Finds every personal datum, resolves the overlaps (the more specific identifier wins) and returns them by position.</summary>
    /// <param name="text">The text.</param>
    /// <param name="options">What to look for.</param>
    /// <returns>The entities, by position.</returns>
    public static IReadOnlyList<DetectedEntity> Detect(string text, RedactionOptions options)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(options);
        if (string.IsNullOrWhiteSpace(text))
        {
            return [];
        }

        var candidates = new List<DetectedEntity>();
        foreach (var type in PiiEntityTypes.All.Where(options.Detects))
        {
            candidates.AddRange(CandidatesOf(type, text, options));
            if (options.CustomPatterns.TryGetValue(type, out var patterns))
            {
                candidates.AddRange(patterns.Select(PcrePattern.TryParse).OfType<Regex>().SelectMany(regex => MatchAll(regex, text, type, 0)));
            }
        }

        return ResolveOverlaps(candidates);
    }

    /// <summary>Pseudonymises a text: the same normalised value always maps to the same placeholder.</summary>
    /// <param name="text">The text.</param>
    /// <param name="options">What to look for.</param>
    /// <returns>The redacted text, the mapping and the counts.</returns>
    public static RedactionResult Redact(string text, RedactionOptions options)
    {
        var entities = Detect(text, options);
        var tokens = new Dictionary<string, string>(StringComparer.Ordinal);
        var counters = new Dictionary<string, int>(StringComparer.Ordinal);
        var mapping = new Dictionary<string, string>(StringComparer.Ordinal);
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        var redacted = new StringBuilder();
        var cursor = 0;
        foreach (var entity in entities)
        {
            var key = entity.Type + "|" + Normalise(entity);
            if (!tokens.TryGetValue(key, out var token))
            {
                counters[entity.Type] = counters.GetValueOrDefault(entity.Type) + 1;
                token = string.Create(CultureInfo.InvariantCulture, $"[{entity.Type}_{counters[entity.Type]}]");
                tokens[key] = token;
                mapping[token] = entity.Value;
            }

            counts[entity.Type] = counts.GetValueOrDefault(entity.Type) + 1;
            _ = redacted.Append(text, cursor, entity.Start - cursor).Append(token);
            cursor = entity.End;
        }

        _ = redacted.Append(text, cursor, text.Length - cursor);
        return new RedactionResult(text, redacted.ToString(), mapping, counts, entities);
    }

    /// <summary>
    /// Puts the original values back into a text that contains placeholders. Placeholders a model wrapped in markdown, escaped,
    /// spaced, lower-cased or wrote without brackets are restored too; unknown ones stay as they are.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <param name="mapping">The placeholder and its original value.</param>
    /// <returns>The text with the original values.</returns>
    public static string Rehydrate(string text, IReadOnlyDictionary<string, string> mapping)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(mapping);
        if (mapping.Count == 0 || text.Length == 0)
        {
            return text;
        }

        string Restore(Match match) =>
            mapping.TryGetValue("[" + match.Groups[1].Value.ToUpperInvariant() + "_" + match.Groups[2].Value + "]", out var original) ? original : match.Value;

        return BarePlaceholderPattern.Replace(BracketedPlaceholderPattern.Replace(text, Restore), Restore);
    }

    /// <summary>Finds the placeholders still present in a text (to tell a model answered with tokens the mapping does not know).</summary>
    /// <param name="text">The text.</param>
    /// <returns>The distinct placeholders.</returns>
    public static IReadOnlyList<string> PlaceholdersIn(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return [.. PlaceholderPattern.Matches(text).Select(m => m.Value).Distinct(StringComparer.Ordinal)];
    }

    private static Regex Rx(string pattern, RegexOptions options = RegexOptions.None) => new(pattern, options | RegexOptions.CultureInvariant, MatchTimeout);

    private static IEnumerable<DetectedEntity> CandidatesOf(string type, string text, RedactionOptions options) => type switch
    {
        PiiEntityTypes.Iban => Ibans(text),
        PiiEntityTypes.Avs => MatchAll(AvsPattern, text, type, 0, PiiChecksums.AvsValid),
        PiiEntityTypes.Uid => MatchAll(UidPattern, text, type, 0),
        PiiEntityTypes.Cf => MatchAll(CodiceFiscalePattern, text, type, 0, PiiChecksums.CodiceFiscaleValid),
        PiiEntityTypes.Piva => MatchAll(PartitaIvaPattern, text, type, 0, PiiChecksums.PartitaIvaValid),
        PiiEntityTypes.Email => MatchAll(EmailPattern, text, type, 0),
        PiiEntityTypes.Phone => PhonePatterns.SelectMany(regex => MatchAll(regex, text, type, 0, IsPhoneLength)),
        PiiEntityTypes.Card => MatchAll(CardPattern, text, type, 0, PiiChecksums.LuhnValid),
        PiiEntityTypes.Dob => MatchAll(DateOfBirthPattern, text, type, 1),
        PiiEntityTypes.Ip => [.. MatchAll(Ipv4Pattern, text, type, 0), .. MatchAll(Ipv6Pattern, text, type, 0)],
        PiiEntityTypes.Addr => AddressPatterns.SelectMany(regex => MatchAll(regex, text, type, 0)),
        PiiEntityTypes.Per => Persons(text, options),
        PiiEntityTypes.Org => Organizations(text, options),
        _ => [],
    };

    private static bool IsPhoneLength(string value)
    {
        var digits = value.Count(char.IsAsciiDigit);
        return digits is >= 9 and <= 15;
    }

    private static List<DetectedEntity> Ibans(string text)
    {
        var found = new List<DetectedEntity>();
        foreach (var candidate in Matches(IbanPattern, text))
        {
            var compact = new string([.. candidate.Value.Where(c => !char.IsWhiteSpace(c))]);
            var wanted = IbanLengths(compact, PiiChecksums.IbanLength(compact[..2])).FirstOrDefault(w => w <= compact.Length && PiiChecksums.IbanValid(compact[..w]));
            if (wanted > 0)
            {
                var end = OffsetAfterCharacters(candidate.Value, wanted);
                found.Add(new DetectedEntity(PiiEntityTypes.Iban, candidate.Value[..end], candidate.Index, candidate.Index + end));
            }
        }

        return found;
    }

    private static IEnumerable<int> IbanLengths(string compact, int? known)
    {
        if (known is { } length)
        {
            return [length];
        }

        var longest = Math.Min(34, compact.Length);
        return Enumerable.Range(0, Math.Max(0, longest - 14)).Select(i => longest - i);
    }

    private static int OffsetAfterCharacters(string text, int count)
    {
        var seen = 0;
        for (var i = 0; i < text.Length; i++)
        {
            seen += char.IsWhiteSpace(text[i]) ? 0 : 1;
            if (seen == count)
            {
                return i + 1;
            }
        }

        return text.Length;
    }

    private static List<DetectedEntity> Persons(string text, RedactionOptions options)
    {
        var found = DictionaryMatches(text, options.Persons, PiiEntityTypes.Per);
        var known = found.ToList();
        found.AddRange(MatchAll(SalutedPersonPattern, text, PiiEntityTypes.Per, 1).Where(candidate => !known.Exists(candidate.Overlaps)));
        return found;
    }

    private static List<DetectedEntity> Organizations(string text, RedactionOptions options)
    {
        var found = DictionaryMatches(text, options.Organizations, PiiEntityTypes.Org);
        var known = found.ToList();

        // A name of the dictionary is exact: a longer guess around it (a leading "Fattura") must not swallow it.
        found.AddRange(MatchAll(CompanyNamePattern, text, PiiEntityTypes.Org, 1).Where(candidate => !known.Exists(candidate.Overlaps)));
        return found;
    }

    private static List<DetectedEntity> DictionaryMatches(string text, IReadOnlyList<string> names, string type)
    {
        var clean = names
            .Select(name => WhitespacePattern.Replace(name, " ").Trim())
            .Where(name => name.Length >= 3)
            .Distinct(StringComparer.Ordinal)
            .ToList();
        var found = new List<DetectedEntity>();
        foreach (var chunk in clean.Chunk(200))
        {
            var alternatives = string.Join('|', chunk.OrderByDescending(name => name.Length).Select(name => string.Join(@"\s+", name.Split(' ').Select(Regex.Escape))));
            var regex = Rx($"(?<![{NameChars}])(?:{alternatives})(?![{NameChars}])", RegexOptions.IgnoreCase);
            found.AddRange(MatchAll(regex, text, type, 0));
        }

        return found;
    }

    private static List<DetectedEntity> MatchAll(Regex regex, string text, string type, int group, Func<string, bool>? validator = null)
    {
        var found = new List<DetectedEntity>();
        foreach (var match in Matches(regex, text))
        {
            var captured = match.Groups[group];
            var value = captured.Value.TrimEnd();
            if (!captured.Success || value.Length == 0 || (validator is not null && !validator(value)))
            {
                continue;
            }

            found.Add(new DetectedEntity(type, value, captured.Index, captured.Index + value.Length));
        }

        return found;
    }

    private static List<Match> Matches(Regex regex, string text)
    {
        try
        {
            return [.. regex.Matches(text).Cast<Match>()];
        }
        catch (RegexMatchTimeoutException)
        {
            return [];
        }
    }

    private static List<DetectedEntity> ResolveOverlaps(List<DetectedEntity> candidates)
    {
        var ordered = candidates
            .OrderByDescending(c => PiiEntityTypes.Priority(c.Type))
            .ThenByDescending(c => c.Length)
            .ThenBy(c => c.Start);
        var accepted = new List<DetectedEntity>();
        foreach (var candidate in ordered)
        {
            if (!accepted.Exists(candidate.Overlaps))
            {
                accepted.Add(candidate);
            }
        }

        return [.. accepted.OrderBy(e => e.Start)];
    }

    private static string Normalise(DetectedEntity entity)
    {
        var value = entity.Value;
        return entity.Type switch
        {
            PiiEntityTypes.Iban or PiiEntityTypes.Cf or PiiEntityTypes.Uid => new string([.. value.Where(c => !char.IsWhiteSpace(c) && c is not ('.' or '-'))]).ToUpperInvariant(),
            PiiEntityTypes.Piva => new string([.. (value.Trim().StartsWith("IT", StringComparison.OrdinalIgnoreCase) ? value.Trim()[2..] : value.Trim()).Where(c => !char.IsWhiteSpace(c))]).ToUpperInvariant(),
            PiiEntityTypes.Avs or PiiEntityTypes.Card or PiiEntityTypes.Phone => new string([.. value.Where(char.IsAsciiDigit)]),
            PiiEntityTypes.Email => value.ToLowerInvariant(),
            _ => WhitespacePattern.Replace(value, " ").ToLowerInvariant(),
        };
    }
}
