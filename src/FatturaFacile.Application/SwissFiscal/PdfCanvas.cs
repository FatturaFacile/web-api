// <copyright file="PdfCanvas.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;

namespace FatturaFacile.Application.SwissFiscal;

/// <summary>
/// A minimal dependency-free drawing surface. Coordinates are millimetres from the top left corner of the drawing area:
/// the bottom 105 mm of an A4 page for a payment slip, or the whole page otherwise. Text is Helvetica, characters
/// outside Latin-1 become question marks.
/// </summary>
internal sealed class PdfCanvas
{
    private const double PointsPerMillimetre = 72d / 25.4d;
    private const double SlipHeight = 105d;
    private const double A4Width = 210d;
    private const double A4Height = 297d;
    private const char LatinLimit = (char)255;
    private const int PictureObject = 7;

    private readonly List<StringBuilder> _pages = [new()];
    private readonly double _width;
    private readonly double _height;
    private StringBuilder _content;
    private double _origin;
    private string? _image;

    /// <summary>
    /// Initializes a new instance of the <see cref="PdfCanvas"/> class for the payment slip of an A4 page.
    /// </summary>
    public PdfCanvas()
        : this(A4Width, A4Height, SlipHeight)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PdfCanvas"/> class for a whole page.
    /// </summary>
    /// <param name="width">The width of the page.</param>
    /// <param name="height">The height of the page.</param>
    public PdfCanvas(double width, double height)
        : this(width, height, height)
    {
    }

    private PdfCanvas(double width, double height, double origin)
    {
        _width = width;
        _height = height;
        _origin = origin;
        _content = _pages[0];
    }

    /// <summary>
    /// Gets the number of pages.
    /// </summary>
    public int PageCount => _pages.Count;

    /// <summary>
    /// Adds a page and draws on it from now on.
    /// </summary>
    public void NewPage()
    {
        _content = new StringBuilder();
        _pages.Add(_content);
    }

    /// <summary>
    /// Draws on an existing page from now on.
    /// </summary>
    /// <param name="index">The page, from zero.</param>
    public void SelectPage(int index) => _content = _pages[index];

    /// <summary>
    /// Measures the rows from the top of an area at the bottom of the page from now on, as for a payment slip.
    /// </summary>
    /// <param name="height">The height of the area; none stands for the whole page.</param>
    public void UseArea(double? height) => _origin = height ?? _height;

    /// <summary>
    /// Writes a line of text.
    /// </summary>
    /// <param name="x">The left position.</param>
    /// <param name="y">The baseline.</param>
    /// <param name="size">The size in points.</param>
    /// <param name="bold">Whether the text is bold.</param>
    /// <param name="value">The text.</param>
    /// <param name="gray">The shade, 0 for black.</param>
    public void Text(double x, double y, double size, bool bold, string value, double gray = 0)
    {
        var font = bold ? "F2" : "F1";
        _ = _content.Append(CultureInfo.InvariantCulture, $"{gray:0.##} g BT /{font} {size:0.##} Tf {Point(x)} {Point(_origin - y)} Td (");
        foreach (var character in value)
        {
            _ = character switch
            {
                '\\' or '(' or ')' => _content.Append('\\').Append(character),
                < ' ' or > LatinLimit => _content.Append('?'),
                _ => _content.Append(character),
            };
        }

        _ = _content.Append(") Tj ET 0 g\n");
    }

    /// <summary>
    /// Sets the JPEG picture of the page; <see cref="Picture"/> places it, once or several times.
    /// </summary>
    /// <param name="jpeg">The file.</param>
    /// <param name="width">The width in pixels.</param>
    /// <param name="height">The height in pixels.</param>
    /// <param name="components">1 for grayscale, 3 for colour.</param>
    public void SetPicture(ReadOnlySpan<byte> jpeg, int width, int height, int components)
    {
        var space = components == 1 ? "/DeviceGray" : "/DeviceRGB";

        // Latin-1 maps every byte to one character, so the file survives the text form of the document.
        _image = string.Create(CultureInfo.InvariantCulture, $"<< /Type /XObject /Subtype /Image /Width {width} /Height {height} /ColorSpace {space} /BitsPerComponent 8 /Filter /DCTDecode /Length {jpeg.Length} >>\nstream\n{Encoding.Latin1.GetString(jpeg)}\nendstream");
    }

    /// <summary>
    /// Draws the picture of the page.
    /// </summary>
    /// <param name="x">The left position.</param>
    /// <param name="y">The top position.</param>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    public void Picture(double x, double y, double width, double height) =>
        _ = _content.Append(CultureInfo.InvariantCulture, $"q {Point(width)} 0 0 {Point(height)} {Point(x)} {Point(_origin - y - height)} cm /I1 Do Q\n");

    /// <summary>
    /// Fills a rectangle.
    /// </summary>
    /// <param name="x">The left position.</param>
    /// <param name="y">The top position.</param>
    /// <param name="width">The width.</param>
    /// <param name="height">The height.</param>
    /// <param name="white">Whether it is white instead of black.</param>
    public void Fill(double x, double y, double width, double height, bool white = false) =>
        _ = _content.Append(CultureInfo.InvariantCulture, $"{(white ? 1 : 0)} g {Point(x)} {Point(_origin - y - height)} {Point(width)} {Point(height)} re f 0 g\n");

    /// <summary>
    /// Draws a thin line.
    /// </summary>
    /// <param name="fromX">The start column.</param>
    /// <param name="fromY">The start row.</param>
    /// <param name="toX">The end column.</param>
    /// <param name="toY">The end row.</param>
    /// <param name="dashed">Whether the line is dashed.</param>
    /// <param name="gray">The shade, 0 for black.</param>
    public void Line(double fromX, double fromY, double toX, double toY, bool dashed = false, double gray = 0)
    {
        var dash = dashed ? "[3 3] 0 d" : "[] 0 d";
        var shade = gray > 0 ? string.Create(CultureInfo.InvariantCulture, $"{gray:0.##} G ") : string.Empty;
        var reset = gray > 0 ? " 0 G" : string.Empty;
        _ = _content.Append(CultureInfo.InvariantCulture, $"{shade}{dash} 0.5 w {Point(fromX)} {Point(_origin - fromY)} m {Point(toX)} {Point(_origin - toY)} l S{reset}\n");
    }

    /// <summary>
    /// Writes the PDF 1.4 document.
    /// </summary>
    /// <returns>The bytes of the file.</returns>
    public byte[] ToPdf()
    {
        // Objects 1 to 6 are the catalog, the page tree, the first page, the two fonts and its content; then the picture,
        // if any, and a page with its content for each further page.
        var next = _image is null ? PictureObject : PictureObject + 1;
        var kids = new List<int> { 3 };
        kids.AddRange(Enumerable.Range(0, _pages.Count - 1).Select(index => next + (index * 2)));
        List<string> objects =
        [
            "<< /Type /Catalog /Pages 2 0 R >>",
            string.Create(CultureInfo.InvariantCulture, $"<< /Type /Pages /Kids [{string.Join(' ', kids.Select(kid => string.Create(CultureInfo.InvariantCulture, $"{kid} 0 R")))}] /Count {kids.Count} >>"),
            Page(6),
            "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>",
            "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>",
            ContentStream(_pages[0]),
        ];
        if (_image is not null)
        {
            objects.Add(_image);
        }

        for (var index = 1; index < _pages.Count; index++)
        {
            objects.Add(Page(objects.Count + 2));
            objects.Add(ContentStream(_pages[index]));
        }

        // Every character is Latin-1, so the length of the text is its length in bytes.
        var pdf = new StringBuilder("%PDF-1.4\n");
        var offsets = new List<int>(objects.Count);
        for (var index = 0; index < objects.Count; index++)
        {
            offsets.Add(pdf.Length);
            _ = pdf.Append(CultureInfo.InvariantCulture, $"{index + 1} 0 obj\n{objects[index]}\nendobj\n");
        }

        var xref = pdf.Length;
        _ = pdf.Append(CultureInfo.InvariantCulture, $"xref\n0 {objects.Count + 1}\n0000000000 65535 f \n");
        foreach (var offset in offsets)
        {
            _ = pdf.Append(CultureInfo.InvariantCulture, $"{offset:0000000000} 00000 n \n");
        }

        _ = pdf.Append(CultureInfo.InvariantCulture, $"trailer\n<< /Size {objects.Count + 1} /Root 1 0 R >>\nstartxref\n{xref}\n%%EOF\n");
        return Encoding.Latin1.GetBytes(pdf.ToString());
    }

    private string Page(int content)
    {
        var pictures = _image is null ? string.Empty : " /XObject << /I1 7 0 R >>";
        return string.Create(CultureInfo.InvariantCulture, $"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {PageSize(_width)} {PageSize(_height)}] /Resources << /Font << /F1 4 0 R /F2 5 0 R >>{pictures} >> /Contents {content} 0 R >>");
    }

    private static string ContentStream(StringBuilder content) =>
        string.Create(CultureInfo.InvariantCulture, $"<< /Length {content.Length} >>\nstream\n{content}\nendstream");

    private static string PageSize(double millimetres) => (millimetres * PointsPerMillimetre).ToString("0.##", CultureInfo.InvariantCulture);

    private static string Point(double millimetres) => (millimetres * PointsPerMillimetre).ToString("0.###", CultureInfo.InvariantCulture);
}
