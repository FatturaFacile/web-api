// <copyright file="MigrationColumnDetector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Proposes which column feeds which field, from a saved template, the headers and sample values.</summary>
public static partial class MigrationColumnDetector
{
    [GeneratedRegex(@"^\d{2}\.\d{2}\.\d{4}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex DottedDate { get; }

    [GeneratedRegex(@"^\d{2}/\d{2}/\d{4}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex SlashedDate { get; }

    [GeneratedRegex(@"^\d{4}-\d{2}-\d{2}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex IsoDate { get; }

    [GeneratedRegex(@"^\d{1,3}(?:'\d{3})+\.\d{2}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex SwissAmount { get; }

    [GeneratedRegex(@"^\d{1,3}(?:\.\d{3})+,\d{2}$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ItalianAmount { get; }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex EmailPattern { get; }

    [GeneratedRegex(@"^CHE[\s.\-]?\d{3}[\s.\-]?\d{3}[\s.\-]?\d{3}", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase, matchTimeoutMilliseconds: 1000)]
    private static partial Regex UidPattern { get; }

    [GeneratedRegex(@"^[A-Z]{2}\d{2}[A-Z0-9]{11,30}$", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase, matchTimeoutMilliseconds: 1000)]
    private static partial Regex IbanPattern { get; }

    /// <summary>Maps the fields of an entity.</summary>
    /// <param name="entity">The entity.</param>
    /// <param name="headers">The columns of the file.</param>
    /// <param name="samples">The first rows.</param>
    /// <param name="template">The saved mapping, if any.</param>
    /// <returns>The mapping of every field.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "MA0016:Prefer using collection abstraction instead of implementation", Justification = "The result is stored as is.")]
    public static Dictionary<string, MigrationColumnMapping> Detect(
        string entity,
        IReadOnlyList<string> headers,
        IReadOnlyList<IReadOnlyDictionary<string, string>> samples,
        IReadOnlyDictionary<string, MigrationColumnMapping>? template)
    {
        ArgumentNullException.ThrowIfNull(headers);
        ArgumentNullException.ThrowIfNull(samples);
        var normalized = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var header in headers)
        {
            _ = normalized.TryAdd(Key(header), header);
        }

        var result = new Dictionary<string, MigrationColumnMapping>(StringComparer.Ordinal);
        foreach (var field in MigrationSchema.Of(entity))
        {
            var mapping = new MigrationColumnMapping { Required = field.Required };
            var saved = template?.GetValueOrDefault(field.Field);
            mapping.DefaultValue = saved?.DefaultValue;
            if (saved?.SourceColumn is { Length: > 0 } column && normalized.TryGetValue(Key(column), out var fromTemplate))
            {
                (mapping.SourceColumn, mapping.Confidence) = (fromTemplate, headers.Contains(column, StringComparer.Ordinal) ? 1m : 0.96m);
            }
            else if (normalized.TryGetValue(Key(field.Field), out var exact))
            {
                (mapping.SourceColumn, mapping.Confidence) = (exact, 0.98m);
            }
            else if (field.Aliases.Select(Key).FirstOrDefault(normalized.ContainsKey) is { } alias)
            {
                (mapping.SourceColumn, mapping.Confidence) = (normalized[alias], 0.92m);
            }
            else if (Guess(field.Type, headers, samples) is { } guessed)
            {
                (mapping.SourceColumn, mapping.Confidence) = (guessed, 0.78m);
            }

            result[field.Field] = mapping;
        }

        return result;
    }

    /// <summary>Adjusts the date and number formats to what the sample rows show.</summary>
    /// <param name="transformations">The defaults.</param>
    /// <param name="samples">The first rows.</param>
    public static void Refine(MigrationTransformations transformations, IReadOnlyList<IReadOnlyDictionary<string, string>> samples)
    {
        ArgumentNullException.ThrowIfNull(transformations);
        ArgumentNullException.ThrowIfNull(samples);
        foreach (var value in samples.SelectMany(s => s.Values).Select(v => v.Trim()))
        {
            if (DottedDate.IsMatch(value))
            {
                transformations.DateFormat = "d.m.Y";
            }
            else if (SlashedDate.IsMatch(value))
            {
                transformations.DateFormat = "d/m/Y";
            }
            else if (IsoDate.IsMatch(value))
            {
                transformations.DateFormat = "Y-m-d";
            }

            if (SwissAmount.IsMatch(value))
            {
                (transformations.ThousandSeparator, transformations.DecimalSeparator) = ("'", ".");
            }
            else if (ItalianAmount.IsMatch(value))
            {
                (transformations.ThousandSeparator, transformations.DecimalSeparator) = (".", ",");
            }
        }
    }

    private static string? Guess(MigrationFieldType type, IReadOnlyList<string> headers, IReadOnlyList<IReadOnlyDictionary<string, string>> samples)
    {
        var patterns = new Dictionary<MigrationFieldType, Regex>
        {
            [MigrationFieldType.Email] = EmailPattern,
            [MigrationFieldType.SwissUid] = UidPattern,
            [MigrationFieldType.Iban] = IbanPattern,
            [MigrationFieldType.QrIban] = IbanPattern,
        };
        return patterns.TryGetValue(type, out var pattern)
            ? headers.FirstOrDefault(header =>
            {
                var values = samples.Select(s => s.GetValueOrDefault(header)?.Replace(" ", string.Empty, StringComparison.Ordinal)).Where(v => !string.IsNullOrEmpty(v)).ToList();
                return values.Count > 0 && values.TrueForAll(v => pattern.IsMatch(v!));
            })
            : null;
    }

    private static string Key(string value) => string.Concat(value.Where(char.IsLetterOrDigit)).ToUpperInvariant();
}
