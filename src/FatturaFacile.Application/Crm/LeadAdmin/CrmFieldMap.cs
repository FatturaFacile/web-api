// <copyright file="CrmFieldMap.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>The stored form of a field mapping.</summary>
public static class CrmFieldMap
{
    /// <summary>Reads a mapping.</summary>
    /// <param name="json">The JSON.</param>
    /// <returns>The mapping.</returns>
    public static IReadOnlyDictionary<string, string> Read(string? json) =>
        (string.IsNullOrEmpty(json) ? null : JsonSerializer.Deserialize<Dictionary<string, string>>(json)) ?? [with(StringComparer.Ordinal)];

    /// <summary>Writes a mapping.</summary>
    /// <param name="map">The mapping.</param>
    /// <returns>The JSON, or null when empty.</returns>
    public static string? Write(IReadOnlyDictionary<string, string>? map) => map is not { Count: > 0 } ? null : JsonSerializer.Serialize(map);
}
