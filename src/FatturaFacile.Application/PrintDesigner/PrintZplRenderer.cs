// <copyright file="PrintZplRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Writes a resolved template as ZPL II for a 203 dpi Zebra printer, one label per page, UTF-8 text.</summary>
public sealed class PrintZplRenderer : IPrintFormatRenderer
{
    private const double DotsPerMm = 8d;
    private const double DotsPerPoint = 203d / 72d;
    private const int QrMagnification = 6;
    private const int MinBarHeightDots = 40;

    /// <inheritdoc/>
    public string Format => PrintOutputFormats.Zpl;

    /// <inheritdoc/>
    public PrintRenderedOutput Render(PrintRenderModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        var zpl = new StringBuilder();
        foreach (var page in model.Pages)
        {
            _ = zpl.Append(CultureInfo.InvariantCulture, $"^XA\n^CI28\n^PW{Dots(model.Geometry.Width)}\n^LL{Dots(model.Geometry.Height)}\n");
            foreach (var primitive in page)
            {
                _ = zpl.Append(Command(primitive));
            }

            _ = zpl.Append("^XZ\n");
        }

        return new PrintRenderedOutput(Encoding.UTF8.GetBytes(zpl.ToString()), model.Pages.Count);
    }

    private static int Dots(double millimetres) => (int)Math.Round(millimetres * DotsPerMm, MidpointRounding.AwayFromZero);

    private static string Clean(string text) => text.Replace('^', ' ').Replace('~', ' ').Replace('\n', ' ').Replace('\r', ' ');

    private static string Command(PrintPrimitive primitive)
    {
        var origin = string.Create(CultureInfo.InvariantCulture, $"^FO{Dots(primitive.X)},{Dots(primitive.Y)}");
        return primitive.Kind switch
        {
            PrintPrimitiveKind.Text => primitive.Text.Length == 0 ? string.Empty : Text(origin, primitive),
            PrintPrimitiveKind.Line => string.Create(CultureInfo.InvariantCulture, $"{origin}^GB{Math.Max(1, Dots(primitive.Width))},1,1^FS\n"),
            PrintPrimitiveKind.Box => string.Create(CultureInfo.InvariantCulture, $"{origin}^GB{Math.Max(1, Dots(primitive.Width))},{Math.Max(1, Dots(primitive.Height))},2^FS\n"),
            PrintPrimitiveKind.FilledBox => string.Create(CultureInfo.InvariantCulture, $"{origin}^GB{Math.Max(1, Dots(primitive.Width))},{Math.Max(1, Dots(primitive.Height))},{Math.Max(1, Math.Min(Dots(primitive.Width), Dots(primitive.Height)))}^FS\n"),
            PrintPrimitiveKind.Barcode => Barcode(origin, primitive),
            PrintPrimitiveKind.Image or PrintPrimitiveKind.WhiteBox => string.Empty,
            _ => string.Empty,
        };
    }

    private static string Text(string origin, PrintPrimitive primitive)
    {
        var height = (int)Math.Round(primitive.FontSizePt * DotsPerPoint, MidpointRounding.AwayFromZero);
        var align = primitive.Align switch
        {
            "right" => "R",
            "center" => "C",
            _ => "L",
        };
        var block = primitive.Width > 0d ? string.Create(CultureInfo.InvariantCulture, $"^FB{Math.Max(1, Dots(primitive.Width))},1,0,{align}") : string.Empty;
        return string.Create(CultureInfo.InvariantCulture, $"{origin}^A0N,{height},{height}{block}^FD{Clean(primitive.Text)}^FS\n");
    }

    private static string Barcode(string origin, PrintPrimitive primitive)
    {
        var value = Clean(primitive.Text);
        var height = Math.Max(MinBarHeightDots, Dots(primitive.Height));
        return primitive.Symbology switch
        {
            "qr" => string.Create(CultureInfo.InvariantCulture, $"{origin}^BQN,2,{QrMagnification}^FDQA,{value}^FS\n"),
            "ean13" => string.Create(CultureInfo.InvariantCulture, $"{origin}^BEN,{height},Y,N^FD{value}^FS\n"),
            "code128" => string.Create(CultureInfo.InvariantCulture, $"{origin}^BCN,{height},Y,N,N^FD{value}^FS\n"),
            _ => string.Empty,
        };
    }
}
