// <copyright file="BulkOperationsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The catalog, import wizard, history, rollback and duplicate review over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class BulkOperationsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/bulk-operations";

    /// <summary>The catalog and the templates.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Catalog_AndTemplates()
    {
        var world = await factory.SeedCatalogWorldAsync("BulkCat");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var catalog = await DataAsync(await client.GetAtAsync($"{Root}/entities"));
        using var csv = await client.GetAtAsync($"{Root}/entities/customers/template?locale=de-CH");
        using var xlsx = await client.GetAtAsync($"{Root}/entities/products/template?format=xlsx");
        using var exportOnly = await client.GetAtAsync($"{Root}/entities/employees/template");
        using var badFormat = await client.GetAtAsync($"{Root}/entities/products/template?format=pdf");

        Assert.Equal(12, catalog.GetProperty("entities").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, csv.StatusCode);
        Assert.Contains("\"#", await csv.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, xlsx.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, exportOnly.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFormat.StatusCode);
    }

    /// <summary>A customer import with preview, dry-run, review, error report and rollback.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Import_Lifecycle()
    {
        var world = await factory.SeedCatalogWorldAsync("BulkImp");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        const string File = "company_name;email;country\nAlpha SA;alpha@bulk.example;CH\nBeta SA;beta@bulk.example;CH\nAlpha copy;ALPHA@bulk.example;CH\nBroken;nobody;CH\n";

        var upload = await DataAsync(await UploadAsync(client, "customers", File), HttpStatusCode.Created);
        var id = upload.GetProperty("id").GetGuid();
        var options = new { dedupe_key = "email", dedupe_strategy = "flag_for_review" };
        var preview = await DataAsync(await client.PostJsonAsync($"{Root}/imports/{id}/preview", options));
        var dryRun = await DataAsync(await client.PostJsonAsync($"{Root}/imports/{id}/preview", new { full_dry_run = true }), HttpStatusCode.Accepted);
        var started = await DataAsync(await client.PostJsonAsync($"{Root}/imports/{id}/start", new { }), HttpStatusCode.Accepted);
        using var again = await client.PostJsonAsync($"{Root}/imports/{id}/start", new { });
        var list = await DataAsync(await client.GetAtAsync($"{Root}/operations?type=import&status=completed&entity_type=customers"));
        var shown = await DataAsync(await client.GetAtAsync($"{Root}/operations/{id}"));
        using var report = await client.GetAtAsync($"{Root}/operations/{id}/error-report");
        using var workbook = await client.GetAtAsync($"{Root}/operations/{id}/error-report?format=xlsx");
        var reviews = await DataAsync(await client.GetAtAsync($"{Root}/operations/{id}/duplicates"));
        var reviewId = reviews[0].GetProperty("id").GetGuid();
        var resolve = $"{Root}/operations/{id}/duplicates/{reviewId}/resolve";
        using var invalid = await client.PostJsonAsync(resolve, new { action = "nope" });
        var kept = await DataAsync(await client.PostJsonAsync(resolve, new { action = "keep_both" }));
        using var twice = await client.PostJsonAsync(resolve, new { action = "dismiss" });
        var undone = await DataAsync(await client.PostJsonAsync($"{Root}/operations/{id}/rollback", new { }));
        using var undoneTwice = await client.PostJsonAsync($"{Root}/operations/{id}/rollback", new { });

        Assert.Equal("email", upload.GetProperty("suggested_mapping").GetProperty("email").GetString());
        Assert.Equal(4, preview.GetProperty("summary").GetProperty("checked").GetInt32());
        Assert.Equal(1, preview.GetProperty("summary").GetProperty("errors").GetInt32());
        Assert.Equal(1, preview.GetProperty("summary").GetProperty("duplicates").GetInt32());
        Assert.Equal(1, dryRun.GetProperty("dry_run").GetProperty("errors").GetInt32());
        Assert.Equal("completed", started.GetProperty("status").GetString());
        Assert.Equal(2, started.GetProperty("success_rows").GetInt32());
        Assert.Equal(1, started.GetProperty("error_rows").GetInt32());
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal(1, list.GetArrayLength());
        Assert.Equal(100, shown.GetProperty("progress_percent").GetInt32());
        Assert.True(shown.GetProperty("can_rollback").GetBoolean());
        Assert.Contains("nobody", await report.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, workbook.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal("kept", kept.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);
        Assert.Equal("rolled_back", undone.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, undoneTwice.StatusCode);
    }

    /// <summary>Every importable entity creates, updates its duplicates and rolls back.</summary>
    /// <param name="entity">The entity.</param>
    /// <param name="key">The duplicate key.</param>
    /// <param name="created">The first file.</param>
    /// <param name="changed">The second file.</param>
    /// <returns>A task.</returns>
    [Theory]
    [InlineData("suppliers", "email", "company_name;email;phone;vat_number\nSup;s@bulk.example;091 123 45 67;IT00743110157\n", "company_name;email;iban;payment_terms_days;pec;sdi_code\nSup two;s@bulk.example;CH9300762011623852957;60;p@bulk.example;0000000\n")]
    [InlineData("products", "sku", "sku;name;sale_price\nP-1;Widget;10\n", "sku;name;barcode;description;cost_price;min_stock;is_active;track_inventory\nP-1;Widget two;761;Text;4;2;false;false\n")]
    [InlineData("product_categories", "name", "name\nServices\nGoods\n", "name;parent_name\nGoods;Services\n")]
    [InlineData("chart_of_accounts", "code", "code;name;type\n9100;Cash;asset\n9000;Root;asset\n", "code;name;type;parent_code;description;currency;standard;is_active;is_postable\n9100;Bank;expense;9000;Text;CHF;it_general_ledger;false;false\n")]
    [InlineData("vat_codes", "code_country", "code;country_iso;rate\nBULK1;IT;22\n", "code;country_iso;rate;description;nature;is_reverse_charge;is_active\nBULK1;it;10;Reduced;N1;true;false\n")]
    [InlineData("payment_terms", "code", "code;name;days\nBULK30;Net;30\n", "code;name;days;end_of_month;discount_percent;discount_days\nBULK30;Net two;60;true;2;10\n")]
    [InlineData("warehouses", "code", "code;name\nBW1;Main\n", "code;name;address;city;postal_code;country;is_active\nBW1;Second;Via Roma 1;Lugano;6900;CH;false\n")]
    public async Task Import_EveryEntity(string entity, string key, string created, string changed)
    {
        var world = await factory.SeedCatalogWorldAsync("Bulk" + entity[..3]);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var options = new { dedupe_key = key, dedupe_strategy = "update_existing" };

        var first = await ImportAsync(client, entity, created, options);
        var second = await ImportAsync(client, entity, changed, options);
        var repeated = await ImportAsync(client, entity, changed, options);
        var restored = await DataAsync(await client.PostJsonAsync($"{Root}/operations/{second.GetProperty("id").GetGuid()}/rollback", new { }));
        var removed = await DataAsync(await client.PostJsonAsync($"{Root}/operations/{first.GetProperty("id").GetGuid()}/rollback", new { }));

        Assert.Equal(0, first.GetProperty("error_rows").GetInt32());
        Assert.Equal(1, second.GetProperty("summary").GetProperty("updated").GetInt32());
        Assert.Equal(1, repeated.GetProperty("summary").GetProperty("unchanged").GetInt32());
        Assert.Equal("rolled_back", restored.GetProperty("status").GetString());
        Assert.Equal("rolled_back", removed.GetProperty("status").GetString());
    }

    /// <summary>Referenced records block a rollback; bad requests are refused; tenants are isolated.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Import_Refusals()
    {
        var world = await factory.SeedCatalogWorldAsync("BulkRef");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var categories = await ImportAsync(client, "product_categories", "name\nBlocked\n", new { });
        _ = await ImportAsync(client, "products", "sku;name;category_name\nB-1;Item;Blocked\n", new { });
        var categoryId = categories.GetProperty("id").GetGuid();

        using var blocked = await client.PostJsonAsync($"{Root}/operations/{categoryId}/rollback", new { });
        using var noReport = await client.GetAtAsync($"{Root}/operations/{categoryId}/error-report");
        using var unknown = await client.GetAtAsync($"{Root}/operations/{Guid.NewGuid()}");
        using var exportOnly = await UploadAsync(client, "employees", "a\n1\n");
        using var unsupported = await UploadAsync(client, "products", "a\n1\n", "a.pdf");
        using var empty = await UploadAsync(client, "products", "sku;name\n");
        var partial = await DataAsync(await UploadAsync(client, "products", "sku\nX\n"), HttpStatusCode.Created);
        var partialId = partial.GetProperty("id").GetGuid();
        using var incomplete = await client.PostJsonAsync($"{Root}/imports/{partialId}/start", new { });
        using var badKey = await client.PostJsonAsync($"{Root}/imports/{partialId}/preview", new { dedupe_key = "nope" });
        using var badField = await client.PostJsonAsync($"{Root}/imports/{partialId}/start", new { mapping = new { sku = "ghost" } });

        Assert.Equal(HttpStatusCode.Conflict, blocked.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, noReport.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.True((await exportOnly.ReadJsonAsync()).HasError("entity"));
        Assert.True((await unsupported.ReadJsonAsync()).HasError("file"));
        Assert.True((await empty.ReadJsonAsync()).HasError("file"));
        Assert.True((await incomplete.ReadJsonAsync()).HasError("mapping"));
        Assert.True((await badKey.ReadJsonAsync()).HasError("dedupe_key"));
        Assert.True((await badField.ReadJsonAsync()).HasError("mapping"));
    }

    private static async Task<HttpResponseMessage> UploadAsync(HttpClient client, string entity, string content, string name = "data.csv")
    {
        using var form = new MultipartFormDataContent
        {
            { new StringContent(entity), "entity" },
            { new ByteArrayContent(Encoding.UTF8.GetBytes(content)), "file", name },
        };
        return await client.PostAsync(new Uri($"{Root}/imports", UriKind.Relative), form);
    }

    private static async Task<JsonElement> ImportAsync(HttpClient client, string entity, string content, object options)
    {
        var upload = await DataAsync(await UploadAsync(client, entity, content), HttpStatusCode.Created);
        return await DataAsync(await client.PostJsonAsync($"{Root}/imports/{upload.GetProperty("id").GetGuid()}/start", options), HttpStatusCode.Accepted);
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        var body = await response.ReadJsonAsync();
        Assert.True(response.StatusCode == expected, body.GetRawText());
        return body.GetProperty("data");
    }
}
