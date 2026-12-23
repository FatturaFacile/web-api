// <copyright file="PrintPdfPicturesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Common.Models;
using FatturaFacile.Application.Inventory.Barcodes;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.UnitTests.PrintDesigner;

/// <summary>The PDF renderer: the pictures of the letterhead, the embedded XML, the fills and the euro sign; and the other formats on the new primitives.</summary>
public sealed class PrintPdfPicturesTests
{
    private static readonly byte[] Xml = Encoding.UTF8.GetBytes("<FatturaElettronica>caffè</FatturaElettronica>");

    [Fact]
    public void Pdf_DrawsAPictureWithItsProportionsAndItsTransparency()
    {
        var rgba = PrintTestImages.Png(4, 2, colorType: 6, (x, _) => [10, 20, 30, (byte)(100 + x)]);
        var model = Model([new PrintPrimitive(PrintPrimitiveKind.Image, 15, 10, 50, 20, "Brand.Logo")], new Dictionary<string, PrintImage>(StringComparer.Ordinal) { ["Brand.Logo"] = new("logo.png", rgba) });

        var pdf = Text(new PrintPdfRenderer(Barcodes()).Render(model));

        Assert.Contains("/Subtype /Image /Width 4 /Height 2 /ColorSpace /DeviceRGB", pdf, StringComparison.Ordinal);
        Assert.Contains("/SMask ", pdf, StringComparison.Ordinal);
        Assert.Contains("/XObject << /Im1 ", pdf, StringComparison.Ordinal);
        Assert.Contains("q 113.386 0 0 56.693 42.52 ", pdf, StringComparison.Ordinal);
        Assert.Contains("cm /Im1 Do Q", pdf, StringComparison.Ordinal);
    }

    [Fact]
    public void Pdf_WritesJpegAsItIsAndOpaquePngCompressed()
    {
        var jpeg = PrintTestImages.Jpeg(30, 20);
        var gray = PrintTestImages.Png(2, 2, colorType: 0, (x, y) => [(byte)(x + y)]);
        var images = new Dictionary<string, PrintImage>(StringComparer.Ordinal)
        {
            ["Brand.Logo"] = new("logo.jpg", jpeg),
            ["Brand.SecondaryLogo"] = new("second.png", gray),
        };
        var model = Model(
            [new PrintPrimitive(PrintPrimitiveKind.Image, 10, 10, 30, 30, "Brand.Logo"), new PrintPrimitive(PrintPrimitiveKind.Image, 60, 10, 30, 30, "Brand.SecondaryLogo")],
            images);

        var pdf = Text(new PrintPdfRenderer(Barcodes()).Render(model));

        Assert.Contains("/Filter /DCTDecode", pdf, StringComparison.Ordinal);
        Assert.Contains("/ColorSpace /DeviceGray /BitsPerComponent 8 /Filter /FlateDecode", pdf, StringComparison.Ordinal);
        Assert.DoesNotContain("/SMask", pdf, StringComparison.Ordinal);
        Assert.Contains("/Im1 Do Q", pdf, StringComparison.Ordinal);
        Assert.Contains("/Im2 Do Q", pdf, StringComparison.Ordinal);
    }

    [Fact]
    public void Pdf_SkipsPicturesItCannotDraw()
    {
        var images = new Dictionary<string, PrintImage>(StringComparer.Ordinal) { ["Brand.Logo"] = new("logo.gif", "GIF89a......"u8.ToArray()) };
        var model = Model(
            [
                new PrintPrimitive(PrintPrimitiveKind.Image, 10, 10, 30, 30, "Brand.Logo"),
                new PrintPrimitive(PrintPrimitiveKind.Image, 10, 10, 30, 30, "Brand.Missing"),
                new PrintPrimitive(PrintPrimitiveKind.Image, 10, 10, 0, 0, "Brand.Logo"),
            ],
            images);

        var pdf = Text(new PrintPdfRenderer(Barcodes()).Render(model));

        Assert.DoesNotContain("/XObject", pdf, StringComparison.Ordinal);
        Assert.DoesNotContain(" Do Q", pdf, StringComparison.Ordinal);
    }

    [Fact]
    public void Pdf_SkipsAPictureWithoutSize()
    {
        var png = PrintTestImages.Png(2, 2, colorType: 2, (x, y) => [(byte)x, (byte)y, 0]);
        var model = Model([new PrintPrimitive(PrintPrimitiveKind.Image, 10, 10, 0, 20, "Brand.Logo")], new Dictionary<string, PrintImage>(StringComparer.Ordinal) { ["Brand.Logo"] = new("l.png", png) });

        var pdf = Text(new PrintPdfRenderer(Barcodes()).Render(model));

        Assert.Contains("/XObject", pdf, StringComparison.Ordinal);
        Assert.DoesNotContain(" Do Q", pdf, StringComparison.Ordinal);
    }

    [Fact]
    public void Pdf_EmbedsTheFatturaPaXml()
    {
        var model = Model([], NoImages()) with
        {
            Attachments = [new PrintAttachment("IT01234567890_00001.xml", "application/xml", Xml)],
        };

        var output = new PrintPdfRenderer(Barcodes()).Render(model);

        var pdf = Text(output);
        Assert.True(output.XmlEmbedded);
        Assert.Contains("/Type /EmbeddedFile /Subtype /application#2Fxml /Params << /Size ", pdf, StringComparison.Ordinal);
        Assert.Contains("/Type /Filespec /F (IT01234567890_00001.xml) /UF (IT01234567890_00001.xml) /AFRelationship /Alternative", pdf, StringComparison.Ordinal);
        Assert.Contains("/Names << /EmbeddedFiles << /Names [(IT01234567890_00001.xml) ", pdf, StringComparison.Ordinal);
        Assert.Contains("/AF [", pdf, StringComparison.Ordinal);
        Assert.Contains("<FatturaElettronica>", pdf, StringComparison.Ordinal);
        Assert.StartsWith("%PDF-1.4", pdf, StringComparison.Ordinal);
        Assert.EndsWith("%%EOF\n", pdf, StringComparison.Ordinal);
    }

    [Fact]
    public void Pdf_EmbedsOtherFilesWithASafeName_WithoutClaimingTheXml()
    {
        var model = Model([], NoImages()) with
        {
            Attachments = [new PrintAttachment("notes (1)?.txt", "text/plain", "hi"u8.ToArray()), new PrintAttachment(string.Empty, "text/plain", "x"u8.ToArray())],
        };

        var output = new PrintPdfRenderer(Barcodes()).Render(model);

        var pdf = Text(output);
        Assert.False(output.XmlEmbedded);
        Assert.Contains("(notes__1__.txt)", pdf, StringComparison.Ordinal);
        Assert.Contains("(attachment)", pdf, StringComparison.Ordinal);
        Assert.Contains("/Subtype /text#2Fplain", pdf, StringComparison.Ordinal);
    }

    [Fact]
    public void Pdf_WithoutAttachmentsOrPicturesHasNeitherNamesNorXObjects()
    {
        var output = new PrintPdfRenderer(Barcodes()).Render(Model([new PrintPrimitive(PrintPrimitiveKind.Text, 5, 5, 40, 5, "Plain")], NoImages()));

        var pdf = Text(output);
        Assert.False(output.XmlEmbedded);
        Assert.DoesNotContain("/EmbeddedFile", pdf, StringComparison.Ordinal);
        Assert.DoesNotContain("/AF", pdf, StringComparison.Ordinal);
        Assert.DoesNotContain("/XObject", pdf, StringComparison.Ordinal);
        Assert.Contains("(Plain) Tj", pdf, StringComparison.Ordinal);
    }

    [Fact]
    public void Pdf_FillsBlackAndWhiteBoxes_AndWritesTheEuroSign()
    {
        PrintPrimitive[] primitives =
        [
            new(PrintPrimitiveKind.FilledBox, 10, 10, 7, 7),
            new(PrintPrimitiveKind.WhiteBox, 11, 11, 2, 2),
            new(PrintPrimitiveKind.Text, 5, 40, 60, 5, "€ 5.00"),
        ];

        var pdf = Text(new PrintPdfRenderer(Barcodes()).Render(Model(primitives, NoImages())));

        Assert.Contains("1 g\n", pdf, StringComparison.Ordinal);
        Assert.Contains("0 g\n", pdf, StringComparison.Ordinal);
        Assert.Equal(2, pdf.Split(" re f\n").Length - 1);
        Assert.Contains("(\\200 5.00) Tj", pdf, StringComparison.Ordinal);
    }

    [Fact]
    public void Zpl_PrintsFilledAndWhiteBoxes_AndSkipsAPictureThatIsNotThere()
    {
        PrintPrimitive[] primitives =
        [
            new(PrintPrimitiveKind.FilledBox, 10, 10, 7, 7),
            new(PrintPrimitiveKind.WhiteBox, 11, 11, 2, 2),
            new(PrintPrimitiveKind.Image, 20, 20, 10, 10, "Brand.Logo"),
        ];

        var zpl = Encoding.UTF8.GetString(new PrintZplRenderer(Barcodes()).Render(Model(primitives, NoImages())).Content.Span);

        Assert.Contains("^FO80,80^GB56,56,56^FS", zpl, StringComparison.Ordinal);
        Assert.Contains("^FO88,88^GB16,16,16,W^FS", zpl, StringComparison.Ordinal);
        Assert.DoesNotContain("Brand.Logo", zpl, StringComparison.Ordinal);
        Assert.DoesNotContain("^GF", zpl, StringComparison.Ordinal);
    }

    [Fact]
    public void EscPos_IgnoresFilledBoxesAndPicturesThatAreNotThere()
    {
        PrintPrimitive[] primitives =
        [
            new(PrintPrimitiveKind.FilledBox, 10, 10, 7, 7),
            new(PrintPrimitiveKind.WhiteBox, 11, 11, 2, 2),
            new(PrintPrimitiveKind.Image, 20, 20, 10, 10, "Brand.Logo"),
            new(PrintPrimitiveKind.Text, 5, 40, 60, 5, "Ticket"),
        ];

        var output = new PrintEscPosRenderer(Barcodes()).Render(Model(primitives, NoImages()));

        Assert.Contains("Ticket", Encoding.Latin1.GetString(output.Content.Span), StringComparison.Ordinal);
    }

    [Fact]
    public void Document_WritesAConsistentCrossReferenceTable()
    {
        var document = new PrintPdfDocument();
        var catalog = document.Reserve();
        var pages = document.Add("<< /Type /Pages /Kids [] /Count 0 >>");
        var stream = document.AddStream("/Type /Test", [1, 2, 3]);
        document.Set(catalog, "<< /Type /Catalog /Pages 2 0 R >>");

        var bytes = document.Build(catalog);

        var text = Encoding.Latin1.GetString(bytes);
        Assert.Equal((1, 2, 3), (catalog, pages, stream));
        Assert.Contains("xref\n0 4\n", text, StringComparison.Ordinal);
        Assert.Contains("/Root 1 0 R", text, StringComparison.Ordinal);
        Assert.Contains("<< /Type /Test /Length 3 >>\nstream\n", text, StringComparison.Ordinal);
        var startxref = int.Parse(text[(text.LastIndexOf("startxref\n", StringComparison.Ordinal) + 10)..].Split('\n')[0], System.Globalization.CultureInfo.InvariantCulture);
        Assert.StartsWith("xref", text[startxref..], StringComparison.Ordinal);
        _ = Assert.Throws<ArgumentNullException>(() => document.Add(null!));
        _ = Assert.Throws<ArgumentNullException>(() => document.Set(1, null!));
        _ = Assert.Throws<ArgumentNullException>(() => document.AddStream(null!, []));
    }

    private static string Text(PrintRenderedOutput output) => Encoding.Latin1.GetString(output.Content.Span);

    private static Dictionary<string, PrintImage> NoImages() => new(0, StringComparer.Ordinal);

    private static PrintRenderModel Model(PrintPrimitive[] primitives, Dictionary<string, PrintImage> images) =>
        new(PrintPageGeometry.Of("a4", "portrait"), "it", [primitives]) { Images = images };

    private static BarcodeService Barcodes()
    {
        var encoder = new Mock<IQrCodeEncoder>();
        _ = encoder.Setup(e => e.Encode(It.IsAny<string>())).Returns(new QrCodeMatrix(21));
        return new BarcodeService(encoder.Object);
    }
}
