// <copyright file="PrintEscPosRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// Writes a resolved template as an ESC/POS byte stream for a thermal receipt printer: the elements are placed on character rows of 48 columns
/// (80 mm paper), rules become dashes, barcodes use the printer commands and the paper is cut after every page.
/// </summary>
public sealed class PrintEscPosRenderer : IPrintFormatRenderer
{
    private const int Columns = 48;
    private const double RowToleranceMm = 1.5d;
    private const byte Escape = 0x1B;
    private const byte GroupSeparator = 0x1D;

    /// <inheritdoc/>
    public string Format => PrintOutputFormats.EscPos;

    /// <inheritdoc/>
    public PrintRenderedOutput Render(PrintRenderModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        var bytes = new List<byte> { Escape, (byte)'@' };
        foreach (var page in model.Pages)
        {
            foreach (var row in Rows(page, model.Geometry.Width))
            {
                bytes.AddRange(row.Symbol is { } barcode ? Barcode(barcode) : Latin1(new string(row.Cells).TrimEnd() + "\n"));
            }

            bytes.AddRange([GroupSeparator, (byte)'V', 66, 0]);
        }

        return new PrintRenderedOutput(bytes.ToArray(), model.Pages.Count);
    }

    private static byte[] Latin1(string text) => Encoding.Latin1.GetBytes(new string([.. text.Select(character => character > 255 ? '?' : character)]));

    private static List<Row> Rows(IReadOnlyList<PrintPrimitive> page, double sheetWidth)
    {
        var rows = new List<Row>();
        foreach (var primitive in page.OrderBy(item => item.Y).ThenBy(item => item.X))
        {
            if (primitive.Kind == PrintPrimitiveKind.Barcode)
            {
                rows.Add(new Row(primitive.Y) { Symbol = primitive });
                continue;
            }

            if (rows.Count == 0 || rows[^1].Symbol is not null || primitive.Y - rows[^1].Y > RowToleranceMm)
            {
                rows.Add(new Row(primitive.Y));
            }

            Place(rows[^1].Cells, primitive, sheetWidth);
        }

        return rows;
    }

    private static void Place(char[] cells, PrintPrimitive primitive, double sheetWidth)
    {
        var start = (int)Math.Round(primitive.X / sheetWidth * Columns, MidpointRounding.AwayFromZero);
        var text = primitive.Kind switch
        {
            PrintPrimitiveKind.Line => new string('-', Math.Max(1, (int)Math.Round(primitive.Width / sheetWidth * Columns, MidpointRounding.AwayFromZero))),
            PrintPrimitiveKind.Text => primitive.Text,
            PrintPrimitiveKind.Box or PrintPrimitiveKind.Barcode => string.Empty,
            PrintPrimitiveKind.Image or PrintPrimitiveKind.FilledBox or PrintPrimitiveKind.WhiteBox or PrintPrimitiveKind.Scissors => string.Empty,
            _ => string.Empty,
        };
        var span = Math.Max(1, (int)Math.Round(primitive.Width / sheetWidth * Columns, MidpointRounding.AwayFromZero));
        if (primitive.Kind == PrintPrimitiveKind.Text && primitive.Width > 0d)
        {
            text = text.Length > span ? text[..span] : text;
            start += primitive.Align switch
            {
                "right" => span - text.Length,
                "center" => (span - text.Length) / 2,
                _ => 0,
            };
        }

        for (var offset = 0; offset < text.Length && start + offset < Columns; offset++)
        {
            if (start + offset >= 0)
            {
                cells[start + offset] = text[offset];
            }
        }
    }

    private static byte[] Barcode(PrintPrimitive primitive)
    {
        var data = Encoding.ASCII.GetBytes(primitive.Text);
        var bytes = new List<byte>();
        switch (primitive.Symbology)
        {
            case "qr":
                bytes.AddRange([GroupSeparator, (byte)'(', (byte)'k', 4, 0, 49, 65, 50, 0]);
                bytes.AddRange([GroupSeparator, (byte)'(', (byte)'k', 3, 0, 49, 67, 6]);
                bytes.AddRange([GroupSeparator, (byte)'(', (byte)'k', 3, 0, 49, 69, 48]);
                var length = data.Length + 3;
                bytes.AddRange([GroupSeparator, (byte)'(', (byte)'k', (byte)(length % 256), (byte)(length / 256), 49, 80, 48]);
                bytes.AddRange(data);
                bytes.AddRange([GroupSeparator, (byte)'(', (byte)'k', 3, 0, 49, 81, 48]);
                break;
            case "ean13":
                bytes.AddRange([GroupSeparator, (byte)'k', 67, (byte)data.Length]);
                bytes.AddRange(data);
                break;
            case "code128":
                bytes.AddRange([GroupSeparator, (byte)'h', 60, GroupSeparator, (byte)'k', 73, (byte)(data.Length + 2), (byte)'{', (byte)'B']);
                bytes.AddRange(data);
                break;
            default:
                return [];
        }

        bytes.Add((byte)'\n');
        return [.. bytes];
    }

    private sealed class Row(double y)
    {
        public double Y { get; } = y;

        public char[] Cells { get; } = [.. new string(' ', Columns)];

        public PrintPrimitive? Symbol { get; init; }
    }
}
