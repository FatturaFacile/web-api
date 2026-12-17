// <copyright file="SignalStateMap.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.ManufacturingEdge.SignalMaps;

/// <summary>Reads the stored raw value to state map.</summary>
public static class SignalStateMap
{
    /// <summary>Parses the stored JSON.</summary>
    /// <param name="json">The JSON.</param>
    /// <returns>The map, or null.</returns>
    public static IReadOnlyDictionary<string, string>? Read(string? json) =>
        string.IsNullOrEmpty(json) ? null : JsonSerializer.Deserialize<Dictionary<string, string>>(json);
}
