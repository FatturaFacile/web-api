// <copyright file="PrintEscPosGraphicsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Inventory.Barcodes;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Application.Strategies.Swiss;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Infrastructure.SwissFiscal;

namespace FatturaFacile.UnitTests.PrintDesigner;

/// <summary>Pictures, QR codes and the Swiss payment part of the ESC/POS output.</summary>
public sealed class PrintEscPosGraphicsTests
{
    private const string Raster = "\u001dv0\0";

    [Fact]
    public void Picture_IsPrintedAsARasterImageAtItsSize_WhereItStandsOnTheSheet()
    {
        const string svg = "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 10 10\"><rect width=\"10\" height=\"10\"/></svg>";
        var model = Model([new PrintPrimitive(PrintPrimitiveKind.Image, 105, 0, 2, 2, "Brand.Logo")]) with
        {
            Images = new Dictionary<string, PrintImage>(StringComparer.Ordinal) { ["Brand.Logo"] = new("logo.svg", Encoding.UTF8.GetBytes(svg)) },
        };

        var text = Text(model);

        // 16 x 16 dots after 288 blank ones: 38 bytes per row, the last two black.
        var row = new string('\0', 36) + "\u00ff\u00ff";
        Assert.Contains(Raster + "&\0\u0010\0" + string.Concat(Enumerable.Repeat(row, 16)), text, StringComparison.Ordinal);
    }

    [Fact]
    public void Picture_ThatCannotBeReadOrHasNoSizeIsLeftOut()
    {
        var model = Model(
        [
            new PrintPrimitive(PrintPrimitiveKind.Image, 0, 0, 4, 4, "Brand.Logo"),
            new PrintPrimitive(PrintPrimitiveKind.Image, 0, 10, 4, 4, "Missing"),
            new PrintPrimitive(PrintPrimitiveKind.Image, 0, 20, 0, 4, "Brand.Logo"),
        ]) with
        {
            Images = new Dictionary<string, PrintImage>(StringComparer.Ordinal) { ["Brand.Logo"] = new("logo.bin", new byte[] { 1, 2, 3 }) },
        };

        Assert.DoesNotContain(Raster, Text(model), StringComparison.Ordinal);
    }

    [Fact]
    public void QrCode_IsPrintedAsARasterImage_AndFallsBackToThePrinterCommand()
    {
        var model = Model([new PrintPrimitive(PrintPrimitiveKind.Barcode, 10, 10, 30, 30, "https://example.test", Symbology: "qr")]);
        var failing = new Mock<IQrCodeEncoder>();
        _ = failing.Setup(encoder => encoder.Encode(It.IsAny<string>())).Throws(new InvalidOperationException("no"));

        // 240 dots, centred: 168 blank dots and 51 bytes per row.
        Assert.Contains(Raster + "3\0\u00f0\0", Text(model), StringComparison.Ordinal);
        var fallback = Encoding.Latin1.GetString(new PrintEscPosRenderer(new BarcodeService(failing.Object)).Render(model).Content.Span);
        Assert.Contains("\u001d(k", fallback, StringComparison.Ordinal);
        Assert.DoesNotContain(Raster, fallback, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void PaymentPart_IsListedInOneColumnWithItsQrCode(bool complete)
    {
        var request = new SwissQrBillRequest(
            "CH4431999123000889012",
            new SwissQrBillAddress("Example AG", "Bahnhofstrasse", "1", "8001", "Zurich", "CH"),
            complete ? 1949.75m : null,
            "CHF",
            complete ? new SwissQrBillAddress("Debtor SA", null, null, "1000", "Lausanne", "CH") : null,
            complete ? "QRR" : "NON",
            complete ? "210000000003139471430009017" : string.Empty,
            complete ? "Order 15" : null);
        var element = new PrintLayoutElement(JsonElement.Parse("{\"type\":\"swiss_qr_bill\",\"width\":210,\"height\":105}"), 0, 192, null);
        var bill = new PrintQrBillData(request, "SPC");
        var model = Model([.. PrintQrBillPainter.Paint(element, bill)]) with { QrBill = bill };

        var text = Text(model);

        Assert.Contains(Raster + ";\0", text, StringComparison.Ordinal);
        Assert.Contains("Example AG", text, StringComparison.Ordinal);
        Assert.Contains("CH44 3199 9123 0008 8901 2", text, StringComparison.Ordinal);
        Assert.Equal(2, text.Split("Example AG").Length);
        Assert.DoesNotContain("----", text, StringComparison.Ordinal);
        Assert.Equal(complete, text.Contains("1 949.75", StringComparison.Ordinal));
        Assert.Equal(complete, text.Contains("Debtor SA", StringComparison.Ordinal));
        Assert.Equal(complete, text.Contains("Order 15", StringComparison.Ordinal));
    }

    [Fact]
    public void SwissCross_PutsAWhiteCrossOnABlackFieldInTheMiddle()
    {
        var dots = new bool[368 * 368];

        PrintEscPosBitmap.SwissCross(dots, 368);

        Assert.False(dots[(184 * 368) + 184]);
        Assert.True(dots[(166 * 368) + 166]);
        Assert.False(dots[0]);
    }

    private static PrintRenderModel Model(IReadOnlyList<PrintPrimitive> primitives) =>
        new(new PrintPageGeometry("a4", "portrait", 210, 297), "en", [primitives]);

    private static string Text(PrintRenderModel model) =>
        Encoding.Latin1.GetString(new PrintEscPosRenderer(new BarcodeService(new SwissQrCodeEncoder())).Render(model).Content.Span);
}
