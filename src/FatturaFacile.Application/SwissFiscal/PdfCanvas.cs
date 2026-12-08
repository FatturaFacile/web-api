// <copyright file="PdfCanvas.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;

namespace FatturaFacile.Application.SwissFiscal;

/// <summary>
/// A minimal dependency-free drawing surface for one A4 page whose bottom 105 mm hold a payment slip. Coordinates are
/// millimetres from the top left corner of the slip; text is Helvetica, characters outside Latin-1 become question marks.
/// </summary>
internal sealed class PdfCanvas
{
    private const double PointsPerMillimetre = 72d / 25.4d;
    private const double SlipHeight = 105d;
    private const char LatinLimit = (char)255;

    private readonly StringBuilder _content = new();

    /// <summary>
    /// Writes a line of text.
    /// </summary>
    /// <param name="x">The left position.</param>
    /// <param name="y">The baseline.</param>
    /// <param name="size">The size in points.</param>
    /// <param name="bold">Whether the text is bold.</param>
    /// <param name="value">The text.</param>
    public void Text(double x, double y, int size, bool bold, string value)
    {
        var font = bold ? "F2" : "F1";
        _ = _content.Append(CultureInfo.InvariantCulture, $"BT /{font} {size} Tf {Point(x)} {Point(SlipHeight - y)} Td (");
        foreach (var character in value)
        {
            _ = character switch
            {
                '\\' or '(' or ')' => _content.Append('\\').Append(character),
                < ' ' or > LatinLimit => _content.Append('?'),
                _ => _content.Append(character),
            };
        }

        _ = _content.Append(") Tj ET\n");
    }

    /// <summary>
    /// Fills a rectangle.
    /// </summary>
    /// <param name="x">The left position.</param>
    /// <param name="y">The top position.</param>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <param name="white">Whether it is white instead of black.</param>
    public void Fill(double x, double y, double width, double height, bool white = false) =>
        _ = _content.Append(CultureInfo.InvariantCulture, $"{(white ? 1 : 0)} g {Point(x)} {Point(SlipHeight - y - height)} {Point(width)} {Point(height)} re f 0 g\n");

    /// <summary>
    /// Draws a thin line.
    /// </summary>
    /// <param name="fromX">The start column.</param>
    /// <param name="fromY">The start row.</param>
    /// <param name="toX">The end column.</param>
    /// <param name="toY">The end row.</param>
    /// <param name="dashed">Whether the line is dashed.</param>
    public void Line(double fromX, double fromY, double toX, double toY, bool dashed = false)
    {
        var dash = dashed ? "[3 3] 0 d" : "[] 0 d";
        _ = _content.Append(CultureInfo.InvariantCulture, $"{dash} 0.5 w {Point(fromX)} {Point(SlipHeight - fromY)} m {Point(toX)} {Point(SlipHeight - toY)} l S\n");
    }

    /// <summary>
    /// Writes the PDF 1.4 document.
    /// </summary>
    /// <returns>The bytes of the file.</returns>
    public byte[] ToPdf()
    {
        var content = _content.ToString();
        string[] objects =
        [
            "<< /Type /Catalog /Pages 2 0 R >>",
            "<< /Type /Pages /Kids [3 0 R] /Count 1 >>",
            "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595.28 841.89] /Resources << /Font << /F1 4 0 R /F2 5 0 R >> >> /Contents 6 0 R >>",
            "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>",
            "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>",
            string.Create(CultureInfo.InvariantCulture, $"<< /Length {content.Length} >>\nstream\n{content}\nendstream"),
        ];

        // Every character is Latin-1, so the length of the text is its length in bytes.
        var pdf = new StringBuilder("%PDF-1.4\n");
        var offsets = new List<int>(objects.Length);
        for (var index = 0; index < objects.Length; index++)
        {
            offsets.Add(pdf.Length);
            _ = pdf.Append(CultureInfo.InvariantCulture, $"{index + 1} 0 obj\n{objects[index]}\nendobj\n");
        }

        var xref = pdf.Length;
        _ = pdf.Append(CultureInfo.InvariantCulture, $"xref\n0 {objects.Length + 1}\n0000000000 65535 f \n");
        foreach (var offset in offsets)
        {
            _ = pdf.Append(CultureInfo.InvariantCulture, $"{offset:0000000000} 00000 n \n");
        }

        _ = pdf.Append(CultureInfo.InvariantCulture, $"trailer\n<< /Size {objects.Length + 1} /Root 1 0 R >>\nstartxref\n{xref}\n%%EOF\n");
        return Encoding.Latin1.GetBytes(pdf.ToString());
    }

    private static string Point(double millimetres) => (millimetres * PointsPerMillimetre).ToString("0.###", CultureInfo.InvariantCulture);
}
