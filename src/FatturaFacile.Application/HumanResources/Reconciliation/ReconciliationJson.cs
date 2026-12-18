// <copyright file="ReconciliationJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Encodings.Web;
using System.Text.Json;

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>Writes and reads the JSON of the snapshots and exports of the payroll reconciliation.</summary>
public static class ReconciliationJson
{
    private static readonly JsonSerializerOptions Compact = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        PropertyNameCaseInsensitive = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private static readonly JsonSerializerOptions Indented = new(Compact) { WriteIndented = true };

    /// <summary>Writes a value as compact JSON.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The JSON.</returns>
    public static string Write(object value) => JsonSerializer.Serialize(value, Compact);

    /// <summary>Writes a value as indented JSON.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The JSON.</returns>
    public static string WriteIndented(object value) => JsonSerializer.Serialize(value, Indented);

    /// <summary>Reads a value, or the default one when the JSON is missing.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="json">The JSON.</param>
    /// <returns>The value.</returns>
    public static T? Read<T>(string? json) => string.IsNullOrWhiteSpace(json) ? default : JsonSerializer.Deserialize<T>(json, Compact);
}
