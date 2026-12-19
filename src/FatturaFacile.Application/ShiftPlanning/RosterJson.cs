// <copyright file="RosterJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Reads and writes the JSON columns of the roster tables.</summary>
public static class RosterJson
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    private static readonly IReadOnlyDictionary<string, string> NoNames = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Writes the findings of a shift.</summary>
    /// <param name="issues">The findings.</param>
    /// <returns>The JSON array.</returns>
    public static string WriteIssues(IReadOnlyList<RosterIssue> issues) => JsonSerializer.Serialize(issues, Options);

    /// <summary>Reads the findings of a shift.</summary>
    /// <param name="json">The JSON array, or null.</param>
    /// <returns>The findings; empty when the column is empty or unreadable.</returns>
    public static IReadOnlyList<RosterIssue> ReadIssues(string? json) =>
        Read<List<RosterIssue>>(json) ?? [];

    /// <summary>Writes the surcharge breakdown of a shift.</summary>
    /// <param name="surcharges">The breakdown.</param>
    /// <returns>The JSON object.</returns>
    public static string WriteSurcharges(RosterSurcharges surcharges) => JsonSerializer.Serialize(surcharges, Options);

    /// <summary>Reads the surcharge breakdown of a shift.</summary>
    /// <param name="json">The JSON object, or null.</param>
    /// <returns>The breakdown; an empty one when the column is empty or unreadable.</returns>
    public static RosterSurcharges ReadSurcharges(string? json) =>
        Read<RosterSurcharges>(json) ?? RosterSurcharges.None();

    /// <summary>Writes the name of a template per language.</summary>
    /// <param name="names">The names by language code.</param>
    /// <returns>The JSON object.</returns>
    public static string WriteNames(IReadOnlyDictionary<string, string> names) => JsonSerializer.Serialize(names, Options);

    /// <summary>Reads the name of a template per language.</summary>
    /// <param name="json">The JSON object, or null.</param>
    /// <returns>The names by language code.</returns>
    public static IReadOnlyDictionary<string, string> ReadNames(string? json) =>
        Read<Dictionary<string, string>>(json) ?? NoNames;

    private static T? Read<T>(string? json)
        where T : class
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<T>(json, Options);
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
