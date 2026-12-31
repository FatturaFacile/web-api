// <copyright file="EventSchemaDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>One JSON Schema of the event catalog.</summary>
/// <param name="EventType">The "x-event-type" of the schema.</param>
/// <param name="Version">The "x-event-version" of the schema.</param>
/// <param name="Json">The document.</param>
public sealed record EventSchemaDocument(string EventType, int Version, string Json)
{
    /// <summary>The keyword that names the event type.</summary>
    public const string EventTypeKeyword = "x-event-type";

    /// <summary>The keyword that numbers the version.</summary>
    public const string VersionKeyword = "x-event-version";

    /// <summary>The logical name prefix of the schemas embedded in this assembly.</summary>
    public const string ResourcePrefix = "FatturaFacile.Infrastructure.Seeding.events.";

    /// <summary>Reads the identity of a schema.</summary>
    /// <param name="json">The document.</param>
    /// <returns>The schema.</returns>
    /// <exception cref="FormatException">The document is not a JSON object with an event type and a positive version.</exception>
    public static EventSchemaDocument Parse(string json)
    {
        try
        {
            using var document = JsonDocument.Parse(json);
            if (Identity(document.RootElement) is (var type, var version))
            {
                return new EventSchemaDocument(type, version, json);
            }
        }
        catch (JsonException exception)
        {
            throw new FormatException("An event schema is not valid JSON.", exception);
        }

        throw new FormatException($"An event schema needs '{EventTypeKeyword}' and a positive '{VersionKeyword}'.");
    }

    /// <summary>Reads the schemas embedded in this assembly, by type and version.</summary>
    /// <returns>The schemas.</returns>
    public static IReadOnlyList<EventSchemaDocument> ReadEmbedded()
    {
        var assembly = typeof(EventSchemaDocument).Assembly;
        var documents = new List<EventSchemaDocument>();
        foreach (var name in assembly.GetManifestResourceNames().Where(n => n.StartsWith(ResourcePrefix, StringComparison.Ordinal)))
        {
            using var stream = assembly.GetManifestResourceStream(name)!;
            using var reader = new StreamReader(stream);
            documents.Add(Parse(reader.ReadToEnd()));
        }

        return [.. documents.OrderBy(d => d.EventType, StringComparer.Ordinal).ThenBy(d => d.Version)];
    }

    private static (string EventType, int Version)? Identity(JsonElement root)
    {
        if (root.ValueKind != JsonValueKind.Object
            || !root.TryGetProperty(EventTypeKeyword, out var type)
            || !root.TryGetProperty(VersionKeyword, out var version))
        {
            return null;
        }

        if (type.ValueKind != JsonValueKind.String || version.ValueKind != JsonValueKind.Number)
        {
            return null;
        }

        var name = type.GetString();
        return !string.IsNullOrWhiteSpace(name) && version.TryGetInt32(out var number) && number > 0 ? (name, number) : null;
    }
}
