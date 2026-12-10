// <copyright file="AuditMetadata.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Reports.Common;

/// <summary>
/// Builds the JSON details of an audit trail entry.
/// </summary>
public static class AuditMetadata
{
    /// <summary>Converts plain values to the JSON map the audit trail stores.</summary>
    /// <param name="values">The values by name.</param>
    /// <returns>The map.</returns>
    public static IReadOnlyDictionary<string, JsonElement> From(IReadOnlyDictionary<string, object?> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        return values.ToDictionary(pair => pair.Key, pair => JsonSerializer.SerializeToElement(pair.Value), StringComparer.Ordinal);
    }
}
