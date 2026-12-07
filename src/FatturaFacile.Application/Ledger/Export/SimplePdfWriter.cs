// <copyright file="SimplePdfWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;

namespace FatturaFacile.Application.Ledger.Export;

/// <summary>
/// Writes a plain text PDF 1.4 document without any dependency: a title and lines in Helvetica on A4 pages. Characters outside
/// Latin-1 are written as question marks.
/// </summary>
public static class SimplePdfWriter
{
    /// <summary>
    /// The number of text lines of a page.
    /// </summary>
    public const int LinesPerPage = 48;

    private const int FirstObjectOfPages = 4;
    private const int PageHeight = 842;
    private const int Margin = 50;
    private const int FontSize = 11;
    private const int Leading = 15;
    private const int LatinLimit = 255;
    private const int PrintableStart = 32;

    /// <summary>
    /// Writes the document.
    /// </summary>
    /// <param name="title">The title, the first line of the first page.</param>
    /// <param name="lines">The lines under the title.</param>
    /// <returns>The bytes of the PDF file.</returns>
    public static byte[] Write(string title, IReadOnlyList<string> lines)
    {
        ArgumentNullException.ThrowIfNull(title);
        ArgumentNullException.ThrowIfNull(lines);
        List<string> all = [title, string.Empty, .. lines];
        var pages = all.Chunk(LinesPerPage).ToList();
        var pageObjects = pages.Select((_, index) => FirstObjectOfPages + (index * 2)).ToList();
        List<string> objects =
        [
            "<< /Type /Catalog /Pages 2 0 R >>",
            string.Create(CultureInfo.InvariantCulture, $"<< /Type /Pages /Kids [{string.Join(' ', pageObjects.Select(n => $"{n} 0 R"))}] /Count {pages.Count} >>"),
            "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>",
        ];
        foreach (var (page, index) in pages.Select((page, index) => (page, index)))
        {
            var content = Content(page);
            objects.Add(string.Create(CultureInfo.InvariantCulture, $"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 {PageHeight}] /Resources << /Font << /F1 3 0 R >> >> /Contents {FirstObjectOfPages + (index * 2) + 1} 0 R >>"));
            objects.Add(string.Create(CultureInfo.InvariantCulture, $"<< /Length {content.Length} >>\nstream\n{content}\nendstream"));
        }

        return Assemble(objects);
    }

    private static string Content(string[] page)
    {
        StringBuilder text = new();
        _ = text.Append(CultureInfo.InvariantCulture, $"BT /F1 {FontSize} Tf {Margin} {PageHeight - Margin} Td {Leading} TL");
        foreach (var line in page)
        {
            _ = text.Append(" (").Append(Escape(line)).Append(") Tj T*");
        }

        return text.Append(" ET").ToString();
    }

    private static string Escape(string line)
    {
        StringBuilder text = new(line.Length);
        foreach (var character in line)
        {
            _ = character switch
            {
                '\\' or '(' or ')' => text.Append('\\').Append(character),
                < (char)PrintableStart or > (char)LatinLimit => text.Append('?'),
                _ => text.Append(character),
            };
        }

        return text.ToString();
    }

    private static byte[] Assemble(IReadOnlyList<string> objects)
    {
        using MemoryStream stream = new();
        Append(stream, "%PDF-1.4\n");
        List<int> offsets = [];
        for (var index = 0; index < objects.Count; index++)
        {
            offsets.Add((int)stream.Length);
            Append(stream, string.Create(CultureInfo.InvariantCulture, $"{index + 1} 0 obj\n{objects[index]}\nendobj\n"));
        }

        var xref = (int)stream.Length;
        StringBuilder table = new();
        _ = table.Append(CultureInfo.InvariantCulture, $"xref\n0 {objects.Count + 1}\n0000000000 65535 f \n");
        foreach (var offset in offsets)
        {
            _ = table.Append(CultureInfo.InvariantCulture, $"{offset:0000000000} 00000 n \n");
        }

        _ = table.Append(CultureInfo.InvariantCulture, $"trailer\n<< /Size {objects.Count + 1} /Root 1 0 R >>\nstartxref\n{xref}\n%%EOF\n");
        Append(stream, table.ToString());
        return stream.ToArray();
    }

    private static void Append(MemoryStream stream, string text)
    {
        var bytes = Encoding.Latin1.GetBytes(text);
        stream.Write(bytes, 0, bytes.Length);
    }
}
