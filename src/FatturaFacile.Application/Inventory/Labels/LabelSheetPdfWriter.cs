// <copyright file="LabelSheetPdfWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Inventory.Barcodes;

namespace FatturaFacile.Application.Inventory.Labels;

/// <summary>
/// Draws sheets of labels as a dependency-free PDF 1.4 document: one page per sheet of the configured size, Helvetica text and
/// barcodes drawn as filled rectangles. Characters outside Latin-1 become question marks.
/// </summary>
internal static class LabelSheetPdfWriter
{
    private const double PointsPerMm = 72d / 25.4d;
    private const double PaddingXMm = 1.5d;
    private const double PaddingYMm = 1d;
    private const double LineSpacing = 1.2d;
    private const double AverageGlyphWidth = 0.5d;
    private const double MinBarcodeHeightMm = 5d;
    private const double TextBarcodeShare = 0.36d;
    private const double BarcodeOnlyShare = 0.5d;
    private const double MetaScale = 0.85d;
    private const double PriceScale = 1.35d;
    private const double BarcodeTextScale = 0.8d;
    private const char LatinLimit = (char)255;
    private const int MaxNameLines = 2;

    /// <summary>
    /// Writes the document.
    /// </summary>
    /// <param name="config">The sheet geometry.</param>
    /// <param name="options">The content options.</param>
    /// <param name="pages">The cells of every page, row by row; <see langword="null"/> cells stay empty.</param>
    /// <returns>The PDF bytes.</returns>
    public static byte[] Write(LabelSheetConfig config, LabelContentOptions options, IReadOnlyList<IReadOnlyList<LabelCell?>> pages)
    {
        var width = Pt((double)config.PageWidthMm);
        var height = Pt((double)config.PageHeightMm);
        var objects = new List<string>
        {
            "<< /Type /Catalog /Pages 2 0 R >>",
            string.Empty,
            "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>",
            "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>",
        };
        var kids = new List<string>();
        foreach (var cells in pages)
        {
            var content = DrawPage(config, options, cells);
            var pageNumber = objects.Count + 1;
            kids.Add(pageNumber.ToString(CultureInfo.InvariantCulture) + " 0 R");
            objects.Add(string.Create(CultureInfo.InvariantCulture, $"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 {width} {height}] /Resources << /Font << /F1 3 0 R /F2 4 0 R >> >> /Contents {pageNumber + 1} 0 R >>"));
            objects.Add(string.Create(CultureInfo.InvariantCulture, $"<< /Length {content.Length} >>\nstream\n{content}\nendstream"));
        }

        objects[1] = string.Create(CultureInfo.InvariantCulture, $"<< /Type /Pages /Kids [{string.Join(' ', kids)}] /Count {kids.Count} >>");
        return Serialize(objects);
    }

    private static byte[] Serialize(List<string> objects)
    {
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

    private static string DrawPage(LabelSheetConfig config, LabelContentOptions options, IReadOnlyList<LabelCell?> cells)
    {
        var content = new StringBuilder();
        for (var index = 0; index < cells.Count; index++)
        {
            if (cells[index] is not { } cell)
            {
                continue;
            }

            var column = index % config.Cols;
            var row = index / config.Cols;
            var left = (double)config.MarginLeftMm + (column * (double)(config.LabelWidthMm + config.GapXMm));
            var top = (double)config.MarginTopMm + (row * (double)(config.LabelHeightMm + config.GapYMm));
            var bottom = (double)config.PageHeightMm - top - (double)config.LabelHeightMm;
            new LabelPainter(content, options, left, bottom, (double)config.LabelWidthMm, (double)config.LabelHeightMm).Draw(cell);
        }

        return content.ToString();
    }

    private static string Pt(double millimetres) => (millimetres * PointsPerMm).ToString("0.###", CultureInfo.InvariantCulture);

    /// <summary>
    /// Draws one label. The origin (left, bottom) is the lower left corner of the label on the page, in millimetres; text flows
    /// from the top of the label down to the barcode area at its bottom.
    /// </summary>
    /// <param name="content">The page content stream.</param>
    /// <param name="options">The content options.</param>
    /// <param name="left">The left edge of the label on the page.</param>
    /// <param name="bottom">The bottom edge of the label on the page.</param>
    /// <param name="width">The width of the label.</param>
    /// <param name="height">The height of the label.</param>
    private sealed class LabelPainter(StringBuilder content, LabelContentOptions options, double left, double bottom, double width, double height)
    {
        private double _cursor = PaddingYMm;

        private double InnerWidth => width - (2 * PaddingXMm);

        private double FontSize => (double)options.FontSizePt;

        public void Draw(LabelCell cell)
        {
            var hasBarcode = options.ShowBarcode && cell.Symbol is not null;
            var barcodeShare = options.ShowName || options.ShowPrice ? TextBarcodeShare : BarcodeOnlyShare;
            var barcodeHeight = Math.Max(MinBarcodeHeightMm, height * barcodeShare);
            var textHeight = hasBarcode ? LineHeight(FontSize * BarcodeTextScale) : 0d;
            var limit = hasBarcode ? height - PaddingYMm - textHeight - barcodeHeight : height - PaddingYMm;

            DrawText(cell, limit);
            if (hasBarcode)
            {
                DrawBarcode(cell.Symbol!, limit, barcodeHeight, textHeight);
            }
        }

        private static List<string> Wrap(string text, double size, double widthMm)
        {
            var capacity = Math.Max(1, CharactersThatFit(size, widthMm));
            var lines = new List<string>();
            var current = new StringBuilder();
            foreach (var word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                if (current.Length > 0 && current.Length + 1 + word.Length > capacity)
                {
                    lines.Add(current.ToString());
                    _ = current.Clear();
                }

                _ = current.Append(current.Length > 0 ? " " : string.Empty).Append(word);
                while (current.Length > capacity)
                {
                    lines.Add(current.ToString(0, capacity));
                    _ = current.Remove(0, capacity);
                }
            }

            if (current.Length > 0)
            {
                lines.Add(current.ToString());
            }

            return lines;
        }

        private static string Truncate(string text, double size, double widthMm)
        {
            var capacity = Math.Max(1, CharactersThatFit(size, widthMm));
            return text.Length <= capacity ? text : text[..capacity];
        }

        private static int CharactersThatFit(double size, double widthMm) =>
            (int)Math.Floor(widthMm * PointsPerMm / (size * AverageGlyphWidth));

        private static double LineHeight(double size) => size * LineSpacing / PointsPerMm;

        private void DrawText(LabelCell cell, double limit)
        {
            if (options.ShowName)
            {
                foreach (var line in Wrap(cell.Name, FontSize, InnerWidth).Take(MaxNameLines))
                {
                    Line(line, bold: true, FontSize, limit);
                }
            }

            var meta = new List<string>();
            if (options.ShowSku)
            {
                meta.Add("SKU: " + cell.Sku);
            }

            if (!string.IsNullOrEmpty(cell.Brand))
            {
                meta.Add(cell.Brand);
            }

            if (meta.Count > 0)
            {
                Line(Truncate(string.Join(" - ", meta), FontSize * MetaScale, InnerWidth), bold: false, FontSize * MetaScale, limit);
            }

            if (options.ShowPrice && cell.Price is not null)
            {
                var price = cell.PriceNote is null ? cell.Price : cell.Price + " (" + cell.PriceNote + ")";
                Line(Truncate(price, FontSize * PriceScale, InnerWidth), bold: true, FontSize * PriceScale, limit);
            }
        }

        private void Line(string text, bool bold, double size, double limit)
        {
            var lineHeight = LineHeight(size);
            if (_cursor + lineHeight > limit)
            {
                return;
            }

            AppendText(text, bold, size, left + PaddingXMm, bottom + height - _cursor - (size / PointsPerMm));
            _cursor += lineHeight;
        }

        private void DrawBarcode(BarcodeSymbol symbol, double top, double barcodeHeight, double textHeight)
        {
            var barsBottom = bottom + height - top - barcodeHeight;
            DrawSymbol(symbol, left + PaddingXMm, barsBottom, InnerWidth, barcodeHeight);
            if (!symbol.IsMatrix)
            {
                var size = FontSize * BarcodeTextScale;
                AppendText(Truncate(symbol.Value, size, InnerWidth), bold: false, size, left + PaddingXMm, barsBottom - textHeight + (size * 0.25d / PointsPerMm));
            }
        }

        private void DrawSymbol(BarcodeSymbol symbol, double xMm, double yMm, double widthMm, double heightMm)
        {
            if (symbol.Matrix is { } matrix)
            {
                var module = Math.Min(widthMm, heightMm) / matrix.Size;
                for (var row = 0; row < matrix.Size; row++)
                {
                    for (var column = 0; column < matrix.Size; column++)
                    {
                        if (matrix.IsDark(row, column))
                        {
                            Rectangle(xMm + (column * module), yMm + heightMm - ((row + 1) * module), module, module);
                        }
                    }
                }

                return;
            }

            var modules = symbol.Linear!;
            var unit = widthMm / modules.Count;
            var index = 0;
            while (index < modules.Count)
            {
                if (!modules[index])
                {
                    index++;
                    continue;
                }

                var start = index;
                while (index < modules.Count && modules[index])
                {
                    index++;
                }

                Rectangle(xMm + (start * unit), yMm, (index - start) * unit, heightMm);
            }
        }

        private void Rectangle(double xMm, double yMm, double widthMm, double heightMm) =>
            _ = content.Append(CultureInfo.InvariantCulture, $"{Pt(xMm)} {Pt(yMm)} {Pt(widthMm)} {Pt(heightMm)} re f\n");

        private void AppendText(string text, bool bold, double size, double xMm, double yMm)
        {
            if (text.Length == 0)
            {
                return;
            }

            _ = content.Append(CultureInfo.InvariantCulture, $"BT /{(bold ? "F2" : "F1")} {size.ToString("0.##", CultureInfo.InvariantCulture)} Tf {Pt(xMm)} {Pt(yMm)} Td (");
            foreach (var character in text)
            {
                _ = character switch
                {
                    '\\' or '(' or ')' => content.Append('\\').Append(character),
                    < ' ' or > LatinLimit => content.Append('?'),
                    _ => content.Append(character),
                };
            }

            _ = content.Append(") Tj ET\n");
        }
    }
}
