// <copyright file="InventoryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Reads the typed filters of the inventory list endpoints from the query string.
/// </summary>
public static class InventoryQuery
{
    /// <summary>
    /// Reads an optional UUID filter.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <param name="name">The parameter name.</param>
    /// <returns>The UUID (null when absent or blank) and whether the client sent the filter.</returns>
    /// <exception cref="FieldRuleViolationException">The value is not a UUID.</exception>
    public static (Guid? Value, bool Requested) Uuid(IQueryCollection query, string name)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(name);
        var raw = Text(query, name);
        if (raw is null)
        {
            return (null, false);
        }

        return System.Guid.TryParseExact(raw, "D", out var id)
            ? (id, true)
            : throw new FieldRuleViolationException(
                "invalid_uuid",
                name,
                $"The {name.Replace('_', ' ')} field must be a valid UUID.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["attribute"] = name.Replace('_', ' ') });
    }

    /// <summary>
    /// Reads an optional text filter.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <param name="name">The parameter name.</param>
    /// <returns>The trimmed value, or null when absent or blank.</returns>
    public static string? Text(IQueryCollection query, string name)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(name);
        var raw = query[name].ToString().Trim();
        return raw.Length == 0 ? null : raw;
    }

    /// <summary>
    /// Reads an optional whole-number filter.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <param name="name">The parameter name.</param>
    /// <returns>The number, or <see langword="null"/> when absent or blank.</returns>
    /// <exception cref="FieldRuleViolationException">The value is not a whole number.</exception>
    public static int? WholeNumber(IQueryCollection query, string name)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(name);
        var raw = Text(query, name);
        return raw is null ? null : ParseWhole(raw, name);
    }

    /// <summary>
    /// Reads an optional boolean filter the way the legacy API does: "1", "true", "on" and "yes" are true, any other sent value is
    /// false.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <param name="name">The parameter name.</param>
    /// <returns>The flag, or <see langword="null"/> when the client did not send the parameter.</returns>
    public static bool? Boolean(IQueryCollection query, string name)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(name);
        if (!query.ContainsKey(name))
        {
            return null;
        }

        var raw = query[name].ToString().Trim();
        return raw.Equals("1", StringComparison.Ordinal)
            || raw.Equals("true", StringComparison.OrdinalIgnoreCase)
            || raw.Equals("on", StringComparison.OrdinalIgnoreCase)
            || raw.Equals("yes", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Turns the query string into a JSON object of text values, so that the query can be read like a request body.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The JSON object.</returns>
    public static JsonElement AsObject(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return JsonSerializer.SerializeToElement(query.ToDictionary(pair => pair.Key, pair => pair.Value.ToString(), StringComparer.Ordinal));
    }

    private static int ParseWhole(string raw, string name) =>
        int.TryParse(raw, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var number)
            ? number
            : throw new FieldRuleViolationException(
                "invalid_integer",
                name,
                $"The {name.Replace('_', ' ')} field must be an integer.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["attribute"] = name.Replace('_', ' ') });
}
