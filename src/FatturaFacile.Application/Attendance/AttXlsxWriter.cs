// <copyright file="AttXlsxWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.IO.Compression;
using System.Security;
using System.Text;

namespace FatturaFacile.Application.Attendance;

/// <summary>Writes a report table as an Excel workbook (one sheet, text and whole numbers) without any library.</summary>
public static class AttXlsxWriter
{
    private const string FormulaStarts = "=+-@\t\r";

    private const string Main = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

    /// <summary>Writes the table.</summary>
    /// <param name="headings">The headings, in the order of the columns.</param>
    /// <param name="columns">The columns.</param>
    /// <param name="rows">The rows.</param>
    /// <returns>The workbook.</returns>
    public static byte[] Write(IReadOnlyList<string> headings, IReadOnlyList<string> columns, IReadOnlyList<IReadOnlyDictionary<string, object?>> rows)
    {
        ArgumentNullException.ThrowIfNull(headings);
        ArgumentNullException.ThrowIfNull(columns);
        ArgumentNullException.ThrowIfNull(rows);
        using var stream = new MemoryStream();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            Add(archive, "[Content_Types].xml", """<?xml version="1.0" encoding="UTF-8" standalone="yes"?><Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types"><Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/><Default Extension="xml" ContentType="application/xml"/><Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/><Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/></Types>""");
            Add(archive, "_rels/.rels", """<?xml version="1.0" encoding="UTF-8" standalone="yes"?><Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/></Relationships>""");
            Add(archive, "xl/workbook.xml", $"""<?xml version="1.0" encoding="UTF-8" standalone="yes"?><workbook xmlns="{Main}" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships"><sheets><sheet name="Report" sheetId="1" r:id="rId1"/></sheets></workbook>""");
            Add(archive, "xl/_rels/workbook.xml.rels", """<?xml version="1.0" encoding="UTF-8" standalone="yes"?><Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/></Relationships>""");
            Add(archive, "xl/worksheets/sheet1.xml", Sheet(headings, columns, rows));
        }

        return stream.ToArray();
    }

    private static void Add(ZipArchive archive, string name, string content)
    {
        var entry = archive.CreateEntry(name, CompressionLevel.Optimal);
        using var writer = entry.Open();
        writer.Write(new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(content));
    }

    private static string Letters(int index)
    {
        var letters = new List<char>();
        for (var n = index + 1; n > 0; n = (n - 1) / 26)
        {
            letters.Add((char)('A' + ((n - 1) % 26)));
        }

        letters.Reverse();
        return new string([.. letters]);
    }

    private static string Text(string reference, string value) =>
        $"<c r=\"{reference}\" t=\"inlineStr\"><is><t xml:space=\"preserve\">{SecurityElement.Escape(value)}</t></is></c>";

    private static string Number(string reference, string digits) => $"<c r=\"{reference}\"><v>{digits}</v></c>";

    private static string Cell(string reference, object? value)
    {
        switch (value)
        {
            case null:
                return string.Empty;
            case int or long:
                return Number(reference, Convert.ToString(value, CultureInfo.InvariantCulture)!);
            case bool flag:
                return Number(reference, flag ? "1" : "0");
            default:
                var text = Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
                var guarded = text.Length > 0 && FormulaStarts.Contains(text[0], StringComparison.Ordinal) ? "'" + text : text;
                return text.Length == 0 ? string.Empty : Text(reference, guarded);
        }
    }

    private static string Sheet(IReadOnlyList<string> headings, IReadOnlyList<string> columns, IReadOnlyList<IReadOnlyDictionary<string, object?>> rows)
    {
        var xml = new StringBuilder($"<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><worksheet xmlns=\"{Main}\"><sheetData>");
        _ = xml.Append("<row r=\"1\">");
        for (var c = 0; c < headings.Count; c++)
        {
            _ = xml.Append(Text(Letters(c) + "1", headings[c]));
        }

        _ = xml.Append("</row>");
        for (var r = 0; r < rows.Count; r++)
        {
            var number = (r + 2).ToString(CultureInfo.InvariantCulture);
            _ = xml.Append("<row r=\"").Append(number).Append("\">");
            for (var c = 0; c < columns.Count; c++)
            {
                _ = xml.Append(Cell(Letters(c) + number, rows[r].GetValueOrDefault(columns[c])));
            }

            _ = xml.Append("</row>");
        }

        return xml.Append("</sheetData></worksheet>").ToString();
    }
}
