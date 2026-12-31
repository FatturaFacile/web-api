// <copyright file="PrintSystemTemplateCatalogTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.UnitTests.PrintDesigner;

/// <summary>The system templates: every layout passes the schema and the regulatory validation of the module, and the builder writes the vocabulary of the schema.</summary>
public sealed class PrintSystemTemplateCatalogTests
{
    private static readonly string[] ExpectedKeys =
    [
        "invoice_swiss_qr", "invoice_it_courtesy", "quote_standard", "delivery_note_it", "dunning_letter", "payslip_standard", "funeral_poster", "zpl_shipping_label_100x150",
    ];

    public static TheoryData<string> Keys
    {
        get
        {
            var data = new TheoryData<string>();
            foreach (var definition in PrintSystemTemplateCatalog.All)
            {
                data.Add(definition.Key);
            }

            return data;
        }
    }

    [Fact]
    public void Catalog_HasTheEightSystemTemplatesWithDistinctKeys()
    {
        var keys = PrintSystemTemplateCatalog.All.Select(definition => definition.Key).ToList();

        Assert.Equal(ExpectedKeys, keys);
        Assert.Equal(8, keys.Distinct(StringComparer.Ordinal).Count());
        Assert.All(PrintSystemTemplateCatalog.All, definition => Assert.Contains(definition.DocumentType, PrintDocumentTypes.All));
        Assert.Equal(PrintDocumentTypes.All.Count, PrintSystemTemplateCatalog.All.Select(definition => definition.DocumentType).Distinct(StringComparer.Ordinal).Count());
    }

    [Theory]
    [MemberData(nameof(Keys))]
    public void Layout_PassesTheSchemaValidation(string key)
    {
        var definition = Find(key);
        var layout = JsonElement.Parse(definition.LayoutSchemaJson);

        var violations = new PrintLayoutSchemaValidator().Validate(layout, definition.Geometry, PrintBindingCatalog.Paths);

        Assert.Empty(violations);
    }

    [Theory]
    [MemberData(nameof(Keys))]
    public void Layout_PassesTheSwissAndItalianComplianceChecks(string key)
    {
        var definition = Find(key);
        var layout = JsonElement.Parse(definition.LayoutSchemaJson);
        var context = new PrintComplianceContext(definition.DocumentType, definition.Geometry, layout, definition.Zones);

        var violations = PrintLayoutComplianceChecker.Standard.Check(context);

        Assert.Empty(violations);
        var badges = PrintLayoutComplianceChecker.Badges(context, violations);
        Assert.Equal(string.Equals(key, PrintSystemTemplateCatalog.InvoiceSwissQr, StringComparison.Ordinal), badges.SixCertified);
        Assert.Equal(string.Equals(key, PrintSystemTemplateCatalog.InvoiceItCourtesy, StringComparison.Ordinal), badges.FatturaPaCompliant);
    }

    [Fact]
    public void Swiss_InvoiceCarriesTheLockedPaymentPartOnTheLastPage()
    {
        var definition = Find(PrintSystemTemplateCatalog.InvoiceSwissQr);
        var layout = JsonElement.Parse(definition.LayoutSchemaJson);

        var bill = Assert.Single(PrintLayoutWalker.OfType(layout, "swiss_qr_bill"));

        Assert.Equal(192d, bill.AbsoluteY);
        Assert.Equal(210d, bill.Width);
        Assert.Equal(105d, bill.Height);
        Assert.Equal("last", PrintLayoutJson.GetText(bill.Raw, "repeat"));
        var zone = Assert.Single(definition.Zones);
        Assert.Equal(PrintZoneTypes.SwissQrBill, zone.Type);
        Assert.True(zone.PerforationScissorsLine);
        Assert.Contains("{{Brand.IbanEur}}", definition.LayoutSchemaJson, StringComparison.Ordinal);
        Assert.Contains(PrintLayoutWalker.Flatten(layout), element => string.Equals(PrintLayoutJson.GetText(element.Raw, "visible_if"), "Document.Currency == 'EUR'", StringComparison.Ordinal));
    }

    [Fact]
    public void Courtesy_InvoiceKeepsTheLegalDisclaimerInTheFooterOfEveryPage()
    {
        var definition = Find(PrintSystemTemplateCatalog.InvoiceItCourtesy);
        var layout = JsonElement.Parse(definition.LayoutSchemaJson);

        var footer = Assert.Single(PrintLayoutWalker.OfType(layout, "legal_footer"));

        Assert.True(footer.AbsoluteY >= 277d);
        Assert.Equal("footer", PrintLayoutJson.GetText(footer.Raw, "region"));
        Assert.Equal("all", PrintLayoutJson.GetText(footer.Raw, "repeat"));
        Assert.Equal(PrintZoneTypes.ItalianCourtesyFooter, Assert.Single(definition.Zones).Type);
    }

    [Fact]
    public void DeliveryNote_HasTheThreeSignatureBoxes()
    {
        var definition = Find(PrintSystemTemplateCatalog.DeliveryNoteIt);
        var layout = JsonElement.Parse(definition.LayoutSchemaJson);

        var roles = PrintLayoutWalker.OfType(layout, "signature_box").Select(box => PrintLayoutJson.GetText(box.Raw, "role")).ToList();

        Assert.Equal(["carrier", "driver", "recipient"], roles);
        Assert.Empty(definition.Zones);
    }

    [Fact]
    public void ShippingLabel_IsACustomLabelWithABarcodeAndATrackingQrCode()
    {
        var definition = Find(PrintSystemTemplateCatalog.ZplShippingLabel);
        var layout = JsonElement.Parse(definition.LayoutSchemaJson);

        Assert.Equal(PrintPageSizes.CustomLabel, definition.PageSize);
        Assert.Equal(100m, definition.CustomWidthMm);
        Assert.Equal(150m, definition.CustomHeightMm);
        Assert.Equal(100d, definition.Geometry.Width);
        Assert.Equal(150d, definition.Geometry.Height);
        Assert.Single(PrintLayoutWalker.OfType(layout, "barcode"));
        Assert.Single(PrintLayoutWalker.OfType(layout, "qr_code"));
    }

    [Fact]
    public void Builder_WritesTheElementsOfTheSchema()
    {
        var area = new PrintArea(1.234d, 2d, 3d, 4d);
        var text = PrintLayoutBuilder.Text("t", area, "Hello", 12d, bold: true, align: "right").VisibleIf("Document.Number").OnLastPage();
        var rich = PrintLayoutBuilder.RichText("r", area, "<p>x</p>", 9d);
        var plain = PrintLayoutBuilder.Text("p", area, "x", 8d);
        var table = PrintLayoutBuilder.Table("tbl", area, 9d, 12d, ("Line.Total", "{{Caption.Total}}", 20d));
        var unreserved = PrintLayoutBuilder.Table("tbl2", area, 9d, 0d, ("Line.Total", "Total", 20d));
        var layout = JsonNode.Parse(PrintLayoutBuilder.Layout(text, rich, plain, table, unreserved))!;

        var elements = layout["elements"]!.AsArray();
        Assert.Equal(5, elements.Count);
        Assert.Equal(1.23d, (double)elements[0]!["x"]!);
        Assert.Equal("bold", (string)elements[0]!["style"]!["font_weight"]!);
        Assert.Equal("right", (string)elements[0]!["style"]!["text_align"]!);
        Assert.Equal("Document.Number", (string)elements[0]!["visible_if"]!);
        Assert.Equal("last", (string)elements[0]!["repeat"]!);
        Assert.Null(elements[2]!["style"]!["font_weight"]);
        Assert.Equal("rich_text", (string)elements[1]!["type"]!);
        Assert.Equal(12d, (double)elements[3]!["table"]!["reserve_bottom_mm"]!);
        Assert.Equal("{{Line.Total}}", (string)elements[3]!["table"]!["columns"]![0]!["key"]!);
        Assert.Null(elements[4]!["table"]!["reserve_bottom_mm"]);
    }

    [Fact]
    public void Builder_WritesTheOtherElementTypes()
    {
        var image = PrintLayoutBuilder.Image("i", new PrintArea(0, 0, 10, 10), "Brand.Logo");
        var divider = PrintLayoutBuilder.Divider("d", 5d, 6d, 100d);
        var barcode = PrintLayoutBuilder.Barcode("b", new PrintArea(0, 0, 40, 10), "code128", "{{Label.Barcode}}");
        var qr = PrintLayoutBuilder.QrCode("q", 1d, 2d, 20d, "{{Label.TrackingCode}}");
        var signature = PrintLayoutBuilder.Signature("s", new PrintArea(0, 0, 50, 20), "driver", "Driver");
        var counter = PrintLayoutBuilder.PageNumber("n", 1d, 2d, 20d);
        var footer = PrintLayoutBuilder.LegalFooter("f", new PrintArea(0, 280, 180, 10), "{{Legal.CourtesyDisclaimer}}", 7d);
        var bill = PrintLayoutBuilder.SwissQrBill("bill", 192d);
        var unstyled = new JsonObject();

        Assert.Equal("{{Brand.Logo}}", (string)image["binding"]!);
        Assert.Equal(0d, (double)divider["height"]!);
        Assert.Equal("code128", (string)barcode["barcode"]!["symbology"]!);
        Assert.Equal(20d, (double)qr["height"]!);
        Assert.Equal("driver", (string)signature["role"]!);
        Assert.Equal("{{Page.Number}} / {{Page.Total}}", (string)counter["content"]!);
        Assert.Equal("footer", (string)footer["region"]!);
        Assert.Equal("all", (string)footer["repeat"]!);
        Assert.Equal("last", (string)bill["repeat"]!);
        Assert.Equal(46, (int)bill["qr_bill"]!["qr"]!["size"]!);
        Assert.Same(unstyled, unstyled.Bold());
        _ = Assert.Throws<ArgumentNullException>(() => PrintLayoutBuilder.Layout(null!));
        _ = Assert.Throws<ArgumentNullException>(() => PrintLayoutBuilder.Table("t", default, 9d, 0d, null!));
        _ = Assert.Throws<ArgumentNullException>(() => PrintLayoutBuilder.VisibleIf(null!, "x"));
        _ = Assert.Throws<ArgumentNullException>(() => PrintLayoutBuilder.OnLastPage(null!));
        _ = Assert.Throws<ArgumentNullException>(() => PrintLayoutBuilder.Bold(null!));
    }

    [Fact]
    public void Builder_BoldChangesTheStyleOfATextElement()
    {
        var text = PrintLayoutBuilder.Text("t", new PrintArea(0, 0, 10, 10), "x", 10d).Bold();

        Assert.Equal("bold", (string)text["style"]!["font_weight"]!);
    }

    [Fact]
    public void Definition_ReadsTheSheetOfTheTemplate()
    {
        var label = Find(PrintSystemTemplateCatalog.ZplShippingLabel);
        var invoice = Find(PrintSystemTemplateCatalog.QuoteStandard);

        Assert.Equal(PrintPageGeometry.Of("custom_label", "portrait", 100d, 150d), label.Geometry);
        Assert.True(invoice.Geometry.IsPortraitA4);
    }

    private static PrintSystemTemplateDefinition Find(string key) => PrintSystemTemplateCatalog.All.Single(definition => string.Equals(definition.Key, key, StringComparison.Ordinal));
}
