// <copyright file="CustomPrintTemplateRenderingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.CustomFields.Printing;
using FatturaFacile.Application.Inventory.Barcodes;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Domain.CustomFields;
using IQrCodeEncoder = FatturaFacile.Application.Common.Interfaces.IQrCodeEncoder;
using PrintTemplateInput = FatturaFacile.Application.CustomFields.Printing.PrintTemplateInput;

namespace FatturaFacile.UnitTests.CustomFields;

/// <summary>The template language, the sanitizer, the rules, the resolver and both writers of the print templates.</summary>
public sealed class CustomPrintTemplateRenderingTests
{
    private const string AllBlocks =
        "[" +
        """{"id":"header","type":"company_header","style":{"padding":2,"align":"center","background":"#ffffff","border_width":1,"font_weight":"bold","color":"red"}},""" +
        """{"id":"rule","type":"divider","props":{"thickness":2}},""" +
        """{"id":"customer","type":"customer_details","props":{"title_key":"ship_to","custom_fields":["tier","vip","missing"]}},""" +
        """{"id":"meta","type":"document_meta","props":{"fields":["number","date","due_date","reference"]}},""" +
        """{"id":"space","type":"spacer","props":{"height":4}},""" +
        """{"id":"lines","type":"line_items"},""" +
        """{"id":"totals","type":"totals"},""" +
        """{"id":"vat","type":"vat_summary"},""" +
        """{"id":"pension","type":"pension_withholding"},""" +
        """{"id":"bank","type":"bank_details"},""" +
        """{"id":"text","type":"rich_text","props":{"html":"<p onclick=\"x()\">Hello {{ customer.name }}</p><script>alert(1)</script>"}},""" +
        """{"id":"hidden","type":"rich_text","props":{"html":"never shown"},"visibility":{"conditions":[{"field":"document.currency","operator":"eq","value":"EUR"}]}},""" +
        """{"id":"footer","type":"footer","props":{"text_key":"footer_thanks","html":"<em>bye</em>"}},""" +
        /*lang=json,strict*/ """{"id":"qr","type":"swiss_qr_bill"}""" +
        "]";

    /// <summary>Variables are escaped, filtered, looped and capped; nothing is executed.</summary>
    [Fact]
    public void Engine_RendersSafely()
    {
        var data = Data("de");
        var rows = new List<object?>(Enumerable.Repeat<object?>(1L, 2500));
        var variables = new Dictionary<string, object?>(data.Variables, StringComparer.Ordinal) { ["many"] = rows };

        Assert.Equal("Rossi &amp; &lt;b&gt;", PrintTemplateEngine.Render("{{ customer.name }}", data.Variables));
        Assert.Equal("1.200,00 CHF|10|2,50|15.03.2027", PrintTemplateEngine.Render("{{ totals.net | money }}|{{ a | number }}|{{ b | number }}|{{ document.date | date }}", new Dictionary<string, object?>(data.Variables, StringComparer.Ordinal) { ["a"] = 10m, ["b"] = 2.5m }));
        Assert.Equal("yes-no", PrintTemplateEngine.Render("{{#if document.number}}yes{{else}}no{{/if}}-{{#unless document.number}}x{{else}}{{/unless}}{{#if nothing.here}}y{{else}}no{{/if}}", data.Variables));
        Assert.Equal("1:Consulting;2:Transport;", PrintTemplateEngine.Render("{{#each lines as line}}{{ index }}:{{ line.description }};{{/each}}", data.Variables));
        Assert.Equal(2000, PrintTemplateEngine.Render("{{#each many}}x{{/each}}", variables).Length);
        Assert.Equal(string.Empty, PrintTemplateEngine.Render("{{ unknown.path }}{{ customer }}{{ system.exit() }}", data.Variables));
        Assert.True(PrintTemplateEngine.Render("{{#each many}}{{#each many}}0123456789012345678901234567890123456789{{/each}}{{/each}}", variables).Length < 600_000);
    }

    /// <summary>Scripts, handlers, remote and local resources are removed from HTML and CSS.</summary>
    [Fact]
    public void Sanitizer_RemovesActiveAndExternalContent()
    {
        var html = PrintHtmlSanitizer.Html(
        """<p onclick="a()" style="color:red;position:fixed;background-color:url(http://x)">ok <b>bold</p>""" +
        """<script>alert(1)</script><iframe src="http://x"></iframe><img src="http://x/a.png"><img src="file:///etc/passwd">""" +
        """<img src="../../secret.png"><img src="data:image/png;base64,iVBORw0KGgo="><a href="javascript:alert(1)">a</a>""" +
        """<a href="java&#10;script:alert(1)">b</a><a href="https://example.com">c</a><object data="x">o</object><link href="x"><!-- c --> 1 < 2""");
        var css = PrintHtmlSanitizer.Css("@import url(http://x.css); a{background:url('http://x')} b{width:expression(alert(1))} c{x:javascript:1} </style><script> d{b:url(data:image/png;base64,AAAA)} e{\\75rl(x)} @font-face{src:url(y)}");

        foreach (var banned in new[] { "script", "onclick", "iframe", "http://x", "file:", "secret", "javascript", "<object", "<link", "position" })
        {
            Assert.DoesNotContain(banned, html, StringComparison.OrdinalIgnoreCase);
        }

        Assert.Contains("data:image/png;base64,iVBORw0KGgo=", html, StringComparison.Ordinal);
        Assert.Contains("href=\"https://example.com\"", html, StringComparison.Ordinal);
        Assert.Contains("<p style=\"color:red\">ok <b>bold</b></p>", html, StringComparison.Ordinal);
        Assert.Contains("1 &lt; 2", html, StringComparison.Ordinal);
        foreach (var banned in new[] { "@import", "http://", "expression(", "javascript:", "</style", "<script", "\\", "@font-face" })
        {
            Assert.DoesNotContain(banned, css, StringComparison.OrdinalIgnoreCase);
        }

        Assert.Contains("url(data:image/png;base64,AAAA)", css, StringComparison.Ordinal);
    }

    /// <summary>The page holds every block, encoded, with a policy against remote content.</summary>
    [Fact]
    public void Html_WritesBlocks()
    {
        var layout = Layout(AllBlocks, /*lang=json,strict*/ """{"primary":"#123456","accent":"nope"}""", "body{color:red}</style><script>x</script>");

        var html = CustomPrintRenderer.Html(layout, Data("en"));

        Assert.Contains("Content-Security-Policy", html, StringComparison.Ordinal);
        Assert.Contains("--primary:#123456", html, StringComparison.Ordinal);
        Assert.Contains("Rossi &amp; &lt;b&gt;", html, StringComparison.Ordinal);
        Assert.Contains("data-block=\"lines\"", html, StringComparison.Ordinal);
        Assert.Contains("Pension fund", html, StringComparison.Ordinal);
        Assert.DoesNotContain("<script", html, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("never shown", html, StringComparison.Ordinal);
        Assert.DoesNotContain("onclick", html, StringComparison.Ordinal);
    }

    /// <summary>The PDF is written on every sheet and long tables flow over pages.</summary>
    /// <param name="format">The sheet.</param>
    /// <param name="orientation">The orientation.</param>
    [Theory]
    [InlineData("A4", "portrait")]
    [InlineData("A5", "landscape")]
    [InlineData("Letter", "portrait")]
    [InlineData("Legal", "landscape")]
    public void Pdf_WritesEverySheet(string format, string orientation)
    {
        var data = Data("fr");
        var lines = Enumerable.Range(1, 120).Select(i => (object?)Line(string.Create(CultureInfo.InvariantCulture, $"A very long description of the position number {i} that wraps over lines"), 1m, 5m)).ToList();
        var variables = new Dictionary<string, object?>(data.Variables, StringComparer.Ordinal) { ["lines"] = lines };
        var renderer = new CustomPrintRenderer(new PrintRenderEngine([new PrintPdfRenderer(new BarcodeService(Mock.Of<IQrCodeEncoder>()))]));
        var layout = Layout(AllBlocks) with { PageFormat = format, Orientation = orientation };

        var pdf = renderer.Pdf(layout, data with { Variables = variables });

        Assert.StartsWith("%PDF-", Encoding.Latin1.GetString(pdf.Span[..8]), StringComparison.Ordinal);
        var writer = new PrintPdfWriter(layout);
        PrintBlockRenderer.Render(layout, data with { Variables = variables }, writer);
        Assert.True(writer.Build("fr").Pages.Count > 1);
    }

    /// <summary>Every broken field is reported under its path.</summary>
    [Fact]
    public void Rules_ReportPaths()
    {
        var input = new PrintTemplateInput
        {
            Name = new(new string('n', 161)),
            Code = new("Bad Code"),
            DocumentType = new("offer"),
            Language = new("es"),
            PageFormat = new("A3"),
            Orientation = new("diagonal"),
            Margins = new(Parse(/*lang=json,strict*/ """{"top":99,"left":"x"}""")),
            Fonts = new(Parse(/*lang=json,strict*/ """{"body":"a;b","source":"remote","size":2}""")),
            Palette = new(Parse(/*lang=json,strict*/ """{"primary":"blue"}""")),
            Blocks = new(Parse(/*lang=json,strict*/ """[{"type":"nope","props":"x"},{"id":"a"}]""")),
            CustomCss = new(new string('a', 20_001)),
        };

        var paths = PrintTemplateRules.Check(input, string.Empty, requireName: true).Select(f => f.Path).ToList();

        Assert.All(
            new[] { "name", "code", "document_type", "language", "page_format", "orientation", "margins.top", "margins.left", "fonts.body", "fonts.source", "fonts.size", "palette.primary", "blocks.0.id", "blocks.0.type", "blocks.0.props", "blocks.1.type", "custom_css" },
            path => Assert.Contains(path, paths));
        Assert.Contains("blocks", PrintTemplateRules.Check(new PrintTemplateInput { Name = new("x"), Blocks = new(Parse("[]")) }, string.Empty, requireName: true).Select(f => f.Path));
        Assert.Empty(PrintTemplateRules.Check(new PrintTemplateInput(), string.Empty, requireName: false));
        Assert.Equal([(0, "swiss_qr_bill")], CustomPrintTemplates.DisallowedBlocks(Parse(/*lang=json,strict*/ """[{"type":"swiss_qr_bill"}]"""), "quote"));
    }

    /// <summary>The best match wins; a template restricted to something else is not eligible.</summary>
    [Fact]
    public void Resolver_ScoresTraits()
    {
        var fallback = Template("system", isDefault: true, isSystem: true);
        var own = Template("own", isDefault: true);
        var german = Template("german", language: "de");
        var branded = Template("brand", brand: "Acme");
        var line = Template("line", productLine: "Tools");
        CustomPrintTemplate[] all = [fallback, own, german, branded, line, Template("plain")];

        Assert.Same(own, PrintTemplateResolver.Resolve(all, "it", brand: null, productLine: null));
        Assert.Same(german, PrintTemplateResolver.Resolve(all, "de", brand: null, productLine: null));
        Assert.Same(branded, PrintTemplateResolver.Resolve(all, "de", "Acme", "Tools"));
        Assert.Same(line, PrintTemplateResolver.Resolve(all, "de", "Other", "Tools"));
        Assert.Same(fallback, PrintTemplateResolver.Resolve([fallback], "it", brand: null, productLine: null));
        Assert.Null(PrintTemplateResolver.Resolve([german], "it", brand: null, productLine: null));
    }

    /// <summary>Codes are ASCII slugs made unique; the bindings list the custom fields once.</summary>
    [Fact]
    public void Slugs_And_Bindings()
    {
        var blocks = Parse(/*lang=json,strict*/ """[{"props":{"custom_fields":["tier"],"html":"{{ custom.po }} {{ customer.custom_fields.tier | upper }}"}},{"type":"divider"}]""");

        Assert.Equal("fattura-pro-forma-strasse", PrintTemplateSlug.Of("Fàttura  pro-forma (Straße)!"));
        Assert.Equal("template", PrintTemplateSlug.Of("***"));
        Assert.Equal("a-3", PrintTemplateSlug.Unique("a", ["a", "a-2"]));
        Assert.Equal([("customer", "tier"), ("invoice", "po")], PrintTemplatePortability.Fields(blocks, "invoice"));
    }

    private static JsonElement Parse(string text) => JsonSerializer.Deserialize<JsonElement>(text);

    private static PrintTemplateLayout Layout(string blocks, string palette = "{}", string? css = null) =>
        new("A4", "portrait", Parse("{}"), Parse(/*lang=json,strict*/ """{"size":10}"""), Parse(palette), Parse(blocks), css);

    private static IReadOnlyDictionary<string, object?> Line(string description, decimal quantity, decimal total) =>
        PrintMaps.Of(("description", description), ("quantity", quantity), ("unit_price", total), ("tax_rate", 8.1m), ("discount_percentage", 0m), ("line_total", total));

    private static PrintDocumentData Data(string language) => new(
        new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["_language"] = language,
            ["t"] = PrintMaps.Of(("fund", "Pension fund"), ("ship_to", "Ship to"), ("footer_thanks", "Thanks")),
            ["document"] = PrintMaps.Of(("number", "INV-1"), ("currency", "CHF"), ("date", "2027-03-15")),
            ["tenant"] = PrintMaps.Of(("name", "Acme SA"), ("address_lines", PrintMaps.Address("Via", "1", "6900", "Lugano", "CH")), ("vat_number", "CHE-1"), ("email", "a@b.test")),
            ["customer"] = PrintMaps.Of(("name", "Rossi & <b>"), ("vat_number", "CHE-2"), ("custom_fields", PrintMaps.Of(("tier", "gold"), ("vip", true)))),
            ["lines"] = new List<object?> { Line("Consulting", 10m, 1200m), Line("Transport", 1m, 35m) },
            ["totals"] = PrintMaps.Of(("net", 1200m), ("fund", 4m), ("tax", 100m), ("gross", 1300m), ("due", 1300m)),
            ["payment"] = PrintMaps.Of(("iban", "CH9300762011623852957"), ("method", "Bank")),
        },
        language);

    private static CustomPrintTemplate Template(string code, bool isDefault = false, bool isSystem = false, string? language = null, string? brand = null, string? productLine = null) =>
        new() { Code = code, IsDefault = isDefault, IsSystem = isSystem, Language = language, Brand = brand, ProductLine = productLine };
}
