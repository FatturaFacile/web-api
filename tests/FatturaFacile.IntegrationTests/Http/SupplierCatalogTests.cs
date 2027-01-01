// <copyright file="SupplierCatalogTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ConsignmentStockTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP integration tests of the supplier catalog.</summary>
/// <param name="factory">The API factory.</param>
public sealed class SupplierCatalogTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/supplier-catalog";

    /// <summary>A price list is imported, discounted, searched, promoted and compared into a purchase order.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PriceList_ImportSearchPromoteCompareAndOrder()
    {
        var world = await factory.SeedInvoicingWorldAsync("ScFlow");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SC-1");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var rule = new { supplier_id = supplier, rule_type = "family", code = "CAB", discount_1 = 20m };
        _ = await PostCreatedAsync(client, $"{Root}/discount-matrices", rule);

        var import = await ImportAsync(client, supplier, "sku;description;price;discount_family\nA1;Cable;10;CAB\n");
        Assert.Equal("completed", import.GetProperty("status").GetString());

        var items = await DataAsync(client, $"{Root}/items?q=cable&supplier_id={supplier}");
        var item = items[0];
        Assert.Equal(8m, item.GetProperty("net_price").GetDecimal());
        _ = await DataAsync(client, $"{Root}/items/facets");
        _ = await DataAsync(client, $"{Root}/items/{item.Id()}");
        _ = await DataAsync(client, $"{Root}/catalogs");

        using var promoted = await client.PostJsonAsync($"{Root}/items/{item.Id()}/promote", new { markup_percent = 25m });
        _ = await promoted.ReadJsonExpectingAsync(HttpStatusCode.OK);

        var lines = new { lines = new[] { new { item_id = item.Id(), quantity = 5m } } };
        using var evaluated = await client.PostJsonAsync($"{Root}/price-comparison/evaluate", lines);
        _ = await evaluated.ReadJsonExpectingAsync(HttpStatusCode.OK);

        var orders = await PostCreatedAsync(client, $"{Root}/price-comparison/create-purchase-orders", new { allocations = new[] { new { item_id = item.Id(), quantity = 5m } } });
        Assert.Equal(1, orders.GetProperty("purchase_orders").GetArrayLength());
    }

    /// <summary>A second import reports the price changes and the margins are recalculated.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SecondImport_ReportsTheChangesAndRecalculatesMargins()
    {
        var world = await factory.SeedInvoicingWorldAsync("ScDiff");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SC-2");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await ImportAsync(client, supplier, "sku;description;price\nB1;Lamp;10\n");
        var item = (await DataAsync(client, $"{Root}/items?supplier_id={supplier}"))[0];
        using var promoted = await client.PostJsonAsync($"{Root}/items/{item.Id()}/promote", new { sale_price = 20m });
        _ = await promoted.ReadJsonExpectingAsync(HttpStatusCode.OK);

        var second = await ImportAsync(client, supplier, "sku;description;price\nB1;Lamp;12\n");

        var reports = await DataAsync(client, $"{Root}/price-diffs?supplier_id={supplier}&only_alerts=1");
        var report = reports[0].Id();
        _ = await DataAsync(client, $"{Root}/price-diffs/{report}?only_alerts=1&promoted=true&min_delta=1&search=B1");
        using var recalculated = await client.PostJsonAsync($"{Root}/price-diffs/{report}/recalculate-margins", new { mode = "margin" });
        _ = await recalculated.ReadJsonExpectingAsync(HttpStatusCode.OK);
        using var refused = await client.PostJsonAsync($"{Root}/price-diffs/{report}/recalculate-margins", new { mode = "margin", update_draft_quotes = true });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        _ = await DataAsync(client, $"{Root}/imports/{second.Id()}");
        _ = await DataAsync(client, $"{Root}/imports?supplier_id={supplier}");
        using var deleted = await client.DeleteAsync(new Uri($"{Root}/imports/{second.Id()}", UriKind.Relative));
        _ = await deleted.ReadJsonExpectingAsync(HttpStatusCode.OK);
    }

    /// <summary>ETIM classes, origins and proofs of origin are managed per tenant.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task EtimAndOrigin_AreManagedPerTenant()
    {
        var world = await factory.SeedInvoicingWorldAsync("ScOrigin");
        var other = await factory.SeedInvoicingWorldAsync("ScOriginOther");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SC-3");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);

        var category = await factory.InGlobalScopeAsync(async context =>
        {
            var row = new ProductCategory("Cables");
            row.AssignTenant(world.Tenant);
            _ = context.Add(row);
            _ = await context.SaveChangesAsync();
            return row.Id;
        });
        var mapping = await PostCreatedAsync(client, $"{Root}/etim-mappings", new { etim_class_code = "EC000001", etim_version = "9.0", product_category_id = category });
        using var duplicate = await client.PostJsonAsync($"{Root}/etim-mappings", new { etim_class_code = "EC000001", product_category_id = category });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        using var applied = await client.PostJsonAsync($"{Root}/etim-mappings/apply", new { });
        _ = await applied.ReadJsonExpectingAsync(HttpStatusCode.OK);
        Assert.Equal(1, (await DataAsync(client, $"{Root}/etim-mappings?search=EC0000")).GetArrayLength());

        var status = await PostCreatedAsync(client, $"{Root}/origin-statuses", new { supplier_id = supplier, origin_country = "IT", preferential_status = "certified" });
        _ = await DataAsync(client, $"{Root}/origin-statuses/{status.Id()}");
        Assert.Equal(0, (await DataAsync(stranger, $"{Root}/origin-statuses")).GetArrayLength());
        using var hidden = await stranger.GetAsync(new Uri($"{Root}/origin-statuses/{status.Id()}", UriKind.Relative));
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);

        var expires = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(10).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        using var form = new MultipartFormDataContent();
        Add(form, "supplier_id", supplier.ToString());
        Add(form, "document_type", "eur1");
        Add(form, "number", "EUR1-1");
        Add(form, "issue_date", "2027-01-01");
        Add(form, "valid_until", expires);
        AddFile(form, "file", "proof.pdf", "%PDF-1.4 proof");
        using var stored = await client.PostAsync(new Uri($"{Root}/origin-documents", UriKind.Relative), form);
        var document = (await stored.ReadJsonExpectingAsync(HttpStatusCode.Created)).GetProperty("data").Clone();
        Assert.Equal(1, (await DataAsync(client, $"{Root}/origin-documents/expiring?days=30")).GetArrayLength());
        using var file = await client.GetAsync(new Uri($"{Root}/origin-documents/{document.Id()}/file", UriKind.Relative));
        Assert.Equal(HttpStatusCode.OK, file.StatusCode);

        using var removed = await client.DeleteAsync(new Uri($"{Root}/etim-mappings/{mapping.Id()}", UriKind.Relative));
        _ = await removed.ReadJsonExpectingAsync(HttpStatusCode.OK);
    }

    private static void Add(MultipartFormDataContent form, string name, string value)
    {
        var content = new StringContent(value);
        content.Headers.ContentDisposition = new ContentDispositionHeaderValue("form-data") { Name = name };
        form.Add(content);
    }

    private static void AddFile(MultipartFormDataContent form, string name, string fileName, string content)
    {
        var bytes = new ByteArrayContent(Encoding.UTF8.GetBytes(content));
        form.Add(bytes, name, fileName);
    }

    private static async Task<System.Text.Json.JsonElement> ImportAsync(HttpClient client, Guid supplier, string csv)
    {
        using var form = new MultipartFormDataContent();
        Add(form, "supplier_id", supplier.ToString());
        Add(form, "format", "csv_custom");
        AddFile(form, "file", "list.csv", csv);
        using var response = await client.PostAsync(new Uri($"{Root}/imports", UriKind.Relative), form);
        return (await response.ReadJsonExpectingAsync(HttpStatusCode.OK)).GetProperty("data").Clone();
    }
}
