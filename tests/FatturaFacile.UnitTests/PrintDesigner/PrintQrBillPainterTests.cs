// <copyright file="PrintQrBillPainterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Application.Strategies.Swiss;
using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.UnitTests.PrintDesigner;

/// <summary>The Swiss payment part drawn inside the swiss_qr_bill frame: SIX layout, payload and Swiss cross.</summary>
public sealed class PrintQrBillPainterTests
{
    private const string DefaultConfig = /*lang=json,strict*/ "{\"perforation_scissors_line\":true}";

    [Fact]
    public void Paint_DrawsTheReceiptTheQrCodeAndThePaymentSection()
    {
        var bill = PrintSampleData.For("invoice", "it").QrBill!;

        var primitives = PrintQrBillPainter.Paint(Element(DefaultConfig), bill);

        var qr = Assert.Single(primitives, primitive => primitive.Kind == PrintPrimitiveKind.Barcode);
        Assert.Equal((67d, 209d, 46d, 46d), (qr.X, qr.Y, qr.Width, qr.Height));
        Assert.Equal("qr", qr.Symbology);
        Assert.Equal(bill.Payload, qr.Text);
        Assert.StartsWith("SPC\n0200\n1\n", bill.Payload, StringComparison.Ordinal);
        Assert.Equal(1, primitives.Count(primitive => primitive.Kind == PrintPrimitiveKind.FilledBox));
        Assert.Equal(5, primitives.Count(primitive => primitive.Kind == PrintPrimitiveKind.WhiteBox));
        Assert.Equal(2, Texts(primitives, "CH44 3199 9123 0008 8901 2").Count);
        Assert.Equal(2, Texts(primitives, "21 00000 00003 13947 14300 09017").Count);
        Assert.Equal(2, Texts(primitives, "324.30").Count);
        Assert.Equal(2, Texts(primitives, "CHF").Count);
        Assert.Single(Texts(primitives, "Invoice 2026-0001"));
        Assert.Equal(2, Texts(primitives, "Sample Customer AG").Count);
        var title = Assert.Single(Texts(primitives, "Receipt"));
        Assert.Equal((11d, true), (title.FontSizePt, title.Bold));
        Assert.Equal(6d, Assert.Single(Texts(primitives, "Acceptance point")).FontSizePt);
        Assert.Equal("right", Assert.Single(Texts(primitives, "Acceptance point")).Align);
        Assert.Equal(10d, Texts(primitives, "324.30").Max(primitive => primitive.FontSizePt));
        Assert.Contains(primitives, primitive => primitive.Kind == PrintPrimitiveKind.Line && Math.Abs(primitive.Width - 1d) < 0.01d);
        Assert.Contains(primitives, primitive => primitive.Kind == PrintPrimitiveKind.Box && Math.Abs(primitive.Width - 0d) < 0.01d && Math.Abs(primitive.X - 62d) < 0.01d);
        Assert.All(primitives.Where(primitive => primitive.Kind == PrintPrimitiveKind.Text), primitive => Assert.True(primitive.Y is >= 192d and < 297d));
    }

    [Fact]
    public void Paint_UsesTheTranslatedLabelsAndFallsBackToEnglish()
    {
        var bill = PrintSampleData.For("invoice", "it").QrBill! with
        {
            Labels = new Dictionary<string, string>(StringComparer.Ordinal) { [PrintQrBillLabels.Receipt] = "Ricevuta", [PrintQrBillLabels.PaymentPart] = string.Empty },
        };

        var primitives = PrintQrBillPainter.Paint(Element(DefaultConfig), bill);

        Assert.Single(Texts(primitives, "Ricevuta"));
        Assert.Empty(Texts(primitives, "Receipt"));
        Assert.Single(Texts(primitives, "Payment part"));
        Assert.Equal(2, Texts(primitives, "Currency").Count);
    }

    [Fact]
    public void Paint_ShowsBlankFieldsWhenTheDebtorAndTheAmountAreUnknown()
    {
        var sample = PrintSampleData.For("invoice", "it").QrBill!;
        var open = new SwissQrBillRequest(sample.Request.Account, sample.Request.Creditor, Amount: null, "CHF", Debtor: null, "NON", string.Empty, UnstructuredMessage: null);

        var primitives = PrintQrBillPainter.Paint(Element(DefaultConfig), sample with { Request = open });

        Assert.Equal(2, Texts(primitives, "Payable by (name/address)").Count);
        Assert.Empty(Texts(primitives, "Reference"));
        Assert.Empty(Texts(primitives, "Additional information"));
        Assert.Empty(Texts(primitives, "324.30"));
        Assert.Equal(16, primitives.Count(primitive => primitive.Kind == PrintPrimitiveKind.Line && Math.Abs(primitive.Width - 3d) < 0.01d));
    }

    [Fact]
    public void Paint_PrintsTheCountryOfAForeignDebtor()
    {
        var sample = PrintSampleData.For("invoice", "it").QrBill!;
        var request = sample.Request with { Debtor = new SwissQrBillAddress("Kunde GmbH", "Unter den Linden", "1", "10117", "Berlin", "DE") };

        var primitives = PrintQrBillPainter.Paint(Element(DefaultConfig), sample with { Request = request });

        Assert.Equal(2, Texts(primitives, "DE-10117 Berlin").Count);
    }

    [Fact]
    public void Paint_HonoursTheSizesAndThePerforationOfTheElement()
    {
        var bill = PrintSampleData.For("invoice", "it").QrBill!;
        const string config = /*lang=json,strict*/ "{\"perforation_scissors_line\":false,\"title_pt\":11,\"receipt_heading_pt\":7,\"payment_value_pt\":9}";

        var primitives = PrintQrBillPainter.Paint(Element(config), bill);

        Assert.DoesNotContain(primitives, primitive => primitive.Kind == PrintPrimitiveKind.Line && Math.Abs(primitive.Width - 1d) < 0.01d);
        Assert.Equal(7d, Assert.Single(Texts(primitives, "Acceptance point")).FontSizePt);
        Assert.Equal(9d, Texts(primitives, "324.30").Max(primitive => primitive.FontSizePt));
    }

    [Fact]
    public void Paint_WithoutAConfigurationUsesTheStyleGuideSizes()
    {
        var bill = PrintSampleData.For("invoice", "it").QrBill!;
        var element = Assert.Single(PrintLayoutWalker.Flatten(JsonElement.Parse("{\"elements\":[{\"id\":\"b\",\"type\":\"swiss_qr_bill\",\"x\":0,\"y\":192,\"width\":210,\"height\":105}]}")));

        var primitives = PrintQrBillPainter.Paint(element, bill);

        Assert.Contains(primitives, primitive => primitive.Kind == PrintPrimitiveKind.Line && Math.Abs(primitive.Width - 1d) < 0.01d);
        Assert.Equal(6d, Assert.Single(Texts(primitives, "Acceptance point")).FontSizePt);
    }

    [Fact]
    public void Paint_RefusesNullArguments()
    {
        var bill = PrintSampleData.For("invoice", "it").QrBill!;

        _ = Assert.Throws<ArgumentNullException>(() => PrintQrBillPainter.Paint(null!, bill));
        _ = Assert.Throws<ArgumentNullException>(() => PrintQrBillPainter.Paint(Element(DefaultConfig), null!));
    }

    [Fact]
    public void Labels_HaveAnEnglishTextAndATranslationKeyForEveryKey()
    {
        foreach (var key in PrintQrBillLabels.Keys)
        {
            Assert.False(string.IsNullOrEmpty(PrintQrBillLabels.English(key)));
            Assert.Equal("printDesigner.qrBill." + key, PrintQrBillLabels.TranslationKey(key));
        }

        Assert.Equal("Other", PrintQrBillLabels.English("Other"));
    }

    private static List<PrintPrimitive> Texts(IReadOnlyList<PrintPrimitive> primitives, string text) =>
        [.. primitives.Where(primitive => primitive.Kind == PrintPrimitiveKind.Text && string.Equals(primitive.Text, text, StringComparison.Ordinal))];

    private static PrintLayoutElement Element(string config) =>
        Assert.Single(PrintLayoutWalker.Flatten(JsonElement.Parse("{\"elements\":[{\"id\":\"b\",\"type\":\"swiss_qr_bill\",\"x\":0,\"y\":192,\"width\":210,\"height\":105,\"qr_bill\":" + config + "}]}")));
}
