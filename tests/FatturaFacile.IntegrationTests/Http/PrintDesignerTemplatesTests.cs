// <copyright file="PrintDesignerTemplatesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.PrintDesignerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The print templates of the print designer: CRUD, versions, defaults, validation, lookups and tenant isolation.</summary>
/// <param name="factory">The API host.</param>
public sealed class PrintDesignerTemplatesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Template_IsCreatedShownReplacedAndDeleted_WithVersions()
    {
        var world = await factory.SeedPrintWorldAsync("PrintCrud");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var created = await client.CreateAsync(Root, TemplateBody("Mine"));
        var id = created.Id();
        Assert.Equal("Mine", created.GetProperty("name").GetString());
        Assert.Equal(1, created.GetProperty("version_number").GetInt32());

        using var shown = await client.GetAtAsync($"{Root}/{id}");
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);

        using var replaced = await client.PutAsJsonAsync($"{Root}/{id}", TemplateBody("Mine v2", "invoice", ValidLayout, ("change_summary", "Renamed"), ("description", "Second")));
        var data = (await replaced.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, replaced.StatusCode);
        Assert.Equal(2, data.GetProperty("version_number").GetInt32());
        Assert.Equal("Mine v2", data.GetProperty("name").GetString());

        using var list = await client.GetAtAsync($"{Root}?document_type=invoice&search=Mine&per_page=10");
        Assert.Contains((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray(), row => string.Equals(row.Id(), id, StringComparison.Ordinal));

        using var deleted = await client.DeleteAtAsync($"{Root}/{id}");
        using var gone = await client.GetAtAsync($"{Root}/{id}");
        using var again = await client.DeleteAtAsync($"{Root}/{id}");
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal("print_template_not_found", (await gone.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Template_DefaultMovesToTheLatestTemplateOfTheSameType()
    {
        var world = await factory.SeedPrintWorldAsync("PrintDefault");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var first = await client.CreateAsync(Root, TemplateBody("First", "invoice", ValidLayout, ("is_default_for_tenant", true)));
        var second = await client.CreateAsync(Root, TemplateBody("Second", "invoice", ValidLayout, ("is_default_for_tenant", true)));
        var quote = await client.CreateAsync(Root, TemplateBody("Quote", "quote", ValidLayout, ("is_default_for_tenant", true)));

        using var firstNow = await client.GetAtAsync($"{Root}/{first.Id()}");
        using var secondNow = await client.GetAtAsync($"{Root}/{second.Id()}");
        using var quoteNow = await client.GetAtAsync($"{Root}/{quote.Id()}");
        Assert.False((await firstNow.ReadJsonAsync()).GetProperty("data").GetProperty("is_default_for_tenant").GetBoolean());
        Assert.True((await secondNow.ReadJsonAsync()).GetProperty("data").GetProperty("is_default_for_tenant").GetBoolean());
        Assert.True((await quoteNow.ReadJsonAsync()).GetProperty("data").GetProperty("is_default_for_tenant").GetBoolean());
    }

    [Fact]
    public async Task Template_RefusesInvalidBodies()
    {
        var world = await factory.SeedPrintWorldAsync("PrintInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(Root, new { });
        var emptyBody = await empty.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(emptyBody.HasError("name"));
        Assert.True(emptyBody.HasError("document_type"));
        Assert.True(emptyBody.HasError("page_size"));
        Assert.True(emptyBody.HasError("layout_schema_json"));

        using var bad = await client.PostAsJsonAsync(Root, TemplateBody(new string('n', 161), "memo", /*lang=json,strict*/ "{\"elements\":[]}", ("page_size", "huge"), ("orientation", "diagonal"), ("protected_zones", new object[] { new { zone_type = "nope" } })));
        var badBody = await bad.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
        Assert.True(badBody.HasError("name"));
        Assert.True(badBody.HasError("document_type"));
        Assert.True(badBody.HasError("page_size"));
        Assert.True(badBody.HasError("orientation"));
        Assert.True(badBody.HasError("protected_zones.0.zone_type"));

        using var custom = await client.PostAsJsonAsync(Root, TemplateBody("Label", "zpl_label", ValidLayout, ("page_size", "custom_label")));
        var customBody = await custom.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, custom.StatusCode);
        Assert.True(customBody.HasError("custom_width_mm"));
        Assert.True(customBody.HasError("custom_height_mm"));

        using var noElements = await client.PostAsJsonAsync(Root, TemplateBody("No elements", "invoice", "{}"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noElements.StatusCode);
        Assert.True((await noElements.ReadJsonAsync()).HasError("layout_schema_json.elements"));
    }

    [Fact]
    public async Task Template_RefusesNonCompliantQrBillLayouts()
    {
        var world = await factory.SeedPrintWorldAsync("PrintCompliance");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        const string overlap = /*lang=json,strict*/ "{\"elements\":[{\"id\":\"t1\",\"type\":\"text\",\"x\":0,\"y\":200,\"width\":200,\"height\":50,\"content\":\"x\"}]}";
        using var response = await client.PostAsJsonAsync(Root, TemplateBody("Qr", "invoice", overlap, ("protected_zones", new object[] { new { zone_type = "swiss_qr_bill_bottom_105mm" } })));
        var body = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("layout_not_compliant", body.GetProperty("code").GetString());
        Assert.NotEmpty(body.GetProperty("violations").EnumerateArray());
    }

    [Fact]
    public async Task Validate_ReportsViolationsWithoutStoring()
    {
        var world = await factory.SeedPrintWorldAsync("PrintValidate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        const string forbidden = /*lang=json,strict*/ "{\"elements\":[{\"id\":\"t1\",\"type\":\"text\",\"x\":10,\"y\":10,\"width\":100,\"height\":10,\"content\":\"{{Nothing.Known}}\"}]}";
        using var response = await client.PostAsJsonAsync($"{Root}/validate", TemplateBody("Draft", "invoice", forbidden));
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotEmpty(data.GetProperty("violations").EnumerateArray());

        using var invalid = await client.PostAsJsonAsync($"{Root}/validate", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    [Fact]
    public async Task Duplicate_CopiesATemplate_AndSystemTemplatesAreReadOnly()
    {
        var world = await factory.SeedPrintWorldAsync("PrintSystem");
        var system = await factory.SeedSystemTemplateAsync();
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var shown = await client.GetAtAsync($"{Root}/{system}");
        using var put = await client.PutAsJsonAsync($"{Root}/{system}", TemplateBody("Hack"));
        using var delete = await client.DeleteAtAsync($"{Root}/{system}");
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, put.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, delete.StatusCode);
        Assert.Equal("system_template_read_only", (await put.ReadJsonAsync()).GetProperty("code").GetString());

        using var copy = await client.PostAsJsonAsync($"{Root}/{system}/duplicate", new { });
        var copied = (await copy.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, copy.StatusCode);
        Assert.False(copied.GetProperty("is_system").GetBoolean());

        using var missing = await client.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/duplicate", new { });
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Lookups_ListBindingFieldsAndDocuments()
    {
        var world = await factory.SeedPrintWorldAsync("PrintLookup");
        await factory.SeedDocumentsAsync(world.Tenant, "PRT-INV-1", "PRT-DDT-1");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var fields = await client.GetAtAsync($"{Root}/binding-fields?document_type=invoice");
        Assert.Equal(HttpStatusCode.OK, fields.StatusCode);

        using var invoices = await client.GetAtAsync($"{Root}/documents/lookup?document_type=invoice&search=PRT-INV");
        Assert.Contains((await invoices.ReadJsonAsync()).GetProperty("data").EnumerateArray(), row => row.GetProperty("label").GetString()!.Contains("PRT-INV-1", StringComparison.Ordinal));

        using var notes = await client.GetAtAsync($"{Root}/documents/lookup?document_type=delivery_note_ddt&search=PRT-DDT");
        Assert.Contains((await notes.ReadJsonAsync()).GetProperty("data").EnumerateArray(), row => row.GetProperty("label").GetString()!.Contains("PRT-DDT-1", StringComparison.Ordinal));

        using var none = await client.GetAtAsync($"{Root}/documents/lookup");
        using var badType = await client.GetAtAsync($"{Root}/documents/lookup?document_type=memo");
        using var badPage = await client.GetAtAsync($"{Root}?per_page=500");
        Assert.Equal(HttpStatusCode.OK, none.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badType.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badPage.StatusCode);
    }

    [Fact]
    public async Task Access_IsLimitedByModuleAndRole_AndTenants()
    {
        var world = await factory.SeedPrintWorldAsync("PrintAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var other = await factory.SeedPrintWorldAsync("PrintOther");
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var id = (await owner.CreateAsync(Root, TemplateBody("Private"))).Id();

        using var read = await reader.GetAtAsync($"{Root}/{id}");
        using var write = await reader.PostAsJsonAsync(Root, TemplateBody("Nope"));
        using var blocked = await denied.GetAtAsync(Root);
        using var foreign = await stranger.GetAtAsync($"{Root}/{id}");
        using var foreignDelete = await stranger.DeleteAtAsync($"{Root}/{id}");
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, blocked.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
    }
}
