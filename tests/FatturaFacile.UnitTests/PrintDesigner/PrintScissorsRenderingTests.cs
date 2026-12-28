// <copyright file="PrintScissorsRenderingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Common.Models;
using FatturaFacile.Application.Inventory.Barcodes;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.UnitTests.PrintDesigner;

/// <summary>The scissors of the perforation line, and the pictures, QR codes and boxes of the ZPL output.</summary>
public sealed class PrintScissorsRenderingTests
{
    private const string Jpeg = "/9j/4AAQSkZJRgABAQEAYABgAAD/2wBDAAMCAgMCAgMDAwMEAwMEBQgFBQQEBQoHBwYIDAoMDAsKCwsNDhIQDQ4RDgsLEBYQERMUFRUVDA8XGBYUGBIUFRT/2wBDAQMEBAUEBQkFBQkUDQsNFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBQUFBT/wAARCAAQABADASIAAhEBAxEB/8QAHwAAAQUBAQEBAQEAAAAAAAAAAAECAwQFBgcICQoL/8QAtRAAAgEDAwIEAwUFBAQAAAF9AQIDAAQRBRIhMUEGE1FhByJxFDKBkaEII0KxwRVS0fAkM2JyggkKFhcYGRolJicoKSo0NTY3ODk6Q0RFRkdISUpTVFVWV1hZWmNkZWZnaGlqc3R1dnd4eXqDhIWGh4iJipKTlJWWl5iZmqKjpKWmp6ipqrKztLW2t7i5usLDxMXGx8jJytLT1NXW19jZ2uHi4+Tl5ufo6erx8vP09fb3+Pn6/8QAHwEAAwEBAQEBAQEBAQAAAAAAAAECAwQFBgcICQoL/8QAtREAAgECBAQDBAcFBAQAAQJ3AAECAxEEBSExBhJBUQdhcRMiMoEIFEKRobHBCSMzUvAVYnLRChYkNOEl8RcYGRomJygpKjU2Nzg5OkNERUZHSElKU1RVVldYWVpjZGVmZ2hpanN0dXZ3eHl6goOEhYaHiImKkpOUlZaXmJmaoqOkpaanqKmqsrO0tba3uLm6wsPExcbHyMnK0tPU1dbX2Nna4uPk5ebn6Onq8vP09fb3+Pn6/9oADAMBAAIRAxEAPwD8qq/qor+Vev6qKAP/2Q==";

    private const string BlackSvg = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 10 10\"><rect width=\"10\" height=\"10\"/></svg>";

    private static readonly byte[] Palette = [0, 0, 0, 255, 255, 255, 255, 0, 0, 0, 0, 255];

    [Fact]
    public void ThePerforationLines_CarryTwoPairsOfScissors()
    {
        var bill = PrintSampleData.For("invoice", "it").QrBill!;

        var primitives = PrintQrBillPainter.Paint(Element(/*lang=json,strict*/ "{\"perforation_scissors_line\":true}"), bill);

        var scissors = primitives.Where(primitive => primitive.Kind == PrintPrimitiveKind.Scissors).ToList();
        Assert.Equal(2, scissors.Count);
        Assert.Equal(("right", 5d, 4d), (scissors[0].Text, scissors[0].Width, scissors[0].Height));
        Assert.Equal(("up", 4d, 5d), (scissors[1].Text, scissors[1].Width, scissors[1].Height));
        Assert.Equal(5, primitives.Count(primitive => primitive.Kind == PrintPrimitiveKind.WhiteBox));
    }

    [Fact]
    public void WithoutAPerforationLine_ThereAreNoScissors()
    {
        var bill = PrintSampleData.For("invoice", "it").QrBill!;

        var primitives = PrintQrBillPainter.Paint(Element(/*lang=json,strict*/ "{\"perforation_scissors_line\":false}"), bill);

        Assert.DoesNotContain(primitives, primitive => primitive.Kind == PrintPrimitiveKind.Scissors);
        Assert.Equal(3, primitives.Count(primitive => primitive.Kind == PrintPrimitiveKind.WhiteBox));
    }

    [Fact]
    public void TheGlyph_IsTwoCrossingBladesAndTwoRings_InBothDirections()
    {
        var right = new PrintPrimitive(PrintPrimitiveKind.Scissors, 10, 20, 5, 4, "right");
        var up = new PrintPrimitive(PrintPrimitiveKind.Scissors, 10, 20, 4, 5, "up");

        var rightBlades = PrintScissorsGlyph.Blades(right);
        var upBlades = PrintScissorsGlyph.Blades(up);
        var rightRings = PrintScissorsGlyph.Rings(right);
        var upRings = PrintScissorsGlyph.Rings(up);

        Assert.Equal(2, rightBlades.Count);
        AssertBlade((11d, 20.8d, 15d, 23.2d), rightBlades[0]);
        AssertBlade((11d, 23.2d, 15d, 20.8d), rightBlades[1]);
        AssertBlade((10.8d, 24d, 13.2d, 20d), upBlades[0]);
        Assert.Equal(2, rightRings.Count);
        Assert.Equal(0.55d, rightRings[0].Radius, precision: 6);
        Assert.Equal(10.6d, rightRings[0].X, precision: 6);
        Assert.Equal(20.8d, rightRings[0].Y, precision: 6);
        Assert.Equal(23.2d, rightRings[1].Y, precision: 6);
        Assert.Equal(10.8d, upRings[0].X, precision: 6);
        Assert.Equal(24.4d, upRings[0].Y, precision: 6);
        _ = Assert.Throws<ArgumentNullException>(() => PrintScissorsGlyph.Blades(null!));
        _ = Assert.Throws<ArgumentNullException>(() => PrintScissorsGlyph.Rings(null!));
    }

    [Fact]
    public void Pdf_DrawsTheScissorsAsLinesAndCircles()
    {
        var model = Model([new PrintPrimitive(PrintPrimitiveKind.Scissors, 10, 20, 5, 4, "right")]);

        var pdf = Encoding.Latin1.GetString(new PrintPdfRenderer(Barcodes()).Render(model).Content.Span);

        Assert.Equal(2, pdf.Split(" l S\n").Length - 1);
        Assert.Equal(2, pdf.Split(" c S\n").Length - 1);
        Assert.Contains("q 0.4 w\n", pdf, StringComparison.Ordinal);
    }

    [Fact]
    public void Zpl_DrawsTheScissorsWithDiagonalsAndEllipses()
    {
        var model = Model([new PrintPrimitive(PrintPrimitiveKind.Scissors, 10, 20, 5, 4, "right")]);

        var zpl = Zpl(model);

        Assert.Contains("^FO88,166^GD32,19,2,B,L^FS", zpl, StringComparison.Ordinal);
        Assert.Contains("^FO88,166^GD32,19,2,B,R^FS", zpl, StringComparison.Ordinal);
        Assert.Equal(2, zpl.Split("^GE").Length - 1);
    }

    [Fact]
    public void EscPos_IgnoresTheScissors()
    {
        var model = Model([new PrintPrimitive(PrintPrimitiveKind.Scissors, 10, 20, 5, 4, "right")]);

        var output = new PrintEscPosRenderer(Barcodes()).Render(model);

        Assert.Equal(1, output.PageCount);
    }

    [Fact]
    public void Zpl_PrintsAPictureAsAOneBitGraphicField()
    {
        var gif = PrintTestImages.Gif(4, 2, Palette, [0, 1, 0, 1, 1, 0, 1, 0]);
        var model = Model([new PrintPrimitive(PrintPrimitiveKind.Image, 5, 5, 4, 2, "Brand.Logo")], new PrintImage("logo.gif", gif));

        var zpl = Zpl(model);

        var expected = "^FO40,40^GFA,64,64,4," + string.Concat(Enumerable.Repeat("FF00FF00", 8)) + string.Concat(Enumerable.Repeat("00FF00FF", 8)) + "^FS";
        Assert.Contains(expected, zpl, StringComparison.Ordinal);
    }

    [Fact]
    public void Zpl_ScalesAPictureIntoItsBox_AndPrintsTransparencyAsPaper()
    {
        var gif = PrintTestImages.Gif(2, 1, Palette, [0, 1], transparent: 1);
        var model = Model([new PrintPrimitive(PrintPrimitiveKind.Image, 0, 0, 10, 10, "Brand.Logo")], new PrintImage("logo.gif", gif));

        var zpl = Zpl(model);

        var expected = "^FO0,0^GFA,400,400,10," + string.Concat(Enumerable.Repeat("FFFFFFFFFF0000000000", 40)) + "^FS";
        Assert.Contains(expected, zpl, StringComparison.Ordinal);
    }

    [Fact]
    public void Zpl_PrintsAJpegAndAnSvgToo()
    {
        var images = new Dictionary<string, PrintImage>(StringComparer.Ordinal)
        {
            ["Brand.Logo"] = new("logo.jpg", Convert.FromBase64String(Jpeg)),
            ["Brand.SecondaryLogo"] = new("logo.svg", Encoding.UTF8.GetBytes(BlackSvg)),
        };
        var model = Model(
            [
                new PrintPrimitive(PrintPrimitiveKind.Image, 0, 0, 4, 4, "Brand.Logo"),
                new PrintPrimitive(PrintPrimitiveKind.Image, 0, 10, 4, 4, "Brand.SecondaryLogo"),
            ],
            images);

        var zpl = Zpl(model);

        Assert.Equal(2, zpl.Split("^GFA,").Length - 1);
        Assert.Contains("^FO0,0^GFA,128,128,4,", zpl, StringComparison.Ordinal);
        Assert.Contains("^FO0,80^GFA,128,128,4," + string.Concat(Enumerable.Repeat("FFFFFFFF", 32)) + "^FS", zpl, StringComparison.Ordinal);
    }

    [Fact]
    public void Zpl_SkipsPicturesThatCannotBePrinted()
    {
        var images = new Dictionary<string, PrintImage>(StringComparer.Ordinal)
        {
            ["Brand.Logo"] = new("logo.bin", new byte[] { 1, 2, 3 }),
            ["Huge"] = new("huge.svg", Encoding.UTF8.GetBytes(BlackSvg)),
        };
        var model = Model(
            [
                new PrintPrimitive(PrintPrimitiveKind.Image, 0, 0, 4, 4, "Brand.Logo"),
                new PrintPrimitive(PrintPrimitiveKind.Image, 0, 0, 4, 4, "Missing"),
                new PrintPrimitive(PrintPrimitiveKind.Image, 0, 0, 0, 4, "Huge"),
                new PrintPrimitive(PrintPrimitiveKind.Image, 0, 0, 250, 250, "Huge"),
            ],
            images);

        var zpl = Zpl(model);

        Assert.DoesNotContain("^GF", zpl, StringComparison.Ordinal);
    }

    [Fact]
    public void Zpl_PrintsAQrCodeAtTheSizeOfItsBox()
    {
        var model = Model([new PrintPrimitive(PrintPrimitiveKind.Barcode, 10, 10, 46, 46, "SPC", Symbology: "qr")]);

        var zpl = Zpl(model);

        Assert.Contains("^FO80,80^GFA,16928,16928,46,", zpl, StringComparison.Ordinal);
        Assert.DoesNotContain("^BQ", zpl, StringComparison.Ordinal);
    }

    [Fact]
    public void Zpl_FallsBackToTheNativeQrCode_WhenTheBoxHasNoSizeOrTheEncoderFailsOrTheBitmapIsTooLarge()
    {
        var unsized = Model([new PrintPrimitive(PrintPrimitiveKind.Barcode, 10, 10, 0, 0, "SPC", Symbology: "qr")]);
        var sized = Model([new PrintPrimitive(PrintPrimitiveKind.Barcode, 10, 10, 20, 20, "SPC", Symbology: "qr")]);
        var oversized = Model([new PrintPrimitive(PrintPrimitiveKind.Barcode, 10, 10, 2000, 2000, "SPC", Symbology: "qr")]);
        var failing = new Mock<IQrCodeEncoder>();
        _ = failing.Setup(encoder => encoder.Encode(It.IsAny<string>())).Throws(new InvalidOperationException("no"));

        Assert.Contains("^BQN,2,6^FDQA,SPC^FS", Zpl(unsized), StringComparison.Ordinal);
        Assert.Contains("^BQN,2,6^FDQA,SPC^FS", Encoding.UTF8.GetString(new PrintZplRenderer(new BarcodeService(failing.Object)).Render(sized).Content.Span), StringComparison.Ordinal);
        Assert.Contains("^BQN,2,6^FDQA,SPC^FS", Zpl(oversized), StringComparison.Ordinal);
    }

    [Fact]
    public void Zpl_TheSwissPaymentPart_KeepsItsQrCodeItsCrossAndItsScissors()
    {
        var bill = PrintSampleData.For("invoice", "it").QrBill!;
        var primitives = PrintQrBillPainter.Paint(Element(/*lang=json,strict*/ "{\"perforation_scissors_line\":true}"), bill);

        var zpl = Zpl(new PrintRenderModel(PrintPageGeometry.Of("a4", "portrait"), "it", [primitives]));

        Assert.Contains("^GFA,16928,16928,46,", zpl, StringComparison.Ordinal);
        Assert.Contains(",W^FS", zpl, StringComparison.Ordinal);
        Assert.Contains("^GD", zpl, StringComparison.Ordinal);
    }

    private static void AssertBlade((double X0, double Y0, double X1, double Y1) expected, (double X0, double Y0, double X1, double Y1) actual)
    {
        Assert.Equal(expected.X0, actual.X0, precision: 6);
        Assert.Equal(expected.Y0, actual.Y0, precision: 6);
        Assert.Equal(expected.X1, actual.X1, precision: 6);
        Assert.Equal(expected.Y1, actual.Y1, precision: 6);
    }

    private static string Zpl(PrintRenderModel model) => Encoding.UTF8.GetString(new PrintZplRenderer(Barcodes()).Render(model).Content.Span);

    private static PrintRenderModel Model(PrintPrimitive[] primitives, params PrintImage[] images) =>
        Model(primitives, images.Take(1).ToDictionary(_ => "Brand.Logo", image => image, StringComparer.Ordinal));

    private static PrintRenderModel Model(PrintPrimitive[] primitives, Dictionary<string, PrintImage> images) =>
        new(PrintPageGeometry.Of("a4", "portrait"), "it", [primitives]) { Images = images };

    private static BarcodeService Barcodes()
    {
        var encoder = new Mock<IQrCodeEncoder>();
        _ = encoder.Setup(e => e.Encode(It.IsAny<string>())).Returns(() =>
        {
            var matrix = new QrCodeMatrix(21);
            matrix.Set(0, 0, true);
            return matrix;
        });
        return new BarcodeService(encoder.Object);
    }

    private static PrintLayoutElement Element(string config) =>
        Assert.Single(PrintLayoutWalker.Flatten(JsonElement.Parse("{\"elements\":[{\"id\":\"b\",\"type\":\"swiss_qr_bill\",\"x\":0,\"y\":192,\"width\":210,\"height\":105,\"qr_bill\":" + config + "}]}")));
}
