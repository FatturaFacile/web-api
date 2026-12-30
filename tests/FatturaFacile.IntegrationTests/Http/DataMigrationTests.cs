// <copyright file="DataMigrationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The migration wizard over HTTP: upload, mapping, dry run, import, rollback and isolation.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DataMigrationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/data-migration";

    /// <summary>Options, templates, downloads and permissions.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Catalog_TemplatesAndPermissions()
    {
        var world = await factory.SeedCatalogWorldAsync("MigCat");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var template = new { name = "Mine", source_system = "Bexio", entity_type = "Products", column_mappings = new { sku = "Art", name = new { source_column = "Titel", default_value = "n/a" } } };

        var catalog = await DataAsync(await owner.GetAtAsync($"{Root}/metadata"));
        var saved = await DataAsync(await owner.PostJsonAsync($"{Root}/templates", template), HttpStatusCode.Created);
        var listed = await DataAsync(await owner.GetAtAsync($"{Root}/templates?source_system=Bexio&entity_type=Products"));
        using var invalid = await owner.PostJsonAsync($"{Root}/templates", new { name = string.Empty });
        using var forbidden = await reader.PostJsonAsync($"{Root}/templates", template);
        using var readable = await reader.GetAtAsync($"{Root}/templates");
        using var xlsx = await owner.GetAtAsync($"{Root}/templates/download?entity_type=Customers");
        using var csv = await owner.GetAtAsync($"{Root}/templates/download?entity_type=Customers&format=csv&locale=de-CH");
        using var unknown = await owner.GetAtAsync($"{Root}/templates/download?entity_type=Nope");
        var job = await DataAsync(await UploadAsync(owner, "Bexio", "Products", "Art;Titel\nA-1;One\n"), HttpStatusCode.Created);

        Assert.Equal(11, catalog.GetProperty("connectors").GetArrayLength());
        Assert.Equal(8, catalog.GetProperty("entities").GetArrayLength());
        Assert.Equal(2, listed.GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readable.StatusCode);
        Assert.Equal(HttpStatusCode.OK, xlsx.StatusCode);
        Assert.Contains("company_name", await csv.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(saved.GetProperty("id").GetGuid(), job.GetProperty("source_metadata_json").GetProperty("matched_template_id").GetGuid());
    }

    /// <summary>A rejected row is corrected, imported and rolled back, and can be imported again.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Customers_Lifecycle()
    {
        var world = await factory.SeedCatalogWorldAsync("MigCus");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        const string File = "company_name;country;email;vat_number;street;postal_code;city\nAlpha Srl;IT;a@mig.example;IT00743110157;Via Roma 1;20100;Milano\nBeta SA;CH;broken;;;;\n";

        var job = await DataAsync(await UploadAsync(client, "GenericCsvXlsx", "Customers", File), HttpStatusCode.Created);
        var path = $"{Root}/jobs/{job.GetProperty("id").GetGuid()}";
        var mapped = await DataAsync(await client.PostJsonAsync($"{path}/auto-map", new { value_transformations = new { date_format = "d.m.Y" } }));
        var failed = await DataAsync(await client.PostJsonAsync($"{path}/dry-run", new { }));
        using var early = await client.PostJsonAsync($"{path}/commit", new { });
        var report = await DataAsync(await client.GetAtAsync($"{path}/dry-run-report?unresolved_only=true&entity_type=Customers"));
        var rowId = report.GetProperty("staging_rows")[1].GetProperty("id").GetGuid();
        using var unknownField = await client.PatchJsonAsync($"{path}/staging-rows/{rowId}", new { values = new { nope = "1" } });
        using var unknownRow = await client.PatchJsonAsync($"{path}/staging-rows/{Guid.NewGuid()}", new { values = new { email = "b@mig.example" } });
        _ = await DataAsync(await client.PatchJsonAsync($"{path}/staging-rows/{rowId}", new { values = new { email = "b@mig.example" } }));
        var passed = await DataAsync(await client.PostJsonAsync($"{path}/dry-run", new { }));
        var before = await DataAsync(await client.GetAtAsync("/api/v1/crm/contacts?search=Alpha"));
        var committed = await DataAsync(await client.PostJsonAsync($"{path}/commit", new { }));
        using var twice = await client.PostJsonAsync($"{path}/commit", new { });
        var after = await DataAsync(await client.GetAtAsync("/api/v1/crm/contacts?search=Alpha"));
        var shown = await DataAsync(await client.GetAtAsync(path));
        var list = await DataAsync(await client.GetAtAsync($"{Root}/jobs?status=Completed&source_system=GenericCsvXlsx"));
        var undone = await DataAsync(await client.PostJsonAsync($"{path}/rollback", new { }));
        var removed = await DataAsync(await client.GetAtAsync("/api/v1/crm/contacts?search=Alpha"));
        using var undoneTwice = await client.PostJsonAsync($"{path}/rollback", new { });
        var again = await DataAsync(await UploadAsync(client, "GenericCsvXlsx", "Customers", "company_name;country;vat_number\nAlpha Srl;IT;IT00743110157\n"), HttpStatusCode.Created);
        var reimported = await DataAsync(await client.PostJsonAsync($"{Root}/jobs/{again.GetProperty("id").GetGuid()}/commit", new { }));

        Assert.Equal("Mapped", mapped.GetProperty("status").GetString());
        Assert.False(failed.GetProperty("summary").GetProperty("dry_run_passed").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        Assert.Equal("dataMigration.error.INVALID_VALUE", report.GetProperty("errors")[0].GetProperty("message_key").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownField.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownRow.StatusCode);
        Assert.True(passed.GetProperty("summary").GetProperty("dry_run_passed").GetBoolean());
        Assert.Equal(0, before.GetArrayLength());
        Assert.Equal(2, committed.GetProperty("imported_rows").GetInt32());
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);
        Assert.Equal(1, after.GetArrayLength());
        Assert.Equal("Completed", shown.GetProperty("status").GetString());
        Assert.Equal(1, list.GetArrayLength());
        Assert.Equal("RolledBack", undone.GetProperty("job").GetProperty("status").GetString());
        Assert.Equal(0, removed.GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, undoneTwice.StatusCode);
        Assert.Equal(1, reimported.GetProperty("imported_rows").GetInt32());
    }

    /// <summary>Every entity is imported and removed again.</summary>
    /// <param name="entity">The entity.</param>
    /// <param name="content">The file.</param>
    /// <param name="imported">The imported rows.</param>
    /// <returns>A task.</returns>
    [Theory]
    [InlineData("ChartOfAccounts", "code;name;type;parent_code\nMIG2;Child;asset;MIG1\nMIG1;Parent;asset;\n", 2)]
    [InlineData("Products", "sku;name;sale_price;tax_rate\nMIG-P;Widget;10.50;8.1\n", 1)]
    [InlineData("Vendors", "company_name;country;uid_number\nSupplier AG;CH;CHE-105.805.239\n", 1)]
    [InlineData("Employees", "email;first_name;last_name;hire_date;base_salary\nnew@mig.example;Mia;Neu;2025-01-01;6500\n", 1)]
    [InlineData("OpenArApItems", "ledger_side;counterparty_name;document_number;posting_date;due_date;original_amount;open_amount\nAR;Debtor;R-1;2025-12-01;2026-01-01;100;40\nAP;Creditor;P-1;2025-12-01;2026-01-01;200;200\n", 2)]
    [InlineData("HistoricalInvoices", "direction;invoice_number;date;counterparty_name;total_net;total_tax;total_gross\nactive;MIG-1;2025-03-10;Buyer;100;22;122\npassive;MIG-2;2025-03-10;Seller;100;22;122\n", 2)]
    public async Task Import_EveryEntity(string entity, string content, int imported)
    {
        var world = await factory.SeedCatalogWorldAsync("Mig" + entity[..4]);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var job = await DataAsync(await UploadAsync(client, "GenericCsvXlsx", entity, content), HttpStatusCode.Created);
        var path = $"{Root}/jobs/{job.GetProperty("id").GetGuid()}";
        var committed = await DataAsync(await client.PostJsonAsync($"{path}/commit", new { }));
        var undone = await DataAsync(await client.PostJsonAsync($"{path}/rollback", new { }));

        Assert.Equal(imported, committed.GetProperty("imported_rows").GetInt32());
        Assert.Equal(committed.GetProperty("manifest_entries").GetInt32(), undone.GetProperty("reverted_records").GetInt32());
    }

    /// <summary>Opening balances must balance and become a draft journal.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task OpeningBalances_BalanceAndRollback()
    {
        var world = await factory.SeedCatalogWorldAsync("MigGl");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var accounts = await DataAsync(await UploadAsync(client, "Bexio", "ChartOfAccounts", "code;name;type\nGL1;Bank;asset\nGL2;Capital;equity\n"), HttpStatusCode.Created);
        _ = await DataAsync(await client.PostJsonAsync($"{Root}/jobs/{accounts.GetProperty("id").GetGuid()}/commit", new { }));
        const string Header = "entry_date;account_code;description;debit_amount;credit_amount\n";

        var unbalanced = await DataAsync(await UploadAsync(client, "Bexio", "OpeningGlBalances", Header + "01.01.2026;GL1;Open;100;\n01.01.2026;GL2;Open;;90\n"), HttpStatusCode.Created);
        var refused = await DataAsync(await client.PostJsonAsync($"{Root}/jobs/{unbalanced.GetProperty("id").GetGuid()}/dry-run", new { }));
        var balanced = await DataAsync(await UploadAsync(client, "Bexio", "OpeningGlBalances", Header + "01.01.2026;GL1;Open;100;\n01.01.2026;GL2;Open;;100\n"), HttpStatusCode.Created);
        var path = $"{Root}/jobs/{balanced.GetProperty("id").GetGuid()}";
        var committed = await DataAsync(await client.PostJsonAsync($"{path}/commit", new { }));
        using var accountsInUse = await client.PostJsonAsync($"{Root}/jobs/{accounts.GetProperty("id").GetGuid()}/rollback", new { });
        var undone = await DataAsync(await client.PostJsonAsync($"{path}/rollback", new { }));

        Assert.False(refused.GetProperty("summary").GetProperty("gl_balance").GetProperty("is_balanced").GetBoolean());
        Assert.Equal(2, committed.GetProperty("imported_rows").GetInt32());
        Assert.Equal(HttpStatusCode.Conflict, accountsInUse.StatusCode);
        Assert.Equal(3, undone.GetProperty("reverted_records").GetInt32());
    }

    /// <summary>Another tenant sees no job, row or template; uploads are limited.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Tenants_AreIsolated_AndUploadsRefused()
    {
        var first = await factory.SeedCatalogWorldAsync("MigIsoA");
        var second = await factory.SeedCatalogWorldAsync("MigIsoB");
        using var owner = await factory.CreateBearerClientAsync(first.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(second.OwnerEmail);
        var job = await DataAsync(await UploadAsync(owner, "Odoo", "Products", "sku;name;sale_price\nI-1;Item;1\n"), HttpStatusCode.Created);
        var path = $"{Root}/jobs/{job.GetProperty("id").GetGuid()}";
        var report = await DataAsync(await owner.GetAtAsync($"{path}/dry-run-report"));
        var rowId = report.GetProperty("staging_rows")[0].GetProperty("id").GetGuid();
        _ = await DataAsync(await owner.PostJsonAsync($"{Root}/templates", new { name = "Secret", source_system = "Odoo", entity_type = "Employees", column_mappings = new { email = "m" } }), HttpStatusCode.Created);

        using var shown = await stranger.GetAtAsync(path);
        using var seen = await stranger.GetAtAsync($"{path}/dry-run-report");
        using var mapped = await stranger.PostJsonAsync($"{path}/auto-map", new { });
        using var checkedRows = await stranger.PostJsonAsync($"{path}/dry-run", new { });
        using var patched = await stranger.PatchJsonAsync($"{path}/staging-rows/{rowId}", new { values = new { sku = "X" } });
        using var committed = await stranger.PostJsonAsync($"{path}/commit", new { });
        using var undone = await stranger.PostJsonAsync($"{path}/rollback", new { });
        var list = await DataAsync(await stranger.GetAtAsync($"{Root}/jobs"));
        var templates = await DataAsync(await stranger.GetAtAsync($"{Root}/templates?source_system=Odoo&entity_type=Employees"));
        using var executable = await UploadAsync(owner, "Odoo", "Products", "x", "a.exe");
        using var tableForArchive = await UploadAsync(owner, "FatturaPaXmlZipArchive", "Products", "a\n1\n");
        using var noTarget = await UploadAsync(owner, "Odoo", "Nope", "a\n1\n");
        using var noCompany = await UploadAsync(owner, "Odoo", "Products", "a\n1\n", company: Guid.NewGuid());

        foreach (var response in new[] { shown, seen, mapped, checkedRows, patched, committed, undone })
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        Assert.Equal(0, list.GetArrayLength());
        Assert.Equal(0, templates.GetArrayLength());
        Assert.True((await executable.ReadJsonAsync()).HasError("file"));
        Assert.True((await tableForArchive.ReadJsonAsync()).HasError("file"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noTarget.StatusCode);
        Assert.True((await noCompany.ReadJsonAsync()).HasError("legal_entity_id"));
    }

    /// <summary>Jobs of one company are invisible while another is active.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Companies_AreIsolated()
    {
        var world = await factory.SeedCatalogWorldAsync("MigComp");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = (await client.CreateAsync("/api/v1/companies", new { code = "MA", legal_name = "A" })).Id();
        var second = (await client.CreateAsync("/api/v1/companies", new { code = "MB", legal_name = "B" })).Id();
        client.DefaultRequestHeaders.Add("X-Company-Id", first);
        var job = await DataAsync(await UploadAsync(client, "Odoo", "Products", "sku;name;sale_price\nC-1;Item;1\n"), HttpStatusCode.Created);
        var path = $"{Root}/jobs/{job.GetProperty("id").GetGuid()}";

        _ = client.DefaultRequestHeaders.Remove("X-Company-Id");
        client.DefaultRequestHeaders.Add("X-Company-Id", second);
        using var hidden = await client.GetAtAsync(path);
        using var commit = await client.PostJsonAsync($"{path}/commit", new { });
        var list = await DataAsync(await client.GetAtAsync($"{Root}/jobs"));

        Assert.Equal(first, job.GetProperty("legal_entity_id").GetString());
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, commit.StatusCode);
        Assert.Equal(0, list.GetArrayLength());
    }

    private static async Task<HttpResponseMessage> UploadAsync(HttpClient client, string source, string target, string content, string name = "data.csv", Guid? company = null)
    {
        using var form = new MultipartFormDataContent
        {
            { new StringContent(source), "source_system" },
            { new StringContent(target), "target_entities[]" },
            { new ByteArrayContent(Encoding.UTF8.GetBytes(content)), "file", name },
        };
        if (company is { } id)
        {
            form.Add(new StringContent(id.ToString()), "legal_entity_id");
        }

        return await client.PostAsync(new Uri($"{Root}/jobs", UriKind.Relative), form);
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        var body = await response.ReadJsonAsync();
        Assert.True(response.StatusCode == expected, body.GetRawText());
        return body.GetProperty("data");
    }
}
