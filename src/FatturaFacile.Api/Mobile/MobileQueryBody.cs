// <copyright file="MobileQueryBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Api.Mobile;

/// <summary>
/// Turns the parameters of a query string into a JSON object, so that they are read and type-checked by the same field reader as
/// the JSON bodies.
/// </summary>
public static class MobileQueryBody
{
    /// <summary>Reads the named parameters of a query string.</summary>
    /// <param name="query">The query string.</param>
    /// <param name="names">The parameters to read; the ones that are absent stay absent.</param>
    /// <returns>A JSON object with the text of each parameter that was sent.</returns>
    public static JsonElement Read(IQueryCollection query, params string[] names)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(names);
        var fields = new Dictionary<string, object?>(StringComparer.Ordinal);
        foreach (var name in names)
        {
            if (query.TryGetValue(name, out var values))
            {
                fields[name] = values.ToString();
            }
        }

        return JsonSerializer.SerializeToElement(fields);
    }
}
