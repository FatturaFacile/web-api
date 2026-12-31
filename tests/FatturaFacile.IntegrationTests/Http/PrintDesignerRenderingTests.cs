// <copyright file="PrintDesignerRenderingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.PrintDesignerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The preview, the default switch and the version history of the print designer.</summary>
/// <param name="factory">The API host.</param>
public sealed class PrintDesignerRenderingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string TableLayout = /*lang=json,strict*/ "{\"elements\":[{\"id\":\"t\",\"type\":\"table\",\"x\":10,\"y\":40,\"width\":190,\"height\":100,\"table\":{\"columns\":[{\"key\":\"Line.Description\",\"label\":\"Item\",\"width\":120},{\"key\":\"Line.Total\",\"label\":\"Total\",\"width\":40}]}},{\"id\":\"n\",\"type\":\"text\",\"x\":10,\"y\":10,\"width\":100,\"height\":10,\"content\":\"{{Caption.Invoice}} {{Document.Number}}\"},{\"id\":\"b\",\"type\":\"barcode\",\"x\":10,\"y\":20,\"width\":40,\"height\":10,\"barcode\":{\"symbology\":\"code128\",\"value\":\"{{Document.Number}}\"}},{\"id\":\"q\",\"type\":\"qr_code\",\"x\":60,\"y\":20,\"width\":20,\"height\":20,\"content\":\"{{Document.Number}}\"}]}";

    [Fact]
    public async Task Preview_RendersThePdfWithTheSampleDocument_AndTheOtherFormats()
    {
        var world = await factory.SeedPrintWorldAsync("PrintPreview");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateAsync(Root, TemplateBody("Preview", "invoice", TableLayout))).Id();

        using var pdf = await client.PostAsJsonAsync($"{Root}/{id}/preview", new { });
        var data = (await pdf.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, pdf.StatusCode);
        Assert.Equal("pdf", data.GetProperty("format").GetString());
        Assert.Equal("application/pdf", data.GetProperty("mime_type").GetString());
        Assert.Equal("base64", data.GetProperty("encoding").GetString());
        Assert.EndsWith(".pdf", data.GetProperty("filename").GetString(), StringComparison.Ordinal);
        Assert.Equal(1, data.GetProperty("page_count").GetInt32());
        Assert.False(data.GetProperty("xml_embedded").GetBoolean());
        Assert.Equal(3, data.GetProperty("formats").GetArrayLength());
        Assert.StartsWith("%PDF-1.4", Encoding.Latin1.GetString(Convert.FromBase64String(data.GetProperty("content").GetString()!)), StringComparison.Ordinal);

        using var empty = await client.PostAsync($"{Root}/{id}/preview", content: null);
        Assert.Equal(HttpStatusCode.OK, empty.StatusCode);

        using var zpl = await client.PostAsJsonAsync($"{Root}/{id}/preview", new { format = "zpl", language = "de" });
        var label = (await zpl.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("text", label.GetProperty("encoding").GetString());
        Assert.Equal("de", label.GetProperty("language").GetString());
        Assert.Contains("^XA", label.GetProperty("content").GetString(), StringComparison.Ordinal);
        Assert.Contains("Rechnung 2026-0001", label.GetProperty("content").GetString(), StringComparison.Ordinal);

        using var receipt = await client.PostAsJsonAsync($"{Root}/{id}/preview", new { format = "escpos", language = "fr" });
        var bytes = (await receipt.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("base64", bytes.GetProperty("encoding").GetString());
        Assert.Contains("Facture 2026-0001", Encoding.Latin1.GetString(Convert.FromBase64String(bytes.GetProperty("content").GetString()!)), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Preview_RendersAStoredDocument_AndASystemTemplate()
    {
        var world = await factory.SeedPrintWorldAsync("PrintPreviewDocs");
        await factory.SeedDocumentsAsync(world.Tenant, "PRV-INV-1", "PRV-DDT-1");
        var system = await factory.SeedSystemTemplateAsync();
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoiceTemplate = (await client.CreateAsync(Root, TemplateBody("Invoice template", "invoice", TableLayout))).Id();
        var noteTemplate = await factory.SeedSystemTemplateAsync("delivery_note_ddt");

        var invoice = await FirstDocumentAsync(client, "invoice", "PRV-INV");
        var note = await FirstDocumentAsync(client, "delivery_note_ddt", "PRV-DDT");

        using var invoiceResponse = await client.PostAsJsonAsync($"{Root}/{invoiceTemplate}/preview", new { document_id = invoice, format = "zpl" });
        using var noteResponse = await client.PostAsJsonAsync($"{Root}/{noteTemplate}/preview", new { document_id = note, format = "zpl" });
        using var systemResponse = await client.PostAsJsonAsync($"{Root}/{system}/preview", new { document_id = invoice, format = "zpl" });
        Assert.Equal(HttpStatusCode.OK, invoiceResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, noteResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, systemResponse.StatusCode);
        Assert.Contains("PRV-INV-1", (await invoiceResponse.ReadJsonAsync()).GetProperty("data").GetProperty("content").GetString(), StringComparison.Ordinal);
        Assert.Contains("PRV-DDT-1", (await noteResponse.ReadJsonAsync()).GetProperty("data").GetProperty("content").GetString(), StringComparison.Ordinal);

        using var missing = await client.PostAsJsonAsync($"{Root}/{invoiceTemplate}/preview", new { document_id = Guid.NewGuid() });
        using var unknown = await client.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/preview", new { });
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal("print_document_not_found", (await missing.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Preview_RendersTheDraftOfTheDesigner_AndRefusesInvalidOnes()
    {
        var world = await factory.SeedPrintWorldAsync("PrintPreviewDraft");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateAsync(Root, TemplateBody("Draft", "invoice", ValidLayout))).Id();
        const string layout = "{\"elements\":[{\"id\":\"t1\",\"type\":\"text\",\"x\":10,\"y\":10,\"width\":100,\"height\":10,\"content\":\"DRAFT {{Document.Number}}\"}]}";

        using var good = await client.PostAsJsonAsync($"{Root}/{id}/preview", new
        {
            format = "zpl",
            draft = new { layout_schema_json = JsonElement.Parse(layout), css_print_styles = "p { color: black; }", page_size = "a5", orientation = "landscape", protected_zones = Array.Empty<object>() },
        });
        Assert.Equal(HttpStatusCode.OK, good.StatusCode);
        Assert.Contains("DRAFT 2026-0001", (await good.ReadJsonAsync()).GetProperty("data").GetProperty("content").GetString(), StringComparison.Ordinal);

        using var custom = await client.PostAsJsonAsync($"{Root}/{id}/preview", new { format = "zpl", draft = new { page_size = "custom_label", custom_width_mm = 200, custom_height_mm = 200 } });
        Assert.Equal(HttpStatusCode.OK, custom.StatusCode);

        using var bad = await client.PostAsJsonAsync($"{Root}/{id}/preview", new
        {
            language = "xx",
            format = "docx",
            draft = new
            {
                css_print_styles = new string('c', 20001),
                page_size = "huge",
                orientation = "diagonal",
                custom_width_mm = 5,
                custom_height_mm = 2000,
                layout_schema_json = new { },
                protected_zones = new object[] { new { zone_type = "nope", enforced_font_family = "Comic" }, new { }, new { zone_type = "swiss_qr_bill_bottom_105mm" } },
            },
        });
        var body = await bad.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
        foreach (var key in new[] { "language", "format", "draft.css_print_styles", "draft.page_size", "draft.orientation", "draft.custom_width_mm", "draft.custom_height_mm", "draft.layout_schema_json.elements", "draft.protected_zones", "draft.protected_zones.0.zone_type", "draft.protected_zones.0.enforced_font_family", "draft.protected_zones.1.zone_type" })
        {
            Assert.True(body.HasError(key), key);
        }

        using var tooMany = await client.PostAsJsonAsync($"{Root}/{id}/preview", new { draft = new { layout_schema_json = new { elements = Enumerable.Range(0, 401).Select(i => new { id = string.Create(CultureInfo.InvariantCulture, $"e{i}"), type = "divider", x = 0, y = 0, width = 1, height = 1 }) } } });
        Assert.True((await tooMany.ReadJsonAsync()).HasError("draft.layout_schema_json.elements"));

        using var wrongType = await client.PostAsJsonAsync($"{Root}/{id}/preview", new { draft = "text", document_id = "not-a-guid", language = 5 });
        var wrong = await wrongType.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.True(wrong.HasError("draft"));
        Assert.True(wrong.HasError("document_id"));

        const string overlap = "{\"elements\":[{\"id\":\"t1\",\"type\":\"text\",\"x\":0,\"y\":200,\"width\":200,\"height\":50,\"content\":\"x\"}]}";
        using var notCompliant = await client.PostAsJsonAsync($"{Root}/{id}/preview", new { draft = new { layout_schema_json = JsonElement.Parse(overlap), protected_zones = new object[] { new { zone_type = "swiss_qr_bill_bottom_105mm" } } } });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notCompliant.StatusCode);
        Assert.Equal("layout_not_compliant", (await notCompliant.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task SetDefault_MovesTheDefaultOfTheDocumentType()
    {
        var world = await factory.SeedPrintWorldAsync("PrintSetDefault");
        var system = await factory.SeedSystemTemplateAsync();
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = (await client.CreateAsync(Root, TemplateBody("First", "invoice", ValidLayout, ("is_default_for_tenant", true)))).Id();
        var second = (await client.CreateAsync(Root, TemplateBody("Second", "invoice"))).Id();
        var quote = (await client.CreateAsync(Root, TemplateBody("Quote", "quote", ValidLayout, ("is_default_for_tenant", true)))).Id();

        using var response = await client.PostAsync($"{Root}/{second}/set-default", content: null);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).GetProperty("data").GetProperty("is_default_for_tenant").GetBoolean());
        Assert.False(await IsDefaultAsync(client, first));
        Assert.True(await IsDefaultAsync(client, second));
        Assert.True(await IsDefaultAsync(client, quote));

        using var again = await client.PostAsync($"{Root}/{first}/set-default", content: null);
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.True(await IsDefaultAsync(client, first));
        Assert.False(await IsDefaultAsync(client, second));

        using var forbidden = await client.PostAsync($"{Root}/{system}/set-default", content: null);
        using var missing = await client.PostAsync($"{Root}/{Guid.NewGuid()}/set-default", content: null);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Versions_AreListedShown_AndRolledBackAsNewVersions()
    {
        var world = await factory.SeedPrintWorldAsync("PrintVersions");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateAsync(Root, TemplateBody("Versioned", "invoice", ValidLayout))).Id();
        const string second = /*lang=json,strict*/ "{\"elements\":[{\"id\":\"t1\",\"type\":\"text\",\"x\":10,\"y\":10,\"width\":100,\"height\":10,\"content\":\"{{Document.Number}}\"},{\"id\":\"t2\",\"type\":\"text\",\"x\":10,\"y\":30,\"width\":100,\"height\":10,\"content\":\"{{Document.Date}}\"}]}";
        using var updated = await client.PutAsJsonAsync($"{Root}/{id}", TemplateBody("Versioned", "invoice", second, ("change_summary", "Added the date"), ("css_print_styles", "p { margin: 0; }")));
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);

        using var list = await client.GetAtAsync($"{Root}/{id}/versions");
        var versions = (await list.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(2, versions.Count);
        Assert.Equal(2, versions[0].GetProperty("version_number").GetInt32());
        Assert.Equal("Added the date", versions[0].GetProperty("change_summary").GetString());
        Assert.Equal(1, versions[0].GetProperty("diff").GetProperty("added").GetInt32());

        using var show = await client.GetAtAsync($"{Root}/{id}/versions/1");
        var first = (await show.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(1, first.GetProperty("version_number").GetInt32());
        Assert.Equal(1, first.GetProperty("layout_schema_json").GetProperty("elements").GetArrayLength());
        Assert.Equal("a4", first.GetProperty("geometry_snapshot_json").GetProperty("page_size").GetString());

        using var rollback = await client.PostAsJsonAsync($"{Root}/{id}/versions/1/rollback", new { change_summary = "Back to the start" });
        var restored = (await rollback.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, rollback.StatusCode);
        Assert.Equal(3, restored.GetProperty("version_number").GetInt32());
        Assert.Equal(1, restored.GetProperty("layout_schema_json").GetProperty("elements").GetArrayLength());
        Assert.Equal(3, restored.GetProperty("versions").GetArrayLength());

        using var bare = await client.PostAsync($"{Root}/{id}/versions/2/rollback", content: null);
        var bareData = (await bare.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, bare.StatusCode);
        Assert.Equal(4, bareData.GetProperty("version_number").GetInt32());
        Assert.Equal(2, bareData.GetProperty("layout_schema_json").GetProperty("elements").GetArrayLength());
        Assert.Contains("2", bareData.GetProperty("versions")[0].GetProperty("change_summary").GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Versions_RestoreTheProtectedZonesAndTheSheet()
    {
        var world = await factory.SeedPrintWorldAsync("PrintVersionZones");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        const string textLayout = /*lang=json,strict*/ "{\"elements\":[{\"id\":\"t1\",\"type\":\"text\",\"x\":10,\"y\":10,\"width\":100,\"height\":10,\"content\":\"{{Document.Number}}\"}]}";

        // A template with the payment part zone has to draw it, 105 mm above the bottom of the sheet
        var zoned = JsonNode.Parse(textLayout)!;
        zoned["elements"]!.AsArray().Add((JsonNode)PrintLayoutBuilder.SwissQrBill("qr_bill", 192d));
        var id = (await client.CreateAsync(Root, TemplateBody("Zoned", "invoice", zoned.ToJsonString(), ("protected_zones", new object[] { new { zone_type = "swiss_qr_bill_bottom_105mm", is_locked = false, perforation_scissors_line_enabled = false } })))).Id();
        using var plain = await client.PutAsJsonAsync($"{Root}/{id}", TemplateBody("Zoned", "invoice", textLayout, ("page_size", "a5"), ("orientation", "landscape")));
        Assert.Equal(HttpStatusCode.OK, plain.StatusCode);

        using var rollback = await client.PostAsJsonAsync($"{Root}/{id}/versions/1/rollback", new { });
        var restored = (await rollback.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, rollback.StatusCode);
        Assert.Equal("a4", restored.GetProperty("page_size").GetString());
        var zone = Assert.Single(restored.GetProperty("protected_zones").EnumerateArray());
        Assert.Equal("swiss_qr_bill_bottom_105mm", zone.GetProperty("zone_type").GetString());
        Assert.False(zone.GetProperty("is_locked").GetBoolean());
    }

    [Fact]
    public async Task Versions_RefuseSystemTemplatesUnknownVersionsAndInvalidSummaries()
    {
        var world = await factory.SeedPrintWorldAsync("PrintVersionErrors");
        var system = await factory.SeedSystemTemplateAsync();
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var other = await factory.SeedPrintWorldAsync("PrintVersionOther");
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var id = (await client.CreateAsync(Root, TemplateBody("Guarded"))).Id();

        using var systemList = await client.GetAtAsync($"{Root}/{system}/versions");
        using var systemRollback = await client.PostAsJsonAsync($"{Root}/{system}/versions/1/rollback", new { });
        using var missingVersion = await client.GetAtAsync($"{Root}/{id}/versions/9");
        using var missingRollback = await client.PostAsJsonAsync($"{Root}/{id}/versions/9/rollback", new { });
        using var unknownTemplate = await client.GetAtAsync($"{Root}/{Guid.NewGuid()}/versions");
        using var longSummary = await client.PostAsJsonAsync($"{Root}/{id}/versions/1/rollback", new { change_summary = new string('s', 256) });
        using var wrongType = await client.PostAsJsonAsync($"{Root}/{id}/versions/1/rollback", new { change_summary = 5 });
        using var readerShow = await reader.GetAtAsync($"{Root}/{id}/versions/1");
        using var readerRollback = await reader.PostAsJsonAsync($"{Root}/{id}/versions/1/rollback", new { });
        using var readerDefault = await reader.PostAsync($"{Root}/{id}/set-default", content: null);
        using var deniedList = await denied.GetAtAsync($"{Root}/{id}/versions");
        using var deniedPreview = await denied.PostAsJsonAsync($"{Root}/{id}/preview", new { });
        using var foreignList = await stranger.GetAtAsync($"{Root}/{id}/versions");
        using var foreignPreview = await stranger.PostAsJsonAsync($"{Root}/{id}/preview", new { });
        Assert.Equal(HttpStatusCode.OK, systemList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, systemRollback.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingVersion.StatusCode);
        Assert.Equal("print_template_version_not_found", (await missingVersion.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missingRollback.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownTemplate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, longSummary.StatusCode);
        Assert.True((await longSummary.ReadJsonAsync()).HasError("change_summary"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerShow.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerRollback.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDefault.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedPreview.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignList.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignPreview.StatusCode);
    }

    private static async Task<Guid> FirstDocumentAsync(HttpClient client, string type, string search)
    {
        using var response = await client.GetAtAsync($"{Root}/documents/lookup?document_type={type}&search={search}");
        var rows = (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        return Guid.Parse(rows[0].Id());
    }

    private static async Task<bool> IsDefaultAsync(HttpClient client, string id)
    {
        using var response = await client.GetAtAsync($"{Root}/{id}");
        return (await response.ReadJsonAsync()).GetProperty("data").GetProperty("is_default_for_tenant").GetBoolean();
    }
}
