// <copyright file="XlsxWorkbookWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Xml;

namespace FatturaFacile.Application.Ledger.Export;

/// <summary>
/// Writes a minimal Excel workbook (Office Open XML): one or more sheets with a bold, frozen header row, text cells and
/// numeric cells. It replaces the OpenSpout writer of the Laravel exporters, without a third-party dependency.
/// </summary>
public sealed class XlsxWorkbookWriter
{
    private const string MainNamespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
    private const string RelationshipsNamespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
    private const string PackageRelationshipsNamespace = "http://schemas.openxmlformats.org/package/2006/relationships";
    private const string ContentTypesNamespace = "http://schemas.openxmlformats.org/package/2006/content-types";
    private const string WorksheetContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml";

    private readonly List<(string Name, IReadOnlyList<string> Header, IReadOnlyList<IReadOnlyList<object?>> Rows)> _sheets = [];

    /// <summary>
    /// Adds a sheet.
    /// </summary>
    /// <param name="name">The sheet name (at most 31 characters).</param>
    /// <param name="header">The header cells; the row is bold and frozen.</param>
    /// <param name="rows">The rows: a string is a text cell, a number is a numeric cell, anything else is written as text.</param>
    /// <returns>The writer, for chaining.</returns>
    /// <exception cref="ArgumentException">The name is blank or longer than 31 characters.</exception>
    public XlsxWorkbookWriter AddSheet(string name, IReadOnlyList<string> header, IReadOnlyList<IReadOnlyList<object?>> rows)
    {
        ArgumentNullException.ThrowIfNull(header);
        ArgumentNullException.ThrowIfNull(rows);
        if (string.IsNullOrWhiteSpace(name) || name.Length > 31)
        {
            throw new ArgumentException("A sheet name has 1 to 31 characters.", nameof(name));
        }

        _sheets.Add((name, header, rows));
        return this;
    }

    /// <summary>
    /// Builds the workbook.
    /// </summary>
    /// <returns>The bytes of the ".xlsx" file.</returns>
    /// <exception cref="InvalidOperationException">No sheet was added.</exception>
    public byte[] ToArray()
    {
        if (_sheets.Count == 0)
        {
            throw new InvalidOperationException("A workbook needs at least one sheet.");
        }

        using var stream = new MemoryStream();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            WriteEntry(archive, "[Content_Types].xml", WriteContentTypes);
            WriteEntry(archive, "_rels/.rels", WritePackageRelationships);
            WriteEntry(archive, "xl/workbook.xml", WriteWorkbook);
            WriteEntry(archive, "xl/_rels/workbook.xml.rels", WriteWorkbookRelationships);
            WriteEntry(archive, "xl/styles.xml", WriteStyles);
            for (var index = 0; index < _sheets.Count; index++)
            {
                var (_, header, rows) = _sheets[index];
                WriteEntry(archive, $"xl/worksheets/sheet{(index + 1).ToString(CultureInfo.InvariantCulture)}.xml", writer => WriteSheet(writer, header, rows));
            }
        }

        return stream.ToArray();
    }

    private static bool IsXmlCharacter(char value) => value < (char)0x20 ? value is (char)9 or (char)10 or (char)13 : value < (char)0xFFFE;

    private static string CleanText(string text)
    {
        var builder = new StringBuilder(text.Length);
        foreach (var character in text.Where(IsXmlCharacter))
        {
            _ = builder.Append(character);
        }

        return builder.ToString();
    }

    private static void WriteEntry(ZipArchive archive, string path, Action<XmlWriter> write)
    {
        var entry = archive.CreateEntry(path, CompressionLevel.Optimal);
        using var entryStream = entry.Open();
        using var writer = XmlWriter.Create(entryStream, new XmlWriterSettings { Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), CloseOutput = false });
        writer.WriteStartDocument(standalone: true);
        write(writer);
        writer.WriteEndDocument();
    }

    private static void WriteOverride(XmlWriter writer, string partName, string contentType)
    {
        writer.WriteStartElement("Override");
        writer.WriteAttributeString("PartName", partName);
        writer.WriteAttributeString("ContentType", contentType);
        writer.WriteEndElement();
    }

    private static void WritePackageRelationships(XmlWriter writer)
    {
        writer.WriteStartElement("Relationships", PackageRelationshipsNamespace);
        WriteRelationship(writer, "rId1", "officeDocument", "xl/workbook.xml");
        writer.WriteEndElement();
    }

    private static void WriteRelationship(XmlWriter writer, string id, string type, string target)
    {
        writer.WriteStartElement("Relationship");
        writer.WriteAttributeString("Id", id);
        writer.WriteAttributeString("Type", RelationshipsNamespace + "/" + type);
        writer.WriteAttributeString("Target", target);
        writer.WriteEndElement();
    }

    private static void WriteStyles(XmlWriter writer)
    {
        writer.WriteStartElement("styleSheet", MainNamespace);
        writer.WriteStartElement("fonts");
        writer.WriteAttributeString("count", "2");
        writer.WriteStartElement("font");
        writer.WriteEndElement();
        writer.WriteStartElement("font");
        writer.WriteStartElement("b");
        writer.WriteEndElement();
        writer.WriteEndElement();
        writer.WriteEndElement();
        writer.WriteStartElement("fills");
        writer.WriteAttributeString("count", "2");
        WritePatternFill(writer, "none");
        WritePatternFill(writer, "gray125");
        writer.WriteEndElement();
        writer.WriteStartElement("borders");
        writer.WriteAttributeString("count", "1");
        writer.WriteStartElement("border");
        writer.WriteEndElement();
        writer.WriteEndElement();
        writer.WriteStartElement("cellXfs");
        writer.WriteAttributeString("count", "2");
        WriteCellFormat(writer, fontId: 0);
        WriteCellFormat(writer, fontId: 1);
        writer.WriteEndElement();
        writer.WriteEndElement();
    }

    private static void WritePatternFill(XmlWriter writer, string pattern)
    {
        writer.WriteStartElement("fill");
        writer.WriteStartElement("patternFill");
        writer.WriteAttributeString("patternType", pattern);
        writer.WriteEndElement();
        writer.WriteEndElement();
    }

    private static void WriteCellFormat(XmlWriter writer, int fontId)
    {
        writer.WriteStartElement("xf");
        writer.WriteAttributeString("numFmtId", "0");
        writer.WriteAttributeString("fontId", fontId.ToString(CultureInfo.InvariantCulture));
        writer.WriteAttributeString("fillId", "0");
        writer.WriteAttributeString("borderId", "0");
        writer.WriteEndElement();
    }

    private static void WriteSheet(XmlWriter writer, IReadOnlyList<string> header, IReadOnlyList<IReadOnlyList<object?>> rows)
    {
        writer.WriteStartElement("worksheet", MainNamespace);
        writer.WriteStartElement("sheetViews");
        writer.WriteStartElement("sheetView");
        writer.WriteAttributeString("workbookViewId", "0");
        writer.WriteStartElement("pane");
        writer.WriteAttributeString("ySplit", "1");
        writer.WriteAttributeString("topLeftCell", "A2");
        writer.WriteAttributeString("activePane", "bottomLeft");
        writer.WriteAttributeString("state", "frozen");
        writer.WriteEndElement();
        writer.WriteEndElement();
        writer.WriteEndElement();
        writer.WriteStartElement("sheetData");
        WriteRow(writer, 1, header.Cast<object?>().ToList(), style: 1);
        for (var index = 0; index < rows.Count; index++)
        {
            WriteRow(writer, index + 2, rows[index], style: 0);
        }

        writer.WriteEndElement();
        writer.WriteEndElement();
    }

    private static void WriteRow(XmlWriter writer, int number, IReadOnlyList<object?> cells, int style)
    {
        writer.WriteStartElement("row");
        writer.WriteAttributeString("r", number.ToString(CultureInfo.InvariantCulture));
        for (var column = 0; column < cells.Count; column++)
        {
            WriteCell(writer, Reference(column, number), cells[column], style);
        }

        writer.WriteEndElement();
    }

    private static void WriteCell(XmlWriter writer, string reference, object? value, int style)
    {
        writer.WriteStartElement("c");
        writer.WriteAttributeString("r", reference);
        writer.WriteAttributeString("s", style.ToString(CultureInfo.InvariantCulture));
        if (IsNumber(value))
        {
            writer.WriteElementString("v", Convert.ToString(value, CultureInfo.InvariantCulture));
        }
        else
        {
            writer.WriteAttributeString("t", "inlineStr");
            writer.WriteStartElement("is");
            writer.WriteStartElement("t");
            writer.WriteAttributeString("xml", "space", "http://www.w3.org/XML/1998/namespace", "preserve");
            writer.WriteString(CleanText(Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty));
            writer.WriteEndElement();
            writer.WriteEndElement();
        }

        writer.WriteEndElement();
    }

    private static bool IsNumber(object? value) => value is int or long or decimal or double;

    private static string Reference(int column, int row)
    {
        var letters = new StringBuilder();
        for (var index = column; index >= 0; index = (index / 26) - 1)
        {
            _ = letters.Insert(0, (char)('A' + (index % 26)));
        }

        return letters.Append(row.ToString(CultureInfo.InvariantCulture)).ToString();
    }

    private void WriteWorkbook(XmlWriter writer)
    {
        writer.WriteStartElement("workbook", MainNamespace);
        writer.WriteStartElement("sheets");
        for (var index = 0; index < _sheets.Count; index++)
        {
            var id = (index + 1).ToString(CultureInfo.InvariantCulture);
            writer.WriteStartElement("sheet");
            writer.WriteAttributeString("name", _sheets[index].Name);
            writer.WriteAttributeString("sheetId", id);
            writer.WriteAttributeString("r", "id", RelationshipsNamespace, "rId" + id);
            writer.WriteEndElement();
        }

        writer.WriteEndElement();
        writer.WriteEndElement();
    }

    private void WriteWorkbookRelationships(XmlWriter writer)
    {
        writer.WriteStartElement("Relationships", PackageRelationshipsNamespace);
        for (var index = 0; index < _sheets.Count; index++)
        {
            var id = (index + 1).ToString(CultureInfo.InvariantCulture);
            WriteRelationship(writer, "rId" + id, "worksheet", "worksheets/sheet" + id + ".xml");
        }

        WriteRelationship(writer, "rId" + (_sheets.Count + 1).ToString(CultureInfo.InvariantCulture), "styles", "styles.xml");
        writer.WriteEndElement();
    }

    private void WriteContentTypes(XmlWriter writer)
    {
        writer.WriteStartElement("Types", ContentTypesNamespace);
        writer.WriteStartElement("Default");
        writer.WriteAttributeString("Extension", "rels");
        writer.WriteAttributeString("ContentType", "application/vnd.openxmlformats-package.relationships+xml");
        writer.WriteEndElement();
        writer.WriteStartElement("Default");
        writer.WriteAttributeString("Extension", "xml");
        writer.WriteAttributeString("ContentType", "application/xml");
        writer.WriteEndElement();
        WriteOverride(writer, "/xl/workbook.xml", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml");
        WriteOverride(writer, "/xl/styles.xml", "application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml");
        for (var index = 1; index <= _sheets.Count; index++)
        {
            WriteOverride(writer, "/xl/worksheets/sheet" + index.ToString(CultureInfo.InvariantCulture) + ".xml", WorksheetContentType);
        }

        writer.WriteEndElement();
    }
}
