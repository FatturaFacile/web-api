// <copyright file="EbillDetails.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.SwissEbill.Common;

/// <summary>
/// Builds the free data of a transmission event.
/// </summary>
public static class EbillDetails
{
    /// <summary>
    /// Builds a map of JSON values.
    /// </summary>
    /// <param name="entries">The names and values.</param>
    /// <returns>The map.</returns>
    public static IReadOnlyDictionary<string, JsonElement> Of(params ReadOnlySpan<(string Name, object? Value)> entries)
    {
        var map = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        foreach (var (name, value) in entries)
        {
            map[name] = JsonSerializer.SerializeToElement(value);
        }

        return map;
    }
}
