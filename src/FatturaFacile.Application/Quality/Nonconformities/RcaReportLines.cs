// <copyright file="RcaReportLines.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Flattens the content of a root cause analysis into report lines, one per top level section.</summary>
public static class RcaReportLines
{
    /// <summary>Gets the lines of a content document.</summary>
    /// <param name="content">The content as JSON.</param>
    /// <returns>The lines of the sections that hold text.</returns>
    public static IEnumerable<string> Of(string content)
    {
        ArgumentNullException.ThrowIfNull(content);
        var lines = new List<string>();
        foreach (var (name, value) in JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(content)!)
        {
            if (value.ValueKind == JsonValueKind.Object && string.Equals(name, "categories", StringComparison.Ordinal))
            {
                foreach (var (category, causes) in value.Deserialize<Dictionary<string, JsonElement>>()!)
                {
                    Add(lines, category, causes);
                }
            }
            else
            {
                Add(lines, name, value);
            }
        }

        return lines;
    }

    private static void Add(List<string> lines, string name, JsonElement value)
    {
        var texts = new List<string>();
        Collect(texts, value);
        if (texts.Count > 0)
        {
            lines.Add($"  {name}: {string.Join("; ", texts)}");
        }
    }

    private static void Collect(List<string> texts, JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Object)
        {
            foreach (var child in value.Deserialize<Dictionary<string, JsonElement>>()!.Values)
            {
                Collect(texts, child);
            }
        }
        else if (value.ValueKind == JsonValueKind.Array)
        {
            for (var index = 0; index < value.GetArrayLength(); index++)
            {
                Collect(texts, value[index]);
            }
        }
        else if (value.ValueKind == JsonValueKind.String && value.GetString() is { Length: > 0 } text)
        {
            texts.Add(text);
        }
    }
}
