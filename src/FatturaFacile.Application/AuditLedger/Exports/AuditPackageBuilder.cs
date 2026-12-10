// <copyright file="AuditPackageBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.AuditLedger.Common;

namespace FatturaFacile.Application.AuditLedger.Exports;

/// <summary>
/// Builds the zip package of an export: "entries.csv" and "entries.json" with the exported entries and "manifest.json" with the
/// window, the filters, the hashes of the exported chain, its verification and the SHA-256 of the two data files.
/// </summary>
public static class AuditPackageBuilder
{
    /// <summary>
    /// The columns of the CSV file.
    /// </summary>
    public static readonly IReadOnlyList<string> CsvColumns =
    [
        "sequence", "occurred_at", "category", "module", "action", "resource_type", "resource_id", "actor_type", "display_actor",
        "channel", "ip_address", "changes", "previous_hash", "hash",
    ];

    private const string FormulaStarts = "=+-@\t\r";

    private static readonly DateTimeOffset EntryTime = new(2000, 1, 1, 0, 0, 0, TimeSpan.Zero);

    /// <summary>
    /// Builds a package.
    /// </summary>
    /// <param name="manifest">The manifest, without the hashes of the files.</param>
    /// <param name="entries">The exported entries.</param>
    /// <returns>The zip package.</returns>
    public static byte[] Build(JsonObject manifest, IReadOnlyList<AuditEntryDto> entries)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        ArgumentNullException.ThrowIfNull(entries);
        var csv = Encoding.UTF8.GetBytes(ToCsv(entries));
        var json = Encoding.UTF8.GetBytes(new JsonArray([.. entries.Select(e => JsonSerializer.SerializeToNode(e))]).ToJsonString());
        manifest["files"] = new JsonObject
        {
            ["entries.csv"] = Convert.ToHexStringLower(SHA256.HashData(csv)),
            ["entries.json"] = Convert.ToHexStringLower(SHA256.HashData(json)),
        };
        using var stream = new MemoryStream();
        using (var zip = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            Add(zip, "entries.csv", csv);
            Add(zip, "entries.json", json);
            Add(zip, "manifest.json", Encoding.UTF8.GetBytes(AuditCanonicalJson.Serialize(manifest)));
        }

        return stream.ToArray();
    }

    /// <summary>
    /// Renders the entries as CSV. A cell that starts like a formula is prefixed with an apostrophe so that a spreadsheet does not run it.
    /// </summary>
    /// <param name="entries">The entries.</param>
    /// <returns>The CSV text.</returns>
    public static string ToCsv(IReadOnlyList<AuditEntryDto> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);
        var builder = new StringBuilder();
        _ = builder.AppendJoin(',', CsvColumns).Append("\r\n");
        foreach (var entry in entries)
        {
            string[] cells =
            [
                entry.Sequence.ToString(CultureInfo.InvariantCulture),
                entry.OccurredAt,
                entry.Category,
                entry.Module,
                entry.Action,
                entry.ResourceType,
                entry.ResourceId,
                entry.ActorType,
                entry.DisplayActor ?? string.Empty,
                entry.Context["channel"]?.ToString() ?? string.Empty,
                entry.Context["ip_address"]?.ToString() ?? string.Empty,
                AuditCanonicalJson.Serialize(entry.Changes),
                entry.PreviousHash,
                entry.Hash,
            ];
            _ = builder.AppendJoin(',', cells.Select(Cell)).Append("\r\n");
        }

        return builder.ToString();
    }

    private static bool NeedsQuotes(string text) => text.IndexOfAny([',', '"', '\n', '\r']) >= 0;

    private static string Cell(string value)
    {
        var text = value.Length > 0 && FormulaStarts.Contains(value[0], StringComparison.Ordinal) ? "'" + value : value;
        return NeedsQuotes(text) ? "\"" + text.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"" : text;
    }

    private static void Add(ZipArchive zip, string name, byte[] content)
    {
        var entry = zip.CreateEntry(name, CompressionLevel.Optimal);
        entry.LastWriteTime = EntryTime;
        using var target = entry.Open();
        target.Write(content);
    }
}
