// <copyright file="QueryCatalogue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;

namespace FatturaFacile.Application.Assistant.Catalogue;

/// <summary>
/// The closed list of queries the assistant can run. A new question requires a new reviewed
/// <see cref="ICatalogueQuery"/> implementation registered here, nothing else.
/// </summary>
/// <param name="queries">The registered catalogue queries.</param>
public sealed class QueryCatalogue(IEnumerable<ICatalogueQuery> queries)
{
    private readonly IReadOnlyList<ICatalogueQuery> _queries = [.. queries];

    /// <summary>
    /// Validates and extracts only declared integer parameters within their configured bounds.
    /// Any missing, non-integer, or out-of-bounds value falls back to the declared default.
    /// </summary>
    /// <param name="query">The target catalogue query.</param>
    /// <param name="raw">The raw parameter dictionary.</param>
    /// <returns>The validated integer parameters.</returns>
    public static IReadOnlyDictionary<string, int> ValidateParameters(
        ICatalogueQuery query,
        IReadOnlyDictionary<string, object?>? raw)
    {
        ArgumentNullException.ThrowIfNull(query);
        var result = new Dictionary<string, int>(StringComparer.Ordinal);

        foreach (var (name, rule) in query.Parameters)
        {
            object? value = null;
            if (raw is not null)
            {
                _ = raw.TryGetValue(name, out value);
            }

            result[name] = TryParseInt(value, out var parsed) && parsed >= rule.Min && parsed <= rule.Max
                ? parsed
                : rule.Default;
        }

        return result;
    }

    /// <summary>
    /// Gets all registered catalogue queries.
    /// </summary>
    /// <returns>The list of catalogue queries.</returns>
    public IReadOnlyList<ICatalogueQuery> All() => _queries;

    /// <summary>
    /// Finds a catalogue query by its stable key.
    /// </summary>
    /// <param name="key">The query key.</param>
    /// <returns>The matching query, or <see langword="null"/> when not found.</returns>
    public ICatalogueQuery? Find(string? key) =>
        string.IsNullOrEmpty(key)
            ? null
            : _queries.FirstOrDefault(q => string.Equals(q.Key, key, StringComparison.Ordinal));

    private static bool TryParseInt(object? value, out int result)
    {
        if (value is int i)
        {
            result = i;
            return true;
        }

        if (value is long l and >= int.MinValue and <= int.MaxValue)
        {
            result = (int)l;
            return true;
        }

        if (value is string s && s.Length > 0 && s.All(char.IsAsciiDigit))
        {
            return int.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out result);
        }

        if (value is JsonElement je)
        {
            if (je.ValueKind == JsonValueKind.Number)
            {
                return je.TryGetInt32(out result);
            }

            if (je.ValueKind == JsonValueKind.String)
            {
                var text = je.GetString();
                if (!string.IsNullOrEmpty(text) && text.All(char.IsAsciiDigit))
                {
                    return int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out result);
                }
            }
        }

        result = 0;
        return false;
    }
}
