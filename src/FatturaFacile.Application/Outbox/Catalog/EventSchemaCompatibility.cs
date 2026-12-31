// <copyright file="EventSchemaCompatibility.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace FatturaFacile.Application.Outbox.Catalog;

/// <summary>
/// Compares a published JSON Schema with a candidate for the same event type and version. A published version is immutable:
/// only annotations may change, and every other difference needs a new version.
/// </summary>
public static class EventSchemaCompatibility
{
    private static readonly string[] Annotations = ["$comment", "title", "description", "examples"];

    private static readonly string[] SchemaMaps = ["properties", "patternProperties", "$defs", "definitions", "dependentSchemas"];

    /// <summary>Lists what differs apart from annotations.</summary>
    /// <param name="publishedJson">The published schema.</param>
    /// <param name="candidateJson">The candidate schema.</param>
    /// <returns>One line per breaking change; empty when the candidate is compatible.</returns>
    public static IReadOnlyList<string> FindBreakingChanges(string publishedJson, string candidateJson)
    {
        using var published = JsonDocument.Parse(publishedJson);
        using var candidate = JsonDocument.Parse(candidateJson);
        var changes = new List<string>();
        CompareSchema(published.RootElement, candidate.RootElement, "$", changes);
        return changes;
    }

    private static void CompareSchema(JsonElement before, JsonElement after, string path, List<string> changes)
    {
        if (before.ValueKind != JsonValueKind.Object || after.ValueKind != JsonValueKind.Object)
        {
            if (!JsonElement.DeepEquals(before, after))
            {
                changes.Add($"{path}: schema changed");
            }

            return;
        }

        foreach (var keyword in Names(before, after).Where(n => !Annotations.Contains(n, StringComparer.Ordinal)))
        {
            var had = before.TryGetProperty(keyword, out var old);
            var has = after.TryGetProperty(keyword, out var next);
            if (SchemaMaps.Contains(keyword, StringComparer.Ordinal))
            {
                CompareMap(had ? old : null, has ? next : null, $"{path}.{keyword}", changes);
            }
            else if (string.Equals(keyword, "required", StringComparison.Ordinal))
            {
                CompareSet(had ? old : null, has ? next : null, path, "required field removed", "required field added", changes);
            }
            else if (!had || !has)
            {
                changes.Add($"{path}: constraint '{keyword}' {(had ? "removed" : "added")}");
            }
            else if (string.Equals(keyword, "enum", StringComparison.Ordinal))
            {
                CompareSet(old, next, path, "enum narrowed, removed value", "enum widened, added value", changes);
            }
            else if (old.ValueKind == JsonValueKind.Object && next.ValueKind == JsonValueKind.Object)
            {
                CompareSchema(old, next, $"{path}.{keyword}", changes);
            }
            else if (!JsonElement.DeepEquals(old, next))
            {
                changes.Add(string.Equals(keyword, "type", StringComparison.Ordinal)
                    ? $"{path}: type changed from {old.GetRawText()} to {next.GetRawText()}"
                    : $"{path}: constraint '{keyword}' changed");
            }
            else
            {
                // Unchanged keyword.
            }
        }
    }

    private static void CompareMap(JsonElement? before, JsonElement? after, string path, List<string> changes)
    {
        foreach (var name in Names(before, after))
        {
            JsonElement old = default;
            JsonElement next = default;
            var had = before?.TryGetProperty(name, out old) == true;
            var has = after?.TryGetProperty(name, out next) == true;
            if (had && has)
            {
                CompareSchema(old, next, $"{path}.{name}", changes);
            }
            else
            {
                changes.Add($"{path}: property '{name}' {(had ? "removed" : "added")}");
            }
        }
    }

    private static void CompareSet(JsonElement? before, JsonElement? after, string path, string removed, string added, List<string> changes)
    {
        var old = Values(before);
        var next = Values(after);
        changes.AddRange(old.Except(next, StringComparer.Ordinal).Select(v => $"{path}: {removed} {v}"));
        changes.AddRange(next.Except(old, StringComparer.Ordinal).Select(v => $"{path}: {added} {v}"));
    }

    private static List<string> Names(JsonElement? before, JsonElement? after) =>
    [
        .. Properties(before).Concat(Properties(after)).Distinct(StringComparer.Ordinal),
    ];

    [SuppressMessage("IDisposableAnalyzers.Correctness", "IDISP004:Don't ignore created IDisposable", Justification = "The JSON enumerators hold nothing to release; foreach and LINQ dispose them.")]
    private static List<string> Properties(JsonElement? element)
    {
        var names = new List<string>();
        if (element is { ValueKind: JsonValueKind.Object } value)
        {
            foreach (var property in value.EnumerateObject())
            {
                names.Add(property.Name);
            }
        }

        return names;
    }

    [SuppressMessage("IDisposableAnalyzers.Correctness", "IDISP004:Don't ignore created IDisposable", Justification = "The JSON enumerators hold nothing to release; foreach and LINQ dispose them.")]
    private static List<string> Values(JsonElement? element) =>
        element is { ValueKind: JsonValueKind.Array } array ? [.. array.EnumerateArray().Select(v => v.GetRawText())] : [];
}
