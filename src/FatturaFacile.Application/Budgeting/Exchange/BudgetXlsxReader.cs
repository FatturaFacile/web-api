// <copyright file="BudgetXlsxReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Xml;

namespace FatturaFacile.Application.Budgeting.Exchange;

/// <summary>Reads the first sheet of an Excel workbook (Office Open XML), without a third-party dependency.</summary>
public static class BudgetXlsxReader
{
    private const long MaxPartCharacters = 50_000_000;

    private const int MaxColumns = 100;

    private const string RelationshipsNamespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

    /// <summary>Reads the rows, at most <paramref name="limit"/> of them.</summary>
    /// <param name="content">The workbook.</param>
    /// <param name="limit">The most rows to read.</param>
    /// <returns>The rows that are not empty.</returns>
    /// <exception cref="InvalidDataException">The file is not a workbook.</exception>
    public static IReadOnlyList<BudgetSheetRow> Read(ReadOnlyMemory<byte> content, int limit)
    {
        using var stream = new MemoryStream(content.ToArray(), writable: false);
        using var archive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: true);
        return Read(archive, limit);
    }

    private static List<BudgetSheetRow> Read(ZipArchive archive, int limit)
    {
        try
        {
            return ReadSheet(archive, SharedStrings(archive), FirstSheetPath(archive), limit);
        }
        catch (XmlException exception)
        {
            throw new InvalidDataException("The workbook is not readable.", exception);
        }
    }

    private static bool IsElement(XmlReader reader, string name) =>
        reader.NodeType == XmlNodeType.Element && string.Equals(reader.LocalName, name, StringComparison.Ordinal);

#pragma warning disable IDISP004 // CloseInput disposes the stream together with the reader.
    private static XmlReader Open(ZipArchiveEntry entry) => XmlReader.Create(
        entry.Open(),
        new XmlReaderSettings { CloseInput = true, DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = MaxPartCharacters });
#pragma warning restore IDISP004

    private static ZipArchiveEntry Part(ZipArchive archive, string path) =>
        archive.GetEntry(path) ?? throw new InvalidDataException("The workbook is not readable.");

    private static string FirstSheetPath(ZipArchive archive)
    {
        string? relationship = null;
        using (var workbook = Open(Part(archive, "xl/workbook.xml")))
        {
            while (relationship is null && workbook.Read())
            {
                if (IsElement(workbook, "sheet"))
                {
                    relationship = workbook.GetAttribute("id", RelationshipsNamespace);
                }
            }
        }

        using var relationships = Open(Part(archive, "xl/_rels/workbook.xml.rels"));
        while (relationships.Read())
        {
            if (IsElement(relationships, "Relationship")
                && string.Equals(relationships.GetAttribute("Id"), relationship, StringComparison.Ordinal)
                && relationships.GetAttribute("Target") is { } target)
            {
                return target.Length > 0 && target[0] == '/' ? target[1..] : "xl/" + target;
            }
        }

        throw new InvalidDataException("The workbook has no sheet.");
    }

    private static List<string> SharedStrings(ZipArchive archive)
    {
        var strings = new List<string>();
        if (archive.GetEntry("xl/sharedStrings.xml") is not { } entry)
        {
            return strings;
        }

        using var reader = Open(entry);
        while (reader.Read())
        {
            if (IsElement(reader, "si"))
            {
                using var item = reader.ReadSubtree();
                strings.Add(Text(item));
            }
        }

        return strings;
    }

    private static string Text(XmlReader subtree)
    {
        var text = new StringBuilder();
        var inText = false;
        while (subtree.Read())
        {
            if (subtree.NodeType == XmlNodeType.Element)
            {
                inText = string.Equals(subtree.LocalName, "t", StringComparison.Ordinal) && !subtree.IsEmptyElement;
            }
            else if (subtree.NodeType == XmlNodeType.EndElement)
            {
                inText = false;
            }
            else if (inText)
            {
                _ = text.Append(subtree.Value);
            }
        }

        return text.ToString();
    }

    private static List<BudgetSheetRow> ReadSheet(ZipArchive archive, List<string> shared, string path, int limit)
    {
        var rows = new List<BudgetSheetRow>();
        using var reader = Open(Part(archive, path));
        var number = 0;
        while (rows.Count < limit && reader.Read())
        {
            if (!IsElement(reader, "row"))
            {
                continue;
            }

            number = int.TryParse(reader.GetAttribute("r"), NumberStyles.None, CultureInfo.InvariantCulture, out var declared) ? declared : number + 1;
            using var row = reader.ReadSubtree();
            var cells = ReadRow(row, shared);
            if (cells.Exists(c => c.Length > 0))
            {
                rows.Add(new BudgetSheetRow(number, cells));
            }
        }

        return rows;
    }

    private static List<string> ReadRow(XmlReader row, List<string> shared)
    {
        var cells = new List<string>();
        while (row.Read())
        {
            if (!IsElement(row, "c"))
            {
                continue;
            }

            var column = Column(row.GetAttribute("r")) ?? cells.Count;
            var type = row.GetAttribute("t");
            using var cell = row.ReadSubtree();
            var value = Value(cell, type, shared);
            if (column >= MaxColumns)
            {
                continue;
            }

            while (cells.Count <= column)
            {
                cells.Add(string.Empty);
            }

            cells[column] = value.Trim();
        }

        return cells;
    }

    private static string Value(XmlReader cell, string? type, List<string> shared)
    {
        if (string.Equals(type, "inlineStr", StringComparison.Ordinal))
        {
            return Text(cell);
        }

        var raw = new StringBuilder();
        var inValue = false;
        while (cell.Read())
        {
            if (cell.NodeType == XmlNodeType.Element)
            {
                inValue = string.Equals(cell.LocalName, "v", StringComparison.Ordinal) && !cell.IsEmptyElement;
            }
            else if (cell.NodeType == XmlNodeType.EndElement)
            {
                inValue = false;
            }
            else if (inValue)
            {
                _ = raw.Append(cell.Value);
            }
        }

        var value = raw.ToString();
        if (string.Equals(type, "s", StringComparison.Ordinal))
        {
            return int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out var index) && index < shared.Count ? shared[index] : string.Empty;
        }

        // Numbers may be stored in scientific notation.
        return (type is null || string.Equals(type, "n", StringComparison.Ordinal)) && decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var number)
            ? number.ToString("0.##########", CultureInfo.InvariantCulture)
            : value;
    }

    private static int? Column(string? reference)
    {
        var column = 0;
        foreach (var letter in (reference ?? string.Empty).TakeWhile(char.IsAsciiLetterUpper))
        {
            column = Math.Min((column * 26) + letter - 'A' + 1, MaxColumns + 1);
        }

        return column == 0 ? null : column - 1;
    }
}
