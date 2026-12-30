// <copyright file="EventSchemaGate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Outbox.Catalog;
using FatturaFacile.Infrastructure.Persistence.Seeding;

namespace FatturaFacile.Infrastructure.Outbox;

/// <summary>
/// The check of the schema folder run by CI against the base branch: published versions are immutable, and every schema
/// follows the layout "&lt;event-type&gt;/v&lt;version&gt;.schema.json" with the members of the envelope.
/// </summary>
public static class EventSchemaGate
{
    /// <summary>The file name suffix of a schema.</summary>
    public const string FileSuffix = ".schema.json";

    private static readonly string[] EnvelopeMembers = ["event_id", "aggregate_id", "tenant_id", "occurred_at", "version", "event_type"];

    /// <summary>Checks a schema folder against the folder of the base branch.</summary>
    /// <param name="baseDirectory">The schemas of the base branch; a missing folder means nothing is published yet.</param>
    /// <param name="currentDirectory">The schemas to check.</param>
    /// <returns>One line per violation; empty when the change is accepted.</returns>
    /// <exception cref="DirectoryNotFoundException">The folder to check does not exist.</exception>
    public static IReadOnlyList<string> Check(string baseDirectory, string currentDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(baseDirectory);
        ArgumentException.ThrowIfNullOrWhiteSpace(currentDirectory);
        if (!Directory.Exists(currentDirectory))
        {
            throw new DirectoryNotFoundException($"The schema folder '{currentDirectory}' does not exist.");
        }

        var published = Files(baseDirectory);
        var current = Files(currentDirectory);
        var violations = new List<string>();
        foreach (var (name, path) in current)
        {
            var json = File.ReadAllText(path);
            var layout = LayoutViolations(name, json).ToList();
            violations.AddRange(layout);
            if (layout.Count == 0 && published.TryGetValue(name, out var before))
            {
                violations.AddRange(EventSchemaCompatibility.FindBreakingChanges(File.ReadAllText(before), json).Select(c => $"{name}: {c}"));
            }
        }

        violations.AddRange(published.Keys.Where(name => !current.ContainsKey(name)).Select(name => $"{name}: published version removed"));
        violations.AddRange(VersionViolations(published.Keys, current.Keys));
        return violations;
    }

    private static SortedDictionary<string, string> Files(string directory)
    {
        var files = new SortedDictionary<string, string>(StringComparer.Ordinal);
        if (Directory.Exists(directory))
        {
            foreach (var path in Directory.EnumerateFiles(directory, "*" + FileSuffix, SearchOption.AllDirectories))
            {
                files[Path.GetRelativePath(directory, path).Replace('\\', '/')] = path;
            }
        }

        return files;
    }

    private static (string EventType, int Version)? Identity(string name)
    {
        if (name.Split('/') is not [var type, ['v', .. var file]])
        {
            return null;
        }

        var number = file.AsSpan(0, Math.Max(0, file.Length - FileSuffix.Length));
        return int.TryParse(number, NumberStyles.None, CultureInfo.InvariantCulture, out var version) && version > 0 ? (type, version) : null;
    }

    private static IEnumerable<string> LayoutViolations(string name, string json)
    {
        if (Identity(name) is not { } identity)
        {
            yield return $"{name}: a schema is stored as <event-type>/v<version>{FileSuffix}";
            yield break;
        }

        EventSchemaDocument? document = null;
        try
        {
            document = EventSchemaDocument.Parse(json);
        }
        catch (FormatException)
        {
            // Reported below.
        }

        if (document is null)
        {
            yield return $"{name}: not a JSON Schema with '{EventSchemaDocument.EventTypeKeyword}' and '{EventSchemaDocument.VersionKeyword}'";
            yield break;
        }

        if (!string.Equals(document.EventType, identity.EventType, StringComparison.Ordinal) || document.Version != identity.Version)
        {
            yield return $"{name}: the event type and version of the document do not match its path";
        }

        using var parsed = JsonDocument.Parse(json);
        var root = parsed.RootElement;
        if (!root.TryGetProperty("type", out var type) || type.ValueKind != JsonValueKind.String || !type.ValueEquals("object"))
        {
            yield return $"{name}: the schema must describe an object";
        }

        var required = RequiredMembers(root);
        foreach (var member in EnvelopeMembers.Where(m => !required.Contains(m)))
        {
            yield return $"{name}: the envelope member '{member}' must be required";
        }
    }

    [SuppressMessage("IDisposableAnalyzers.Correctness", "IDISP004:Don't ignore created IDisposable", Justification = "The array enumerator holds nothing to release; foreach disposes it.")]
    private static HashSet<string> RequiredMembers(JsonElement root)
    {
        var members = new HashSet<string>(StringComparer.Ordinal);
        if (root.TryGetProperty("required", out var list) && list.ValueKind == JsonValueKind.Array)
        {
            foreach (var member in list.EnumerateArray())
            {
                _ = members.Add(member.ToString());
            }
        }

        return members;
    }

    /// <summary>A new version continues the numbering; it cannot fill a gap below a published one.</summary>
    /// <param name="published">The files of the base branch.</param>
    /// <param name="current">The files of this branch.</param>
    /// <returns>One message for each version below the published one.</returns>
    private static IEnumerable<string> VersionViolations(IEnumerable<string> published, IEnumerable<string> current)
    {
        var latest = published.Select(Identity)
            .OfType<(string EventType, int Version)>()
            .GroupBy(i => i.EventType, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.Max(i => i.Version), StringComparer.Ordinal);
        var known = published.ToHashSet(StringComparer.Ordinal);
        foreach (var name in current.Where(n => !known.Contains(n)))
        {
            if (Identity(name) is { } identity && latest.TryGetValue(identity.EventType, out var version) && identity.Version <= version)
            {
                yield return $"{name}: a new version must be higher than the published version {version.ToString(CultureInfo.InvariantCulture)}";
            }
        }
    }
}
