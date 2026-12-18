// <copyright file="AttAnomalyJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Attendance;

namespace FatturaFacile.Application.Attendance;

/// <summary>Writes and reads the findings of a timesheet, which are stored as JSON.</summary>
public static class AttAnomalyJson
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    /// <summary>Writes findings.</summary>
    /// <param name="anomalies">The findings.</param>
    /// <returns>The JSON text.</returns>
    public static string Write(IEnumerable<AttLaborAnomaly> anomalies)
    {
        ArgumentNullException.ThrowIfNull(anomalies);
        return JsonSerializer.Serialize(anomalies.Select(a => new Stored(a.Code, a.Severity, a.Params)).ToList());
    }

    /// <summary>Reads findings.</summary>
    /// <param name="json">The JSON text.</param>
    /// <returns>The findings, empty without text.</returns>
    public static IReadOnlyList<AttAnomalyDto> Read(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        var stored = JsonSerializer.Deserialize<List<Stored>>(json, Options) ?? [];
        return [.. stored.Select(a => new AttAnomalyDto { Code = a.Code, Severity = a.Severity, Params = a.Params ?? new Dictionary<string, object>(StringComparer.Ordinal) })];
    }

    /// <summary>Reads the codes of the findings.</summary>
    /// <param name="json">The JSON text.</param>
    /// <returns>The codes.</returns>
    public static IReadOnlyList<string> Codes(string? json) => [.. Read(json).Select(a => a.Code)];

    private sealed record Stored(string Code, string Severity, IReadOnlyDictionary<string, object>? Params);
}
