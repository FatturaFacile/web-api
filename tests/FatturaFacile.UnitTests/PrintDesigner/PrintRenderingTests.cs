// <copyright file="PrintRenderingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Common.Models;
using FatturaFacile.Application.Inventory.Barcodes;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.UnitTests.PrintDesigner;

/// <summary>The print render engine: visibility, layout resolution with pagination, the three output formats and the data sources.</summary>
public sealed class PrintRenderingTests
{
    private static readonly Dictionary<string, string> Values = new(StringComparer.Ordinal)
    {
        ["Document.Number"] = "INV-1",
        ["Document.Type"] = "invoice",
        ["Document.Totals.Tax"] = "0",
        ["Document.Customer.Name"] = "Acme",
        ["Page.Number"] = "1",
    };

    [Theory]
    [InlineData(null, true)]
    [InlineData("", true)]
    [InlineData("Document.Number == 'INV-1'", true)]
    [InlineData("Document.Number != 'INV-1'", false)]
    [InlineData("Document.Number === 'INV-1' and Document.Type == 'invoice'", true)]
    [InlineData("Document.Number == 'X' or Document.Type == 'invoice'", true)]
    [InlineData("Document.Number == 'X' && Document.Type == 'invoice'", false)]
    [InlineData("not Document.Customer.Name", false)]
    [InlineData("!Document.Missing", true)]
    [InlineData("Document.Totals.Tax", false)]
    [InlineData("Document.Customer.Name", true)]
    [InlineData("Document.Totals.Tax == 0", true)]
    [InlineData("Page.Number < 2", true)]
    [InlineData("Page.Number <= 0", false)]
    [InlineData("Page.Number > 0", true)]
    [InlineData("Page.Number >= 2", false)]
    [InlineData("Document.Number <> 'A'", true)]
    [InlineData("Document.Missing == null", true)]
    [InlineData("true", true)]
    [InlineData("false", false)]
    [InlineData("Document.Missing !== 'a'", true)]
    [InlineData("round(Document.Totals.Tax) == 1", true)]
    [InlineData("Document.Type in ['quote']", true)]
    public void Visibility_EvaluatesTheCommonExpressions(string? expression, bool expected) =>
        Assert.Equal(expected, PrintVisibility.IsVisible(expression, Values));

    [Fact]
    public void Visibility_RefusesANullData() => Assert.Throws<ArgumentNullException>(() => PrintVisibility.IsVisible("a", null!));

    [Fact]
    public void Formats_ListTheirMediaTypesAndExtensions()
    {
        Assert.Equal(new[] { "pdf", "zpl", "escpos" }, PrintOutputFormats.All);
        Assert.Equal("application/pdf", PrintOutputFormats.MimeType("pdf"));
        Assert.Equal("application/x-zpl", PrintOutputFormats.MimeType("zpl"));
        Assert.Equal("application/octet-stream", PrintOutputFormats.MimeType("escpos"));
        Assert.Equal("pdf", PrintOutputFormats.Extension("pdf"));
        Assert.Equal("zpl", PrintOutputFormats.Extension("zpl"));
        Assert.Equal("bin", PrintOutputFormats.Extension("escpos"));
        Assert.True(PrintOutputFormats.IsBinary("pdf"));
        Assert.True(PrintOutputFormats.IsBinary("escpos"));
        Assert.False(PrintOutputFormats.IsBinary("zpl"));
    }

    [Fact]
    public void Values_AreFormattedTheSwissWay()
    {
        Assert.Equal("1'234.50", PrintValueFormat.Money(1234.5m));
        Assert.Equal("2.5", PrintValueFormat.Quantity(2.5000m));
        Assert.Equal("05.03.2026", PrintValueFormat.Date(new DateOnly(2026, 3, 5)));
        Assert.Equal(string.Empty, PrintValueFormat.Date(null));
        Assert.Equal("05.03.2026 14:30", PrintValueFormat.Moment(new DateTime(2026, 3, 5, 14, 30, 0, DateTimeKind.Utc)));
        Assert.Equal(string.Empty, PrintValueFormat.Moment(null));
    }

    [Fact]
    public void SampleData_HasTheHeaderAndTwoLines()
    {
        var data = PrintSampleData.For("invoice", "de");

        Assert.Equal("de", data.Language);
        Assert.Equal("2026-0001", data.Values["Document.Number"]);
        Assert.Equal(2, data.Lines.Count);
        Assert.Equal("200.00", data.Lines[0]["Line.Total"]);
        _ = Assert.Throws<ArgumentNullException>(() => PrintSampleData.For(null!, "it"));
        _ = Assert.Throws<ArgumentNullException>(() => PrintSampleData.For("invoice", null!));
    }

    [Fact]
    public void Resolver_ReplacesPlaceholdersAndDropsHiddenElementsWithTheirChildren()
    {
        var layout = Json(/*lang=json*/ "{'elements':[{'id':'a','type':'text','x':10,'y':10,'width':100,'height':10,'content':'No. {{Document.Number}} for {{Document.Customer.Name}} {{Nothing}}','style':{'font_size_pt':12,'font_weight':'bold','text_align':'right'}},{'id':'f','type':'field','x':10,'y':20,'width':100,'height':10,'binding':'{{Document.Number}}'},{'id':'h','type':'container','x':0,'y':0,'width':50,'height':50,'visible_if':'Document.Type == ~quote~','children':[{'id':'hc','type':'text','x':1,'y':1,'width':10,'height':5,'content':'hidden'}]},{'id':'r','type':'rich_text','x':10,'y':40,'width':100,'height':30,'content':'<p>One &amp; two</p><p>Three</p>'},{'id':'d','type':'divider','x':10,'y':80,'width':100,'height':1},{'id':'i','type':'image','x':10,'y':90,'width':20,'height':20},{'id':'q','type':'swiss_qr_bill','x':0,'y':192,'width':210,'height':105},{'id':'s','type':'signature_box','x':10,'y':120,'width':50,'height':20,'content':'Signature','role':'driver'},{'id':'b','type':'barcode','x':10,'y':150,'width':40,'height':10,'barcode':{'symbology':'code128','value':'{{Document.Number}}'}},{'id':'c','type':'qr_code','x':60,'y':150,'width':20,'height':20,'content':'{{Document.Number}}'},{'id':'e','type':'qr_code','x':60,'y':180,'width':20,'height':20,'content':''}]}");

        var model = PrintLayoutResolver.Resolve(Draft(layout), Data());

        var page = Assert.Single(model.Pages);
        Assert.DoesNotContain(page, primitive => Says(primitive, "hidden"));
        var first = Assert.Single(page, primitive => primitive.Text.StartsWith("No. INV-1 for Acme", StringComparison.Ordinal));
        Assert.True(first.Bold);
        Assert.Equal("right", first.Align);
        Assert.Equal(12d, first.FontSizePt);
        Assert.Contains(page, primitive => Says(primitive, "INV-1") && primitive.Kind == PrintPrimitiveKind.Text);
        Assert.Contains(page, primitive => Says(primitive, "One & two"));
        Assert.Contains(page, primitive => Says(primitive, "Three"));
        Assert.Contains(page, primitive => primitive.Kind == PrintPrimitiveKind.Line);
        Assert.Equal(3, page.Count(primitive => primitive.Kind == PrintPrimitiveKind.Box));
        Assert.Equal(2, page.Count(primitive => primitive.Kind == PrintPrimitiveKind.Barcode));
        Assert.Contains(page, primitive => primitive.Kind == PrintPrimitiveKind.Barcode && string.Equals(primitive.Symbology, "qr", StringComparison.Ordinal));
        Assert.Equal("it", model.Language);
    }

    [Fact]
    public void Resolver_FlowsTheTableOverPages_AndRepeatsTheFooter()
    {
        var layout = Json(/*lang=json*/ "{'elements':[{'id':'t','type':'table','x':10,'y':40,'width':190,'height':200,'table':{'columns':[{'key':'{{Line.Description}}','label':'Item','width':100},{'key':'Line.Quantity'},{'key':'Line.Total','label':'Sum','width':40}]}},{'id':'p','type':'page_number','x':150,'y':285,'width':50,'height':5,'content':'{{Page.Number}} / {{Page.Total}}'},{'id':'l','type':'legal_footer','x':10,'y':270,'width':190,'height':10,'region':'footer','content':'Courtesy copy'},{'id':'n','type':'table','x':10,'y':20,'width':190,'height':10}]}");
        var lines = Enumerable.Range(1, 120).Select(i => (IReadOnlyDictionary<string, string>)new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Line.Description"] = new string('x', 80) + i.ToString(CultureInfo.InvariantCulture),
            ["Line.Quantity"] = "1",
            ["Line.Total"] = "10.00",
        }).ToList();

        var model = PrintLayoutResolver.Resolve(Draft(layout), new PrintRenderData(Values, lines, "en"));

        Assert.True(model.Pages.Count >= 3);
        Assert.All(model.Pages, page => Assert.Contains(page, primitive => Says(primitive, "Courtesy copy")));
        Assert.Contains(model.Pages[^1], primitive => Says(primitive, string.Create(CultureInfo.InvariantCulture, $"{model.Pages.Count} / {model.Pages.Count}")));
        Assert.Contains(model.Pages[0], primitive => Says(primitive, "Item") && primitive.Bold);
        Assert.Contains(model.Pages[1], primitive => Says(primitive, "Item") && Math.Abs(primitive.Y - 15d) < 0.001d);
        var rows = model.Pages.Sum(page => page.Count(primitive => primitive.Text.StartsWith("xxx", StringComparison.Ordinal)));
        Assert.Equal(120, rows);
    }

    [Fact]
    public void Resolver_ReservesTheProtectedZoneAtTheBottom()
    {
        const string layout = /*lang=json,strict*/ "{\"elements\":[{\"id\":\"t\",\"type\":\"table\",\"x\":10,\"y\":40,\"width\":190,\"height\":10,\"table\":{\"columns\":[{\"key\":\"Line.Description\"}]}}]}";
        var lines = Enumerable.Range(1, 40).Select(i => (IReadOnlyDictionary<string, string>)new Dictionary<string, string>(StringComparer.Ordinal) { ["Line.Description"] = string.Create(CultureInfo.InvariantCulture, $"L{i}") }).ToList();
        var data = new PrintRenderData(Values, lines, "it");

        var plain = PrintLayoutResolver.Resolve(Draft(layout), data);
        var swiss = PrintLayoutResolver.Resolve(Draft(layout, new PrintZoneSpec(PrintZoneTypes.SwissQrBill)), data);
        var courtesy = PrintLayoutResolver.Resolve(Draft(layout, new PrintZoneSpec(PrintZoneTypes.ItalianCourtesyFooter), new PrintZoneSpec("other")), data);

        Assert.Single(plain.Pages);
        Assert.True(swiss.Pages.Count > plain.Pages.Count);
        Assert.True(courtesy.Pages.Count >= plain.Pages.Count);
    }

    [Fact]
    public void Resolver_RefusesNullArguments()
    {
        _ = Assert.Throws<ArgumentNullException>(() => PrintLayoutResolver.Resolve(null!, Data()));
        _ = Assert.Throws<ArgumentNullException>(() => PrintLayoutResolver.Resolve(Draft(/*lang=json,strict*/ "{\"elements\":[]}"), null!));
    }

    [Fact]
    public void Pdf_WritesOnePagePerModelPage_WithTextRulesBoxesAndBarcodes()
    {
        var model = ModelWithEveryPrimitive();

        var output = new PrintPdfRenderer(Barcodes()).Render(model);

        var text = Encoding.Latin1.GetString(output.Content.Span);
        Assert.Equal(2, output.PageCount);
        Assert.StartsWith("%PDF-1.4", text, StringComparison.Ordinal);
        Assert.Contains("/Count 2", text, StringComparison.Ordinal);
        Assert.Contains("(Hello \\(world\\) \\200 \\\\)", text, StringComparison.Ordinal);
        Assert.Contains(" re S", text, StringComparison.Ordinal);
        Assert.Contains(" l S", text, StringComparison.Ordinal);
        Assert.Contains(" re f", text, StringComparison.Ordinal);
        Assert.Contains("/F2", text, StringComparison.Ordinal);
        Assert.EndsWith("%%EOF\n", text, StringComparison.Ordinal);
        Assert.Equal("pdf", new PrintPdfRenderer(Barcodes()).Format);
        _ = Assert.Throws<ArgumentNullException>(() => new PrintPdfRenderer(Barcodes()).Render(null!));
    }

    [Fact]
    public void Pdf_SkipsBarcodesThatCannotBeEncoded()
    {
        PrintPrimitive[] primitives =
        [
            new(PrintPrimitiveKind.Barcode, 10, 10, 40, 10, "not-digits", Symbology: "ean13"),
            new(PrintPrimitiveKind.Barcode, 10, 30, 40, 10, "x", Symbology: "datamatrix"),
            new(PrintPrimitiveKind.Text, 10, 50, 40, 5, string.Empty),
            new(PrintPrimitiveKind.Barcode, 10, 60, 0, 0, "ABC123", Symbology: "code128"),
            new(PrintPrimitiveKind.Barcode, 10, 80, 0, 0, "ABC123", Symbology: "qr"),
        ];
        var model = new PrintRenderModel(PrintPageGeometry.Of("a4", "portrait"), "it", [primitives]);

        var output = new PrintPdfRenderer(Barcodes()).Render(model);

        Assert.Equal(1, output.PageCount);
        Assert.Contains(" re f", Encoding.Latin1.GetString(output.Content.Span), StringComparison.Ordinal);
    }

    [Fact]
    public void Zpl_WritesOneLabelPerPage()
    {
        var output = new PrintZplRenderer(Barcodes()).Render(ModelWithEveryPrimitive());

        var zpl = Encoding.UTF8.GetString(output.Content.Span);
        Assert.Equal(2, output.PageCount);
        Assert.Equal(2, zpl.Split("^XA", StringSplitOptions.None).Length - 1);
        Assert.Contains("^PW", zpl, StringComparison.Ordinal);
        Assert.Contains("^FDHello (world) € \\^FS", zpl, StringComparison.Ordinal);
        Assert.Contains("^FB", zpl, StringComparison.Ordinal);
        Assert.Contains("^GB", zpl, StringComparison.Ordinal);
        Assert.Contains("^GFA,7200,7200,30,", zpl, StringComparison.Ordinal);
        Assert.Contains("^BCN,", zpl, StringComparison.Ordinal);
        Assert.Contains("^BEN,", zpl, StringComparison.Ordinal);
        Assert.DoesNotContain("datamatrix", zpl, StringComparison.Ordinal);
        Assert.Equal("zpl", new PrintZplRenderer(Barcodes()).Format);
        _ = Assert.Throws<ArgumentNullException>(() => new PrintZplRenderer(Barcodes()).Render(null!));
    }

    [Fact]
    public void EscPos_PlacesTextOnRows_AndCutsEveryPage()
    {
        var output = new PrintEscPosRenderer(Barcodes()).Render(ModelWithEveryPrimitive());

        var bytes = output.Content.ToArray();
        var text = Encoding.Latin1.GetString(bytes);
        Assert.Equal(2, output.PageCount);
        Assert.Equal(new byte[] { 0x1B, (byte)'@' }, bytes[..2]);
        Assert.Equal(new byte[] { 0x1D, (byte)'V', 66, 0 }, bytes[^4..]);
        Assert.Contains("Hello (world) ? \\", text, StringComparison.Ordinal);
        Assert.Contains("Right", text, StringComparison.Ordinal);
        Assert.Contains("Mid", text, StringComparison.Ordinal);
        Assert.Contains("------", text, StringComparison.Ordinal);
        Assert.Contains("ABC123", text, StringComparison.Ordinal);
        Assert.Equal("escpos", new PrintEscPosRenderer(Barcodes()).Format);
        _ = Assert.Throws<ArgumentNullException>(() => new PrintEscPosRenderer(Barcodes()).Render(null!));
    }

    [Fact]
    public void Engine_PicksTheRendererOfTheFormat()
    {
        var engine = new PrintRenderEngine([new PrintZplRenderer(Barcodes()), new PrintEscPosRenderer(Barcodes())]);
        var model = ModelWithEveryPrimitive();

        Assert.Equal(2, engine.Render("zpl", model).PageCount);
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => engine.Render("pdf", model));
        _ = Assert.Throws<ArgumentNullException>(() => engine.Render(null!, model));
        _ = Assert.Throws<ArgumentNullException>(() => engine.Render("zpl", null!));
    }

    [Fact]
    public async Task DataResolver_UsesTheSampleWithCaptions_AndTheStoredDocumentWhenPicked()
    {
        var id = Guid.NewGuid();
        var stored = new PrintRenderData(new Dictionary<string, string>(StringComparer.Ordinal) { ["Document.Number"] = "REAL-7" }, [], "fr");
        var source = new Mock<IPrintDocumentData>();
        _ = source.Setup(s => s.Supports("invoice")).Returns(true);
        _ = source.Setup(s => s.LoadAsync(id, It.IsAny<CancellationToken>())).ReturnsAsync(stored);
        _ = source.Setup(s => s.LoadAsync(It.Is<Guid>(g => g != id), It.IsAny<CancellationToken>())).ReturnsAsync((PrintRenderData?)null);
        var translator = new Mock<ITranslator>();
        _ = translator.Setup(t => t.TranslateAsync(It.Is<string>(k => k == "printDesigner.caption.Total"), It.IsAny<LocaleCode?>(), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>())).ReturnsAsync("Totale");
        _ = translator.Setup(t => t.TranslateAsync(It.Is<string>(k => k != "printDesigner.caption.Total"), It.IsAny<LocaleCode?>(), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>())).ReturnsAsync((string?)null);
        var company = new Mock<IPrintCompanyReader>();
        _ = company.Setup(c => c.ReadAsync(It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(new PrintCompanyData(new Dictionary<string, string>(StringComparer.Ordinal), new Dictionary<string, PrintImage>(StringComparer.Ordinal)));
        var resolver = new PrintDataResolver([source.Object], translator.Object, company.Object);

        var sample = await resolver.ResolveAsync("invoice", null, null, CancellationToken.None);
        var real = await resolver.ResolveAsync("invoice", id, null, CancellationToken.None);
        var forced = await resolver.ResolveAsync("invoice", id, "de", CancellationToken.None);
        var unsupported = await resolver.ResolveAsync("quote", id, "en", CancellationToken.None);
        var missing = await Record.ExceptionAsync(async () => _ = await resolver.ResolveAsync("invoice", Guid.NewGuid(), null, CancellationToken.None));

        Assert.Equal("it", sample.Language);
        Assert.Equal("2026-0001", sample.Values["Document.Number"]);
        Assert.Equal("Totale", sample.Values["Caption.Total"]);
        Assert.Equal("Invoice", sample.Values["Caption.Invoice"]);
        Assert.Equal("REAL-7", real.Values["Document.Number"]);
        Assert.Equal("fr", real.Language);
        Assert.Equal("de", forced.Values["Document.Language"]);
        Assert.Equal("2026-0001", unsupported.Values["Document.Number"]);
        Assert.Equal("print_document_not_found", Assert.IsType<FatturaFacile.Domain.Exceptions.EntityNotFoundException>(missing).Code);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(async () => _ = await resolver.ResolveAsync(null!, null, null, CancellationToken.None));
    }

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

    private static bool Says(PrintPrimitive primitive, string text) => string.Equals(primitive.Text, text, StringComparison.Ordinal);

    private static string Json(string text) => text.Replace('\'', '"').Replace('~', '\'');

    private static PrintRenderData Data() => new(Values, [], "it");

    private static BarcodeService Barcodes()
    {
        var encoder = new Mock<IQrCodeEncoder>();
        _ = encoder.Setup(e => e.Encode(It.IsAny<string>())).Returns(() =>
        {
            var matrix = new QrCodeMatrix(21);
            matrix.Set(0, 0, true);
            matrix.Set(1, 1, true);
            return matrix;
        });
        return new BarcodeService(encoder.Object);
    }

    private static PrintRenderModel ModelWithEveryPrimitive()
    {
        PrintPrimitive[] first =
        [
            new(PrintPrimitiveKind.Text, 5, 5, 60, 5, "Hello (world) € \\", 10, Bold: true),
            new(PrintPrimitiveKind.Text, 5, 5.5, 70, 5, "Right", 10, Align: "right"),
            new(PrintPrimitiveKind.Text, 5, 20, 70, 5, "Mid", 10, Align: "center"),
            new(PrintPrimitiveKind.Line, 5, 30, 70, 0),
            new(PrintPrimitiveKind.Box, 5, 35, 70, 20),
            new(PrintPrimitiveKind.Barcode, 5, 60, 40, 10, "ABC123", Symbology: "code128"),
            new(PrintPrimitiveKind.Barcode, 5, 75, 30, 30, "ABC123", Symbology: "qr"),
            new(PrintPrimitiveKind.Barcode, 5, 110, 40, 10, "4006381333931", Symbology: "ean13"),
            new(PrintPrimitiveKind.Barcode, 5, 125, 40, 10, "x", Symbology: "datamatrix"),
            new(PrintPrimitiveKind.Text, 0, 140, 0, 5, "Narrow", 8),
        ];
        PrintPrimitive[] second = [new(PrintPrimitiveKind.Text, 5, 5, 60, 5, "Page two")];
        return new PrintRenderModel(PrintPageGeometry.Of("thermal_80mm", "portrait"), "it", [first, second]);
    }
}
