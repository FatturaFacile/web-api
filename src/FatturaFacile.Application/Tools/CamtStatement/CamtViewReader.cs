// <copyright file="CamtViewReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;

namespace FatturaFacile.Application.Tools.CamtStatement;

/// <summary>
/// Reads the chosen files, XML documents or ZIP archives of them, in memory. A document chosen directly has to be readable; a
/// bad document inside an archive is counted and left out.
/// </summary>
public static class CamtViewReader
{
    /// <summary>Reads the files.</summary>
    /// <param name="files">The files.</param>
    /// <returns>The statements and their movements.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The files cannot be read or are too large.</exception>
    public static CamtViewDto Read(IReadOnlyList<CamtFile> files)
    {
        ArgumentNullException.ThrowIfNull(files);
        var view = new CamtViewBuilder();
        long expanded = 0;
        foreach (var file in files)
        {
            var name = BaseName(file.Name);
            if (IsArchive(file.Content.Span))
            {
                ReadArchive(view, name, file.Content, ref expanded);
                continue;
            }

            if (file.Content.Length > CamtLimits.MaxXmlBytes)
            {
                throw CamtErrors.TooLarge();
            }

            expanded += file.Content.Length;
            view.Add(CamtDocumentReader.Read(name, file.Content));
        }

        return view.Build();
    }

    private static bool IsArchive(ReadOnlySpan<byte> content) => content is [0x50, 0x4B, 0x03, 0x04, ..];

    private static string BaseName(string name) => Path.GetFileName(name.Replace('\\', '/'));

    private static bool IsStatementEntry(ZipArchiveEntry entry) =>
        (entry.Name.EndsWith(".xml", StringComparison.OrdinalIgnoreCase) || entry.Name.EndsWith(".camt", StringComparison.OrdinalIgnoreCase))
        && !entry.Name.StartsWith("._", StringComparison.Ordinal)
        && !entry.FullName.StartsWith("__MACOSX/", StringComparison.Ordinal);

    private static void ReadArchive(CamtViewBuilder view, string archiveName, ReadOnlyMemory<byte> content, ref long expanded)
    {
        var read = 0;
        try
        {
            using var stream = new MemoryStream(content.ToArray(), writable: false);
            using var archive = new ZipArchive(stream, ZipArchiveMode.Read);
            if (archive.Entries.Count > CamtLimits.MaxZipEntries)
            {
                throw CamtErrors.TooLarge();
            }

            foreach (var entry in archive.Entries.Where(IsStatementEntry))
            {
                var bytes = Expand(entry, ref expanded);
                var document = bytes is null ? null : CamtDocumentReader.TryRead(string.Join('/', archiveName, entry.Name), bytes);
                if (document is null)
                {
                    view.Skip();
                    continue;
                }

                view.Add(document);
                read++;
            }
        }
        catch (InvalidDataException)
        {
            throw CamtErrors.InvalidArchive();
        }

        if (read == 0)
        {
            throw CamtErrors.EmptyArchive();
        }
    }

    private static byte[]? Expand(ZipArchiveEntry entry, ref long expanded)
    {
        // The limits are checked on the bytes actually inflated: the sizes declared by an archive cannot be trusted.
        try
        {
            using var source = entry.Open();
            using var target = new MemoryStream();
            var buffer = new byte[81920];
            int count;
            while ((count = source.Read(buffer, 0, buffer.Length)) > 0)
            {
                expanded += count;
                if (target.Length + count > CamtLimits.MaxXmlBytes || expanded > CamtLimits.MaxExpandedBytes)
                {
                    throw CamtErrors.TooLarge();
                }

                target.Write(buffer, 0, count);
            }

            return target.ToArray();
        }
        catch (InvalidDataException)
        {
            // A damaged or encrypted entry is left out like any other unreadable document.
            return null;
        }
    }
}
