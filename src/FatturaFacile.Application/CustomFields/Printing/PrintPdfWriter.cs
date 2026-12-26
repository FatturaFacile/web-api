// <copyright file="PrintPdfWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>
/// Lays the blocks of a template out on pages as the drawing primitives of the print designer, so that its PDF
/// renderer writes the file. Text wraps on the estimated width of Helvetica; tables repeat their heading.
/// </summary>
public sealed class PrintPdfWriter : IPrintBlockWriter
{
    private const string LogoKey = "Brand.Logo";
    private const double PointsPerMm = 72d / 25.4d;
    private const double GlyphWidth = 0.5d;
    private const double LineSpacing = 1.35d;
    private const double Gap = 4d;
    private const double CellPadding = 1d;
    private const double QrWidth = 210d;
    private const double QrHeight = 105d;

    private readonly PrintPageGeometry _geometry;
    private readonly PrintMargins _margins;
    private readonly double _size;
    private readonly double _width;
    private readonly List<List<PrintPrimitive>> _pages = [[]];
    private readonly Dictionary<string, PrintImage> _images = [with(StringComparer.Ordinal)];
    private double _y;
    private double _start;
    private bool _numbered;

    /// <summary>Initializes a new instance of the <see cref="PrintPdfWriter"/> class.</summary>
    /// <param name="layout">The template.</param>
    public PrintPdfWriter(PrintTemplateLayout layout)
    {
        ArgumentNullException.ThrowIfNull(layout);
        _geometry = PrintPageSetup.Geometry(layout);
        var margins = PrintPageSetup.Margins(layout);

        // Wide margins on a small sheet would leave no room to write.
        var horizontal = Math.Min(1d, (_geometry.Width - 40d) / Math.Max(1d, margins.Left + margins.Right));
        var vertical = Math.Min(1d, (_geometry.Height - 40d) / Math.Max(1d, margins.Top + margins.Bottom));
        _margins = new PrintMargins(margins.Top * vertical, margins.Right * horizontal, margins.Bottom * vertical, margins.Left * horizontal);
        _size = PrintJson.Clamped(layout.Fonts, "size", PrintPageSetup.DefaultFontSize, 6, 24);
        _width = _geometry.Width - _margins.Left - _margins.Right;
        _y = _margins.Top;
    }

    private double Bottom => _geometry.Height - _margins.Bottom;

    private List<PrintPrimitive> Page => _pages[^1];

    /// <inheritdoc/>
    public void Begin(string type, string id, JsonElement style) => _start = _y;

    /// <inheritdoc/>
    public void End()
    {
        if (_y > _start)
        {
            _y += Gap;
        }
    }

    /// <inheritdoc/>
    public void Header(PrintImage? logo, double logoHeight, string name, IReadOnlyList<string> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        var top = _y;
        var half = _width / 2d;
        Write(name, _margins.Left + half, half, _size, bold: true, "right");
        foreach (var line in lines)
        {
            Write(line, _margins.Left + half, half, _size, bold: false, "right");
        }

        if (logo is not null)
        {
            _images[LogoKey] = logo;
            Page.Add(new PrintPrimitive(PrintPrimitiveKind.Image, _margins.Left, top, Math.Min(60d, half), logoHeight, LogoKey));
            _y = Math.Max(_y, top + logoHeight);
        }
        else
        {
            var bottom = _y;
            _y = top;
            Write(name, _margins.Left, half, _size + 6d, bold: true, "left");
            _y = Math.Max(_y, bottom);
        }
    }

    /// <inheritdoc/>
    public void Box(string title, IReadOnlyList<string> lines)
    {
        ArgumentNullException.ThrowIfNull(title);
        ArgumentNullException.ThrowIfNull(lines);
        var inner = _width - 6d;
        _ = Ensure(Math.Min(Bottom - _margins.Top, ((lines.Count + 1) * Height(_size)) + 4d));
        var top = _y;
        var page = _pages.Count;
        _y += 2d;
        Write(title.ToUpperInvariant(), _margins.Left + 3d, inner, _size - 1.5d, bold: true, "left");
        for (var index = 0; index < lines.Count; index++)
        {
            Write(lines[index], _margins.Left + 3d, inner, _size, index == 0, "left");
        }

        _y += 2d;
        if (page == _pages.Count)
        {
            Page.Add(new PrintPrimitive(PrintPrimitiveKind.Box, _margins.Left, top, _width, _y - top));
        }
    }

    /// <inheritdoc/>
    public void Rows(string? title, IReadOnlyList<PrintRow> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        if (items.Count == 0)
        {
            return;
        }

        var width = Math.Min(_width, 90d);
        var left = _margins.Left + _width - width;
        Title(title, left, width);
        foreach (var row in items)
        {
            var labels = Wrap(row.Label, width * 0.45d, _size);
            var values = Wrap(row.Value, width * 0.55d, _size);
            var count = Math.Max(labels.Count, values.Count);
            _ = Ensure(count * Height(_size));
            if (row.Strong)
            {
                Page.Add(new PrintPrimitive(PrintPrimitiveKind.Line, left, _y, width, 0d));
                _y += 0.5d;
            }

            for (var index = 0; index < count; index++)
            {
                Put(index < labels.Count ? labels[index] : string.Empty, left, width * 0.45d, _size, row.Strong, "left");
                Put(index < values.Count ? values[index] : string.Empty, left + (width * 0.45d), width * 0.55d, _size, row.Strong, "right");
                _y += Height(_size);
            }
        }
    }

    /// <inheritdoc/>
    public void Table(string? title, IReadOnlyList<PrintColumn> columns, IReadOnlyList<IReadOnlyList<string>> rows, PrintRow? footer, bool zebra)
    {
        ArgumentNullException.ThrowIfNull(columns);
        ArgumentNullException.ThrowIfNull(rows);
        var widths = Widths(columns);
        Title(title, _margins.Left, _width);
        _ = Ensure(3d * Height(_size));
        Heading(columns, widths);
        foreach (var row in rows)
        {
            var cells = row.Select((cell, index) => Wrap(cell, widths[index] - (2d * CellPadding), _size)).ToList();
            var count = Math.Max(1, cells.Max(c => c.Count));
            if (Ensure((count * Height(_size)) + 1d))
            {
                Heading(columns, widths);
            }

            for (var line = 0; line < count; line++)
            {
                if (Ensure(Height(_size)))
                {
                    Heading(columns, widths);
                }

                Cells(columns, widths, [.. cells.Select(c => line < c.Count ? c[line] : string.Empty)], bold: false);
                _y += Height(_size);
            }

            Page.Add(new PrintPrimitive(PrintPrimitiveKind.Line, _margins.Left, _y + 0.3d, _width, 0d));
            _y++;
        }

        if (footer is not null)
        {
            Rows(title: null, [footer]);
        }
    }

    /// <inheritdoc/>
    public void Divider(double thickness)
    {
        _ = Ensure(3d);
        if (thickness > 0d)
        {
            Page.Add(new PrintPrimitive(PrintPrimitiveKind.FilledBox, _margins.Left, _y + 1d, _width, thickness * 0.264d));
        }

        _y += 3d;
    }

    /// <inheritdoc/>
    public void Spacer(double millimetres) => _y = Math.Min(Bottom, _y + millimetres);

    /// <inheritdoc/>
    public void RichText(string html)
    {
        foreach (var line in PrintPlainText.Of(html))
        {
            Write(line, _margins.Left, _width, _size, bold: false, "left");
        }
    }

    /// <inheritdoc/>
    public void Footer(string text, string html, string branding, bool pageNumbers)
    {
        foreach (var line in new[] { text }.Concat(PrintPlainText.Of(html)).Append(branding).Where(l => !string.IsNullOrWhiteSpace(l)))
        {
            Write(line, _margins.Left, _width, _size - 1.5d, bold: false, "center");
        }

        _numbered |= pageNumbers;
    }

    /// <inheritdoc/>
    public void QrSlip(PrintDocumentData data, bool scissors, bool pageBreak)
    {
        ArgumentNullException.ThrowIfNull(data);
        if (data.QrBill is not { } bill || _geometry.Width < QrWidth || _geometry.Height < QrHeight)
        {
            return;
        }

        var top = _geometry.Height - QrHeight;
        if ((pageBreak && _y > _margins.Top) || _y > top)
        {
            NewPage();
        }

        var element = JsonSerializer.SerializeToElement(new Dictionary<string, object>(StringComparer.Ordinal)
        {
            ["type"] = "swiss_qr_bill",
            ["width"] = QrWidth,
            ["height"] = QrHeight,
            ["qr_bill"] = new Dictionary<string, object>(StringComparer.Ordinal) { ["perforation_scissors_line"] = scissors },
        });
        Page.AddRange(PrintQrBillPainter.Paint(new PrintLayoutElement(element, 0d, top, ParentId: null), bill));
        _y = _geometry.Height;
    }

    /// <summary>Closes the layout.</summary>
    /// <param name="language">The language of the document.</param>
    /// <returns>The pages, ready for a renderer.</returns>
    public PrintRenderModel Build(string language)
    {
        if (_numbered)
        {
            for (var index = 0; index < _pages.Count; index++)
            {
                // The payment slip reaches the bottom edge of its sheet: nothing is written over it.
                if (!_pages[index].Exists(p => p.InPaymentPart))
                {
                    var label = string.Create(CultureInfo.InvariantCulture, $"{index + 1} / {_pages.Count}");
                    _pages[index].Add(new PrintPrimitive(PrintPrimitiveKind.Text, _margins.Left, _geometry.Height - Math.Max(6d, _margins.Bottom / 2d), _width, Height(8d), label, 8d, Align: "center"));
                }
            }
        }

        return new PrintRenderModel(_geometry, language, _pages) { Images = _images };
    }

    private static double Height(double size) => size * LineSpacing / PointsPerMm;

    private static List<string> Wrap(string text, double width, double size)
    {
        var max = Math.Max(1, (int)(width * PointsPerMm / (size * GlyphWidth)));
        var lines = new List<string>();
        foreach (var paragraph in PrintPlainText.Latin(text).Split('\n'))
        {
            var rest = paragraph.TrimEnd();
            while (rest.Length > max)
            {
                var cut = rest.AsSpan(0, max + 1).LastIndexOf(' ');
                cut = cut <= 0 ? max : cut;
                lines.Add(rest[..cut]);
                rest = rest[cut..].TrimStart();
            }

            lines.Add(rest);
        }

        return lines;
    }

    private void NewPage()
    {
        _pages.Add([]);
        _y = _margins.Top;
        _start = _margins.Top - Gap;
    }

    private bool Ensure(double height)
    {
        if (_y + height <= Bottom || _y <= _margins.Top)
        {
            return false;
        }

        NewPage();
        return true;
    }

    private void Put(string value, double x, double width, double size, bool bold, string align)
    {
        if (value.Length > 0)
        {
            Page.Add(new PrintPrimitive(PrintPrimitiveKind.Text, x, _y, width, Height(size), PrintPlainText.Latin(value), size, bold, align));
        }
    }

    private void Write(string text, double x, double width, double size, bool bold, string align)
    {
        foreach (var line in Wrap(text, width, size))
        {
            _ = Ensure(Height(size));
            Put(line, x, width, size, bold, align);
            _y += Height(size);
        }
    }

    private void Title(string? heading, double x, double width)
    {
        if (heading is not null)
        {
            Write(heading.ToUpperInvariant(), x, width, _size - 1.5d, bold: true, "left");
        }
    }

    private List<double> Widths(IReadOnlyList<PrintColumn> columns)
    {
        var flexible = columns.Count(c => !c.Right);
        var numeric = columns.Count - flexible;
        var fixedWidth = flexible == 0 ? _width / columns.Count : Math.Min(28d, _width * 0.65d / Math.Max(1, numeric));
        var rest = flexible == 0 ? 0d : (_width - (fixedWidth * numeric)) / flexible;
        return [.. columns.Select(c => c.Right ? fixedWidth : rest)];
    }

    private void Cells(IReadOnlyList<PrintColumn> columns, List<double> widths, IReadOnlyList<string> values, bool bold)
    {
        var x = _margins.Left;
        for (var index = 0; index < columns.Count; index++)
        {
            Put(values[index], x + CellPadding, widths[index] - (2d * CellPadding), _size, bold, columns[index].Right ? "right" : "left");
            x += widths[index];
        }
    }

    private void Heading(IReadOnlyList<PrintColumn> columns, List<double> widths)
    {
        Cells(columns, widths, [.. columns.Select(c => c.Header)], bold: true);
        _y += Height(_size);
        Page.Add(new PrintPrimitive(PrintPrimitiveKind.FilledBox, _margins.Left, _y, _width, 0.4d));
        _y++;
    }
}
