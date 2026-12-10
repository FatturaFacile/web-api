// <copyright file="BackupArchiveForge.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.TenantBackups;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Builds backup archives by hand, signed by the server of the test, so the checks of a restore can be reached one by one.
/// </summary>
public static class BackupArchiveForge
{
    public static byte[] Zip(IBackupArchiveProtector protector, string? manifest, string? data, bool withSignature = true)
    {
        ArgumentNullException.ThrowIfNull(protector);
        using var buffer = new MemoryStream();
        using (var zip = new ZipArchive(buffer, ZipArchiveMode.Create, leaveOpen: true))
        {
            Add(zip, "data.json", data);
            Add(zip, "manifest.json", manifest);
            Add(zip, "manifest.sig", manifest is not null && withSignature ? protector.Sign(manifest) : null);
        }

        return buffer.ToArray();
    }

    public static string Manifest(Guid tenantId, string data, IDictionary<string, int>? tables = null, int formatVersion = 1, string? checksum = null)
    {
        ArgumentNullException.ThrowIfNull(data);
        return JsonSerializer.Serialize(new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["format_version"] = formatVersion,
            ["tenant_id"] = tenantId.ToString("D"),
            ["generated_at"] = "2026-01-01T00:00:00Z",
            ["tables"] = tables ?? new Dictionary<string, int>(StringComparer.Ordinal),
            ["files"] = Array.Empty<string>(),
            ["data_sha256"] = checksum ?? Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(data))),
        });
    }

    public static string Data(string table, string[] columns, object?[][] rows) =>
        JsonSerializer.Serialize(new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["tables"] = new Dictionary<string, object?>(StringComparer.Ordinal) { [table] = new { columns, rows } },
        });

    public static byte[] Read(byte[] zip, string entry)
    {
        ArgumentNullException.ThrowIfNull(zip);
        using var archive = new ZipArchive(new MemoryStream(zip), ZipArchiveMode.Read);
        using var stream = archive.GetEntry(entry)!.Open();
        using var output = new MemoryStream();
        stream.CopyTo(output);
        return output.ToArray();
    }

    public static byte[] Replace(byte[] zip, string entry, byte[] content)
    {
        ArgumentNullException.ThrowIfNull(zip);
        using var source = new ZipArchive(new MemoryStream(zip), ZipArchiveMode.Read);
        using var buffer = new MemoryStream();
        using (var target = new ZipArchive(buffer, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var existing in source.Entries)
            {
                using var stream = existing.Open();
                using var copy = new MemoryStream();
                stream.CopyTo(copy);
                var created = target.CreateEntry(existing.FullName);
                using var destination = created.Open();
                destination.Write(string.Equals(existing.FullName, entry, StringComparison.Ordinal) ? content : copy.ToArray());
            }
        }

        return buffer.ToArray();
    }

    public static byte[] Remove(byte[] zip, string entry)
    {
        ArgumentNullException.ThrowIfNull(zip);
        using var source = new ZipArchive(new MemoryStream(zip), ZipArchiveMode.Read);
        using var buffer = new MemoryStream();
        using (var target = new ZipArchive(buffer, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var existing in source.Entries.Where(e => !string.Equals(e.FullName, entry, StringComparison.Ordinal)))
            {
                using var stream = existing.Open();
                using var destination = target.CreateEntry(existing.FullName).Open();
                stream.CopyTo(destination);
            }
        }

        return buffer.ToArray();
    }

    private static void Add(ZipArchive zip, string name, string? content)
    {
        if (content is null)
        {
            return;
        }

        using var stream = zip.CreateEntry(name).Open();
        stream.Write(Encoding.UTF8.GetBytes(content));
    }
}
