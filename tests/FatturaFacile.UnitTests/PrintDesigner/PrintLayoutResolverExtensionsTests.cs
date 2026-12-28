// <copyright file="PrintLayoutResolverExtensionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Domain.PrintDesigner;
using static FatturaFacile.Domain.PrintDesigner.PrintLayoutBuilder;

namespace FatturaFacile.UnitTests.PrintDesigner;

/// <summary>The layout resolver on the elements of the system templates: last page, reserved space, captions, pictures and the payment part.</summary>
public sealed class PrintLayoutResolverExtensionsTests
{
    private static readonly Dictionary<string, string> Values = new(StringComparer.Ordinal)
    {
        ["Document.Number"] = "INV-1",
        ["Caption.Description"] = "Descrizione",
        ["Caption.VatRate"] = "IVA %",
    };

    [Fact]
    public void ElementsOnTheLastPage_AreDrawnOnlyThere()
    {
        var layout = Layout(
            Text("first", new PrintArea(10, 10, 100, 8), "{{Document.Number}}", 10d),
            Text("totals", new PrintArea(10, 250, 100, 8), "Totals", 10d).OnLastPage(),
            Table("lines", new PrintArea(10, 40, 190, 200), 9d, 0d, ("Line.Description", "D", 100d)));

        var model = PrintLayoutResolver.Resolve(Draft(layout), Data(60));

        Assert.Equal(2, model.Pages.Count);
        Assert.DoesNotContain(model.Pages[0], primitive => string.Equals(primitive.Text, "Totals", StringComparison.Ordinal));
        Assert.Contains(model.Pages[1], primitive => string.Equals(primitive.Text, "Totals", StringComparison.Ordinal));
        Assert.Contains(model.Pages[0], primitive => string.Equals(primitive.Text, "INV-1", StringComparison.Ordinal));
        Assert.DoesNotContain(model.Pages[1], primitive => string.Equals(primitive.Text, "INV-1", StringComparison.Ordinal));
    }

    [Fact]
    public void AReservedBottom_ShortensEveryPageOfTheTable()
    {
        var plain = Layout(Table("lines", new PrintArea(10, 40, 190, 200), 9d, 0d, ("Line.Description", "D", 100d)));
        var reserved = Layout(Table("lines", new PrintArea(10, 40, 190, 200), 9d, 100d, ("Line.Description", "D", 100d)));

        var withoutReserve = PrintLayoutResolver.Resolve(Draft(plain), Data(60));
        var withReserve = PrintLayoutResolver.Resolve(Draft(reserved), Data(60));

        Assert.Equal(2, withoutReserve.Pages.Count);
        Assert.Equal(3, withReserve.Pages.Count);
    }

    [Fact]
    public void TheColumnCaptions_AreResolvedAgainstTheData()
    {
        var layout = Layout(Table("lines", new PrintArea(10, 40, 190, 100), 9d, 0d, ("Line.Description", "{{Caption.Description}}", 80d), ("Line.TaxRate", "{{Caption.VatRate}}", 20d), ("Line.Total", string.Empty, 30d)));

        var page = Assert.Single(PrintLayoutResolver.Resolve(Draft(layout), Data(1)).Pages);

        var headers = page.Where(primitive => primitive.Bold).Select(primitive => primitive.Text).ToList();
        Assert.Equal(["Descrizione", "IVA %", string.Empty], headers);
    }

    [Fact]
    public void ANumericColumn_IsRightAlignedWithAGapToTheNextColumn()
    {
        var layout = Layout(Table("lines", new PrintArea(10, 40, 190, 100), 9d, 0d, ("Line.Description", "D", 80d), ("Line.TaxRate", "R", 20d), ("Line.Total", "T", 30d)));

        var page = Assert.Single(PrintLayoutResolver.Resolve(Draft(layout), Data(1)).Pages);

        var description = page.First(primitive => string.Equals(primitive.Text, "Sample line", StringComparison.Ordinal));
        var rate = page.First(primitive => string.Equals(primitive.Text, "8.1", StringComparison.Ordinal));
        var header = page.First(primitive => string.Equals(primitive.Text, "R", StringComparison.Ordinal));
        Assert.Equal(("left", 80d), (description.Align, description.Width));
        Assert.Equal(("right", 18d), (rate.Align, rate.Width));
        Assert.Equal(("right", 18d), (header.Align, header.Width));
    }

    [Fact]
    public void AnImageBoundToTheLetterhead_IsDrawnWhenThePictureExists()
    {
        var layout = Layout(Image("logo", new PrintArea(15, 10, 50, 20), "Brand.Logo"), Image("second", new PrintArea(100, 10, 50, 20), "Brand.SecondaryLogo"), Image("frame", new PrintArea(10, 50, 20, 20), "Brand.Logo"));
        var data = Data(0) with { Images = new Dictionary<string, PrintImage>(StringComparer.Ordinal) { ["Brand.Logo"] = new("logo.png", new byte[] { 1 }) } };

        var model = PrintLayoutResolver.Resolve(Draft(layout), data);

        var page = Assert.Single(model.Pages);
        var pictures = page.Where(primitive => primitive.Kind == PrintPrimitiveKind.Image).ToList();
        Assert.Equal(2, pictures.Count);
        Assert.All(pictures, picture => Assert.Equal("Brand.Logo", picture.Text));
        Assert.Equal((15d, 10d, 50d, 20d), (pictures[0].X, pictures[0].Y, pictures[0].Width, pictures[0].Height));
        Assert.DoesNotContain(page, primitive => primitive.Kind == PrintPrimitiveKind.Box);
        Assert.Same(data.Images, model.Images);
    }

    [Fact]
    public void AnImageWithoutBinding_IsAFrame()
    {
        const string layout = /*lang=json,strict*/ "{\"elements\":[{\"id\":\"frame\",\"type\":\"image\",\"x\":10,\"y\":10,\"width\":30,\"height\":30}]}";

        var page = Assert.Single(PrintLayoutResolver.Resolve(Draft(layout), Data(0)).Pages);

        var frame = Assert.Single(page);
        Assert.Equal(PrintPrimitiveKind.Box, frame.Kind);
    }

    [Fact]
    public void ThePaymentPart_IsDrawnWhenTheDocumentHasABill_AndAFrameOtherwise()
    {
        var layout = Layout(SwissQrBill("bill", 192d));
        var zones = new[] { new PrintZoneSpec(PrintZoneTypes.SwissQrBill) };
        var withBill = Data(1) with { QrBill = PrintSampleData.For("invoice", "it").QrBill };

        var drawn = Assert.Single(PrintLayoutResolver.Resolve(Draft(layout, zones), withBill).Pages);
        var frame = Assert.Single(PrintLayoutResolver.Resolve(Draft(layout, zones), Data(1)).Pages);

        Assert.Contains(drawn, primitive => primitive.Kind == PrintPrimitiveKind.Barcode && string.Equals(primitive.Symbology, "qr", StringComparison.Ordinal));
        Assert.DoesNotContain(drawn, primitive => primitive.Kind == PrintPrimitiveKind.Box && Math.Abs(primitive.Width - 210d) < 0.01d);
        var box = Assert.Single(frame);
        Assert.Equal((PrintPrimitiveKind.Box, 192d, 210d, 105d), (box.Kind, box.Y, box.Width, box.Height));
    }

    [Fact]
    public void ThePaymentPart_IsOnTheLastPageOfALongInvoice()
    {
        var layout = Layout(
            Table("lines", new PrintArea(10, 40, 190, 120), 9d, 20d, ("Line.Description", "D", 100d)),
            SwissQrBill("bill", 192d));
        var zones = new[] { new PrintZoneSpec(PrintZoneTypes.SwissQrBill) };
        var data = Data(40) with { QrBill = PrintSampleData.For("invoice", "it").QrBill };

        var model = PrintLayoutResolver.Resolve(Draft(layout, zones), data);

        Assert.True(model.Pages.Count >= 2);
        Assert.DoesNotContain(model.Pages[0], primitive => primitive.Kind == PrintPrimitiveKind.Barcode);
        Assert.Contains(model.Pages[^1], primitive => primitive.Kind == PrintPrimitiveKind.Barcode);
    }

    [Fact]
    public void TheModel_CarriesTheAttachmentsOfTheDocument()
    {
        var attachment = new PrintAttachment("a.xml", "application/xml", "</>"u8.ToArray());
        var data = Data(0) with { Attachments = [attachment] };

        var model = PrintLayoutResolver.Resolve(Draft(/*lang=json,strict*/ "{\"elements\":[]}"), data);

        Assert.Same(attachment, Assert.Single(model.Attachments));
    }

    private static IReadOnlyDictionary<string, string> Line(int index) => new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["Line.Description"] = "Sample line",
        ["Line.TaxRate"] = "8.1",
        ["Line.Total"] = index.ToString(CultureInfo.InvariantCulture),
    };

    private static PrintRenderData Data(int lines) => new(
        Values,
        [.. Enumerable.Range(1, lines).Select(Line)],
        "it");

    private static PrintTemplateDraft Draft(string layout, params PrintZoneSpec[] zones) => new(
        "T",
        null,
        "invoice",
        "a4",
        null,
        null,
        "portrait",
        null,
        JsonElement.Parse(layout),
        null,
        false,
        true,
        null,
        zones);
}
