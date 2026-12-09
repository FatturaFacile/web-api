// <copyright file="AcademyCertificatePdfWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Common.Models;

namespace FatturaFacile.Application.Academy.Certificates;

/// <summary>
/// Writes a one page A4 landscape PDF 1.4 certificate without any dependency: a double border, centred Helvetica lines and
/// the QR code drawn as vectors. Characters outside Latin-1 are written as question marks.
/// </summary>
public static class AcademyCertificatePdfWriter
{
    private const int PageWidth = 842;
    private const int PageHeight = 595;
    private const double QrSide = 130;
    private const double QrBottom = 164;
    private const double TextWidthLimit = PageWidth - 80;
    private const int LatinLimit = 255;
    private const int PrintableStart = 32;
    private const int DefaultGlyphWidth = 556;

    /// <summary>The Helvetica advance widths (thousandths of the font size) of the characters 32 to 126.</summary>
    private static readonly int[] Widths =
    [
        278, 278, 355, 556, 556, 889, 667, 191, 333, 333, 389, 584, 278, 333, 278, 278,
        556, 556, 556, 556, 556, 556, 556, 556, 556, 556, 278, 278, 584, 584, 584, 556,
        1015, 667, 667, 722, 722, 667, 611, 778, 722, 278, 500, 667, 556, 833, 722, 778,
        667, 778, 722, 667, 611, 722, 667, 944, 667, 667, 611, 278, 278, 278, 469, 556,
        333, 556, 556, 500, 556, 556, 278, 556, 556, 222, 222, 500, 222, 833, 556, 556,
        556, 556, 333, 500, 278, 556, 500, 722, 500, 500, 500, 334, 260, 334, 584,
    ];

    /// <summary>Writes the document.</summary>
    /// <param name="lines">The lines.</param>
    /// <param name="qrCode">The QR code.</param>
    /// <returns>The bytes of the PDF file.</returns>
    public static byte[] Write(IReadOnlyList<CertificateLine> lines, QrCodeMatrix qrCode)
    {
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(qrCode);
        var content = Content(lines, qrCode);
        string[] objects =
        [
            "<< /Type /Catalog /Pages 2 0 R >>",
            "<< /Type /Pages /Kids [4 0 R] /Count 1 >>",
            "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>",
            string.Create(CultureInfo.InvariantCulture, $"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {PageWidth} {PageHeight}] /Resources << /Font << /F1 3 0 R >> >> /Contents 5 0 R >>"),
            string.Create(CultureInfo.InvariantCulture, $"<< /Length {content.Length} >>\nstream\n{content}\nendstream"),
        ];
        return Assemble(objects);
    }

    private static string Content(IReadOnlyList<CertificateLine> lines, QrCodeMatrix qrCode)
    {
        StringBuilder text = new();
        _ = text.Append("0.059 0.298 0.506 RG 2 w 24 24 794 547 re S 31 31 780 533 re S\n");
        _ = text.Append("0.122 0.161 0.216 rg\n");
        foreach (var line in lines)
        {
            var width = Measure(line.Text, line.Size);
            var size = width > TextWidthLimit ? line.Size * TextWidthLimit / width : line.Size;
            var x = (PageWidth - Measure(line.Text, size)) / 2;
            _ = text.Append(CultureInfo.InvariantCulture, $"BT /F1 {size:0.##} Tf {x:0.##} {line.Baseline} Td (").Append(Escape(line.Text)).Append(") Tj ET\n");
        }

        var module = QrSide / qrCode.Size;
        const double left = (PageWidth - QrSide) / 2;
        _ = text.Append("0 0 0 rg\n");
        for (var row = 0; row < qrCode.Size; row++)
        {
            for (var column = 0; column < qrCode.Size; column++)
            {
                if (qrCode.IsDark(row, column))
                {
                    var x = left + (column * module);
                    var y = QrBottom + ((qrCode.Size - 1 - row) * module);
                    _ = text.Append(CultureInfo.InvariantCulture, $"{x:0.###} {y:0.###} {module:0.###} {module:0.###} re\n");
                }
            }
        }

        return text.Append('f').ToString();
    }

    private static double Measure(string text, double size) =>
        text.Sum(c => c >= PrintableStart && c - PrintableStart < Widths.Length ? Widths[c - PrintableStart] : DefaultGlyphWidth) * size / 1000d;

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
