// <copyright file="MigrationFileReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using FatturaFacile.Application.BulkOperations;

namespace FatturaFacile.Application.DataMigration;

/// <summary>
/// Reads an untrusted upload (CSV, XLSX, FatturaPA XML or a ZIP of them) entirely in memory, with limits on size, rows, columns,
/// cell length and archive expansion. Nothing of an archive is written to disk.
/// </summary>
public static class MigrationFileReader
{
    /// <summary>The largest accepted upload.</summary>
    public const int MaxFileBytes = 10 * 1024 * 1024;

    /// <summary>The most rows of one job.</summary>
    public const int MaxRows = 10_000;

    /// <summary>The most columns of a table.</summary>
    public const int MaxColumns = 100;

    /// <summary>The longest cell.</summary>
    public const int MaxCellLength = 2_000;

    /// <summary>The most entries of an archive.</summary>
    public const int MaxArchiveEntries = 500;

    /// <summary>The largest expanded archive entry.</summary>
    public const int MaxEntryBytes = 10 * 1024 * 1024;

    /// <summary>The largest expanded archive.</summary>
    public const long MaxExpandedBytes = 50L * 1024 * 1024;

    /// <summary>Reads a file.</summary>
    /// <param name="content">The file.</param>
    /// <param name="extension">The file kind without dot.</param>
    /// <param name="targets">The requested entities, the first one receives the rows of a table.</param>
    /// <param name="ownTaxIds">The normalized identifiers of the migrating business, to tell sales from purchases.</param>
    /// <returns>The rows.</returns>
    /// <exception cref="MigrationFileException">The file is refused.</exception>
    public static MigrationParsedFile Read(byte[] content, string extension, IReadOnlyList<string> targets, IReadOnlyCollection<string> ownTaxIds)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(targets);
        ArgumentNullException.ThrowIfNull(ownTaxIds);
        if (content.Length == 0)
        {
            throw new MigrationFileException("empty_file");
        }

        try
        {
            var parsed = extension switch
            {
                "zip" => ReadArchive(content, targets, ownTaxIds),
                "xml" => MigrationFatturaPaReader.Read([("upload.xml", content)], targets, ownTaxIds),
                "xlsx" or "csv" or "txt" => ReadTable(content, extension, targets),
                _ => throw new MigrationFileException("unsupported_file"),
            };
            var reason = parsed.Rows.Count == 0 ? "empty_file" : "too_many_rows";
            return parsed.Rows.Count is > 0 and <= MaxRows ? parsed : throw new MigrationFileException(reason);
        }
        catch (InvalidDataException exception)
        {
            throw new MigrationFileException("unreadable_file", exception);
        }
    }

    private static byte[] Expand(ZipArchiveEntry entry, ref long total)
    {
        // The declared size may lie, so the copy itself is bounded.
        using var source = entry.Open();
        using var buffer = new MemoryStream();
        var chunk = new byte[81_920];
        int read;
        while ((read = source.Read(chunk, 0, chunk.Length)) > 0)
        {
            total += read;
            if (buffer.Length + read > MaxEntryBytes || total > MaxExpandedBytes)
            {
                throw new MigrationFileException("archive_too_large");
            }

            buffer.Write(chunk, 0, read);
        }

        return buffer.ToArray();
    }

    private static void EnsureBounded(ZipArchive archive)
    {
        if (archive.Entries.Count > MaxArchiveEntries || archive.Entries.Sum(e => e.Length) > MaxExpandedBytes)
        {
            throw new MigrationFileException("archive_too_large");
        }
    }

    private static MigrationParsedFile ReadArchive(byte[] content, IReadOnlyList<string> targets, IReadOnlyCollection<string> ownTaxIds)
    {
        using var stream = new MemoryStream(content, writable: false);
        using var archive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: true);
        EnsureBounded(archive);
        var total = 0L;
        var documents = new List<(string Name, byte[] Content)>();
        (string Extension, ZipArchiveEntry Entry)? table = null;
        foreach (var entry in archive.Entries.Where(e => e.Name.Length > 0 && !e.FullName.Contains("..", StringComparison.Ordinal)))
        {
            var extension = Path.GetExtension(entry.Name).TrimStart('.').ToUpperInvariant();
            if (string.Equals(extension, "XML", StringComparison.Ordinal))
            {
                documents.Add((entry.Name, Expand(entry, ref total)));
            }
            else if (string.Equals(extension, "CSV", StringComparison.Ordinal) || string.Equals(extension, "XLSX", StringComparison.Ordinal))
            {
                table ??= (string.Equals(extension, "CSV", StringComparison.Ordinal) ? "csv" : "xlsx", entry);
            }
        }

        return documents.Count > 0
            ? MigrationFatturaPaReader.Read(documents, targets, ownTaxIds)
            : ReadFirstTable(table, ref total, targets);
    }

    private static MigrationParsedFile ReadFirstTable((string Extension, ZipArchiveEntry Entry)? table, ref long total, IReadOnlyList<string> targets) =>
        table is { } found
            ? ReadTable(Expand(found.Entry, ref total), found.Extension, targets)
            : throw new MigrationFileException("empty_file");

    private static MigrationParsedFile ReadTable(byte[] content, string extension, IReadOnlyList<string> targets)
    {
        var xlsx = string.Equals(extension, "xlsx", StringComparison.Ordinal);
        if (xlsx)
        {
            using var stream = new MemoryStream(content, writable: false);
            using var archive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: true);
            EnsureBounded(archive);
        }
        else if (Array.IndexOf(content, (byte)0) >= 0)
        {
            throw new MigrationFileException("unreadable_file");
        }

        var encoding = xlsx ? "UTF-8" : BulkFileReader.DetectEncoding(content);
        var delimiter = xlsx ? "," : BulkFileReader.DetectDelimiter(content, encoding);
        var sheet = BulkFileReader.Read(content, xlsx ? "xlsx" : "csv", delimiter, encoding);
        if (sheet.Headers.Count == 0)
        {
            throw new MigrationFileException("empty_file");
        }

        if (sheet.Headers.Count > MaxColumns || sheet.Headers.Any(h => h.Length > 100))
        {
            throw new MigrationFileException("too_many_columns");
        }

        var entity = targets.Count > 0 ? targets[0] : MigrationEntities.Customers;
        var rows = new List<MigrationSourceRow>(sheet.Rows.Count);
        foreach (var row in sheet.Rows)
        {
            var values = new Dictionary<string, string>(StringComparer.Ordinal);
            for (var index = 0; index < sheet.Headers.Count; index++)
            {
                if (sheet.Headers[index].Length == 0)
                {
                    continue;
                }

                var cell = index < row.Cells.Count ? row.Cells[index].Trim() : string.Empty;
                values[sheet.Headers[index]] = cell.Length > MaxCellLength ? throw new MigrationFileException("cell_too_long") : cell;
            }

            var identifier = row.Cells.Count > 0 ? row.Cells[0] : null;
            rows.Add(new MigrationSourceRow(entity, identifier?.Length > 200 ? identifier[..200] : identifier, values));
        }

        IReadOnlyList<string> headers = [.. sheet.Headers.Where(h => h.Length > 0).Distinct(StringComparer.Ordinal)];
        return new MigrationParsedFile(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [entity] = headers }, rows, []);
    }
}
