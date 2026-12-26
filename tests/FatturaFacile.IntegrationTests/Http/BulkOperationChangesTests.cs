// <copyright file="BulkOperationChangesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Exports, bulk updates, quality rules, audit, duplicates and merge over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class BulkOperationChangesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/bulk-operations";

    private const string Products = "sku;name;sale_price;cost_price\nE-1;Alpha;10;4\nE-2;Beta;20;5\nE-3;Gamma;30;6\n";

    /// <summary>An export is downloaded by its tenant only.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Export_AndDownload_StayInTheTenant()
    {
        using var client = await ClientAsync("BulkExp");
        using var other = await ClientAsync("BulkExpOther");
        await ImportAsync(client, "product_categories", "name\nServices\n");
        await ImportAsync(client, "products", "sku;name;category_name\nX-1;Alpha;Services\nX-2;Beta;\n");

        var csv = await DataAsync(await client.PostJsonAsync($"{Root}/exports", new { entity = "products", format = "csv", columns = new[] { "sku", "category_name" }, search = "alpha" }), HttpStatusCode.Accepted);
        var xlsx = await DataAsync(await client.PostJsonAsync($"{Root}/exports", new { entity = "products", format = "xlsx", filters = new { category_name = "services" } }), HttpStatusCode.Accepted);
        var id = csv.GetProperty("id").GetGuid();
        using var file = await client.GetAtAsync($"{Root}/operations/{id}/download");
        using var workbook = await client.GetAtAsync($"{Root}/operations/{xlsx.GetProperty("id").GetGuid()}/download");
        using var foreign = await other.GetAtAsync($"{Root}/operations/{id}/download");
        var theirs = await DataAsync(await other.PostJsonAsync($"{Root}/exports", new { entity = "products", format = "csv" }), HttpStatusCode.Accepted);
        foreach (var entity in new[] { "employees", "assets", "invoices", "journal_entries" })
        {
            _ = await DataAsync(await client.PostJsonAsync($"{Root}/exports", new { entity, format = "csv" }), HttpStatusCode.Accepted);
        }

        using var badColumn = await client.PostJsonAsync($"{Root}/exports", new { entity = "products", format = "csv", columns = new[] { "ghost" } });
        using var badFilter = await client.PostJsonAsync($"{Root}/exports", new { entity = "products", format = "csv", filters = new { ghost = "1" } });
        using var badFormat = await client.PostJsonAsync($"{Root}/exports", new { entity = "products", format = "pdf" });

        var text = await file.Content.ReadAsStringAsync();
        Assert.Contains("\"X-1\";\"Services\"", text, StringComparison.Ordinal);
        Assert.DoesNotContain("X-2", text, StringComparison.Ordinal);
        Assert.Equal(1, xlsx.GetProperty("total_rows").GetInt32());
        Assert.Equal(HttpStatusCode.OK, workbook.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(0, theirs.GetProperty("total_rows").GetInt32());
        Assert.True((await badColumn.ReadJsonAsync()).HasError("columns"));
        Assert.True((await badFilter.ReadJsonAsync()).HasError("filters"));
        Assert.True((await badFormat.ReadJsonAsync()).HasError("format"));
    }

    /// <summary>A preview writes nothing, the update persists, the rollback restores, other tenants are untouched.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task BulkUpdate_PreviewApplyRollback()
    {
        using var client = await ClientAsync("BulkUpd");
        using var other = await ClientAsync("BulkUpdOther");
        await ImportAsync(client, "products", Products);
        await ImportAsync(other, "products", Products);
        var request = new { entity = "products", filters = new { is_active = true }, changes = new[] { new { field = "sale_price", mode = "increase_percent", value = (object)10 } } };

        var preview = await DataAsync(await client.PostJsonAsync($"{Root}/bulk-updates/preview", request));
        var untouched = await ExportAsync(client);
        var done = await DataAsync(await client.PostJsonAsync($"{Root}/bulk-updates", request), HttpStatusCode.Accepted);
        var changed = await ExportAsync(client);
        var foreign = await ExportAsync(other);
        using var foreignRollback = await other.PostJsonAsync($"{Root}/operations/{done.GetProperty("id").GetGuid()}/rollback", new { });
        _ = await DataAsync(await client.PostJsonAsync($"{Root}/operations/{done.GetProperty("id").GetGuid()}/rollback", new { }));
        var restored = await ExportAsync(client);

        Assert.Equal(3, preview.GetProperty("affected_count").GetInt32());
        Assert.Equal(3, preview.GetProperty("sample").GetArrayLength());
        Assert.Contains("\"E-1\";\"10\"", untouched, StringComparison.Ordinal);
        Assert.Equal(3, done.GetProperty("success_rows").GetInt32());
        Assert.Contains("\"E-1\";\"11\"", changed, StringComparison.Ordinal);
        Assert.Contains("\"E-1\";\"10\"", foreign, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, foreignRollback.StatusCode);
        Assert.Contains("\"E-1\";\"10\"", restored, StringComparison.Ordinal);
    }

    /// <summary>Unsafe or invalid updates are refused; rejected records are reported.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task BulkUpdate_Refusals()
    {
        using var client = await ClientAsync("BulkUpdBad");
        using var other = await ClientAsync("BulkUpdBadOther");
        await ImportAsync(client, "products", Products);
        await ImportAsync(other, "products", "sku;name\nO-1;Other\n");
        var exported = await DataAsync(await other.PostJsonAsync($"{Root}/bulk-updates/preview", new { entity = "products", search = "Other", changes = new[] { new { field = "sale_price", mode = "set", value = "1" } } }));
        var foreignId = exported.GetProperty("sample")[0].GetProperty("id").GetString();

        using var everything = await UpdateAsync(client, new { entity = "products", changes = Change("sale_price", "set", "1") });
        using var emptyFilter = await UpdateAsync(client, new { entity = "products", filters = new { sku = string.Empty }, changes = Change("sale_price", "set", "1") });
        using var foreign = await UpdateAsync(client, new { entity = "products", ids = new[] { foreignId }, changes = Change("sale_price", "set", "1") });
        using var notUpdatable = await UpdateAsync(client, new { entity = "products", search = "a", changes = Change("sku", "set", "1") });
        using var badMode = await UpdateAsync(client, new { entity = "products", search = "a", changes = Change("is_active", "increase_amount", "1") });
        using var clear = await UpdateAsync(client, new { entity = "products", search = "a", changes = Change("tax_rate", "clear", null) });
        using var badValue = await UpdateAsync(client, new { entity = "products", search = "a", changes = Change("tax_rate", "set", "200") });
        using var readOnly = await UpdateAsync(client, new { entity = "employees", search = "a", changes = Change("first_name", "set", "x") });
        var rejected = await DataAsync(await UpdateAsync(client, new { entity = "products", search = "a", changes = Change("tax_rate", "increase_amount", "90") }), HttpStatusCode.Accepted);
        using var report = await client.GetAtAsync($"{Root}/operations/{rejected.GetProperty("id").GetGuid()}/error-report");

        Assert.True((await everything.ReadJsonAsync()).HasError("ids"));
        Assert.True((await emptyFilter.ReadJsonAsync()).HasError("ids"));
        Assert.True((await foreign.ReadJsonAsync()).HasError("ids"));
        Assert.True((await notUpdatable.ReadJsonAsync()).HasError("changes.0.field"));
        Assert.True((await badMode.ReadJsonAsync()).HasError("changes.0.mode"));
        Assert.True((await clear.ReadJsonAsync()).HasError("changes.0.mode"));
        Assert.True((await badValue.ReadJsonAsync()).HasError("changes.0.value"));
        Assert.True((await readOnly.ReadJsonAsync()).HasError("entity"));
        Assert.Equal(3, rejected.GetProperty("error_rows").GetInt32());
        Assert.Equal(HttpStatusCode.OK, report.StatusCode);
    }

    /// <summary>Saved rules persist per tenant and drive the audit and the import checks.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task QualityRules_Audit()
    {
        using var client = await ClientAsync("BulkDq");
        using var other = await ClientAsync("BulkDqOther");
        await ImportAsync(client, "customers", "company_name;email;country\nDup;d@bulk.example;CH\nDup;d@bulk.example;CH\n", new { dedupe_key = "email", dedupe_strategy = "create_duplicate" });

        var before = await DataAsync(await client.GetAtAsync($"{Root}/data-quality/audit?entity=customers"));
        var body = new { entity_type = "customers", rules = new[] { new { rule_type = "integrity", rule_code = "missing_fiscal_identifier", is_enabled = false, severity = "info" } } };
        _ = await DataAsync(await client.PutJsonAsync($"{Root}/data-quality/rules", body));
        _ = await DataAsync(await client.PutJsonAsync($"{Root}/data-quality/rules", body));
        var saved = await DataAsync(await client.GetAtAsync($"{Root}/data-quality/rules?entity=customers"));
        var theirs = await DataAsync(await other.GetAtAsync($"{Root}/data-quality/rules?entity=customers"));
        var after = await DataAsync(await client.GetAtAsync($"{Root}/data-quality/audit?entity=customers"));
        var empty = await DataAsync(await other.GetAtAsync($"{Root}/data-quality/audit?entity=customers"));
        using var unknown = await client.PutJsonAsync($"{Root}/data-quality/rules", new { entity_type = "customers", rules = new[] { new { rule_type = "integrity", rule_code = "nope", is_enabled = true } } });
        using var badEntity = await client.GetAtAsync($"{Root}/data-quality/audit?entity=nope");

        static bool Enabled(JsonElement rules) => rules.GetProperty("rules").EnumerateArray()
            .Single(r => string.Equals(r.GetProperty("rule_code").GetString(), "missing_fiscal_identifier", StringComparison.Ordinal)).GetProperty("is_enabled").GetBoolean();

        Assert.Equal(2, before.GetProperty("total_records").GetInt32());
        Assert.NotEqual(0, before.GetProperty("issues").GetArrayLength());
        Assert.False(Enabled(saved));
        Assert.True(Enabled(theirs));
        Assert.Equal(0, after.GetProperty("issues").GetArrayLength());
        Assert.Equal(0, empty.GetProperty("total_records").GetInt32());
        Assert.True((await unknown.ReadJsonAsync()).HasError("rules.0.rule_code"));
        Assert.True((await badEntity.ReadJsonAsync()).HasError("entity"));
    }

    /// <summary>A merge previews first, moves the references and never reaches another tenant.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Duplicates_AndMerge()
    {
        using var client = await ClientAsync("BulkMrg");
        using var other = await ClientAsync("BulkMrgOther");
        await ImportAsync(client, "product_categories", "name\nKeep\nDrop\n");
        await ImportAsync(client, "products", "sku;name;category_name\nM-1;Same;Drop\nM-2;Same;\n");
        var categories = await DataAsync(await client.PostJsonAsync($"{Root}/bulk-updates/preview", new { entity = "products", search = "M-", changes = new[] { new { field = "category_name", mode = "set", value = "Keep" } } }));
        var groups = await DataAsync(await client.GetAtAsync($"{Root}/data-quality/duplicates?entity=products&key=name"));
        var records = groups[0].GetProperty("records").EnumerateArray().ToDictionary(r => r.GetProperty("sku").GetString()!, r => r.GetProperty("id").GetString()!);
        var request = new { entity = "products", survivor_id = records["M-2"], duplicate_ids = new[] { records["M-1"] } };

        using var foreign = await other.PostJsonAsync($"{Root}/data-quality/merge", request);
        var preview = await DataAsync(await client.PostJsonAsync($"{Root}/data-quality/merge", new { request.entity, request.survivor_id, request.duplicate_ids, dry_run = true }));
        var still = await DataAsync(await client.GetAtAsync($"{Root}/data-quality/duplicates?entity=products&key=name"));
        var merged = await DataAsync(await client.PostJsonAsync($"{Root}/data-quality/merge", request));
        var gone = await DataAsync(await client.GetAtAsync($"{Root}/data-quality/duplicates?entity=products&key=name&per_page=5"));
        using var rollback = await client.PostJsonAsync($"{Root}/operations/{merged.GetProperty("id").GetGuid()}/rollback", new { });
        using var self = await client.PostJsonAsync($"{Root}/data-quality/merge", new { entity = "products", survivor_id = records["M-2"], duplicate_ids = new[] { records["M-2"] } });
        using var badKey = await client.GetAtAsync($"{Root}/data-quality/duplicates?entity=products&key=nope");
        using var badPage = await client.GetAtAsync($"{Root}/data-quality/duplicates?entity=products&key=name&page=x");
        using var readOnly = await client.PostJsonAsync($"{Root}/data-quality/merge", new { entity = "invoices", survivor_id = records["M-2"], duplicate_ids = new[] { records["M-1"] } });

        Assert.Equal(2, categories.GetProperty("affected_count").GetInt32());
        Assert.True((await foreign.ReadJsonAsync()).HasError("survivor_id"));
        Assert.Contains(preview.GetProperty("changes").EnumerateArray(), c => string.Equals(c.GetProperty("column").GetString(), "category_id", StringComparison.Ordinal));
        Assert.Equal(1, still.GetArrayLength());
        Assert.Equal("merge", merged.GetProperty("type").GetString());
        Assert.Equal(1, merged.GetProperty("success_rows").GetInt32());
        Assert.Equal(0, gone.GetArrayLength());
        Assert.Equal(HttpStatusCode.Conflict, rollback.StatusCode);
        Assert.True((await self.ReadJsonAsync()).HasError("duplicate_ids"));
        Assert.True((await badKey.ReadJsonAsync()).HasError("key"));
        Assert.True((await badPage.ReadJsonAsync()).HasError("page"));
        Assert.True((await readOnly.ReadJsonAsync()).HasError("entity"));
    }

    /// <summary>References move with a merge; hierarchies and used ledger codes are protected.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Merge_ReferencesAndProtections()
    {
        using var client = await ClientAsync("BulkRefMrg");
        await ImportAsync(client, "product_categories", "name\nKeep\nDrop\n");
        await ImportAsync(client, "product_categories", "name;parent_name\nChild;Keep\n");
        await ImportAsync(client, "products", "sku;name;category_name\nR-1;Item;Drop\n");
        await ImportAsync(client, "chart_of_accounts", "code;name;type\n9100;Cash;asset\n9101;Cash two;asset\n");
        await ImportAsync(client, "chart_of_accounts", "code;name;type;parent_code\n9102;Sub;asset;9101\n");
        var categories = await CategoryIdsAsync(client);
        var accounts = await IdsAsync(client, "chart_of_accounts", "code", "is_active", "true", "9100", "9101");

        using var loop = await MergeAsync(client, "product_categories", categories["Child"], categories["Keep"]);
        using var used = await MergeAsync(client, "chart_of_accounts", accounts["9100"], accounts["9101"]);
        var merged = await DataAsync(await MergeAsync(client, "product_categories", categories["Keep"], categories["Drop"]));
        var products = await DataAsync(await client.PostJsonAsync($"{Root}/exports", new { entity = "products", format = "csv", columns = new[] { "sku", "category_name" } }), HttpStatusCode.Accepted);
        using var file = await client.GetAtAsync($"{Root}/operations/{products.GetProperty("id").GetGuid()}/download");

        Assert.Equal(HttpStatusCode.Conflict, loop.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, used.StatusCode);
        Assert.Equal(1, merged.GetProperty("merge").GetProperty("repointed").GetInt32());
        Assert.Contains("\"R-1\";\"Keep\"", await file.Content.ReadAsStringAsync(), StringComparison.Ordinal);
    }

    private static object[] Change(string field, string mode, string? value) => [new { field, mode, value }];

    private static Task<HttpResponseMessage> UpdateAsync(HttpClient client, object body) => client.PostJsonAsync($"{Root}/bulk-updates", body);

    private static Task<HttpResponseMessage> MergeAsync(HttpClient client, string entity, string survivor, string duplicate) =>
        client.PostJsonAsync($"{Root}/data-quality/merge", new { entity, survivor_id = survivor, duplicate_ids = new[] { duplicate } });

    private static async Task<Dictionary<string, string>> IdsAsync(HttpClient client, string entity, string field, string mutable, string value, params string[] names)
    {
        var ids = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var name in names)
        {
            var filters = new Dictionary<string, string>(StringComparer.Ordinal) { [field] = name };
            var preview = await DataAsync(await client.PostJsonAsync($"{Root}/bulk-updates/preview", new { entity, filters, changes = new[] { new { field = mutable, mode = "set", value } } }));
            ids[name] = preview.GetProperty("sample")[0].GetProperty("id").GetString()!;
        }

        return ids;
    }

    private static async Task<Dictionary<string, string>> CategoryIdsAsync(HttpClient client)
    {
        var categories = await DataAsync(await client.GetAtAsync("/api/v1/catalog/categories"));
        return categories.EnumerateArray().ToDictionary(c => c.GetProperty("name").GetString()!, c => c.GetProperty("id").GetString()!, StringComparer.Ordinal);
    }

    private static async Task<string> ExportAsync(HttpClient client)
    {
        var operation = await DataAsync(await client.PostJsonAsync($"{Root}/exports", new { entity = "products", format = "csv", columns = new[] { "sku", "sale_price" } }), HttpStatusCode.Accepted);
        using var file = await client.GetAtAsync($"{Root}/operations/{operation.GetProperty("id").GetGuid()}/download");
        return await file.Content.ReadAsStringAsync();
    }

    private static async Task ImportAsync(HttpClient client, string entity, string content, object? options = null)
    {
        using var form = new MultipartFormDataContent
        {
            { new StringContent(entity), "entity" },
            { new ByteArrayContent(Encoding.UTF8.GetBytes(content)), "file", "data.csv" },
        };
        var upload = await DataAsync(await client.PostAsync(new Uri($"{Root}/imports", UriKind.Relative), form), HttpStatusCode.Created);
        var done = await DataAsync(await client.PostJsonAsync($"{Root}/imports/{upload.GetProperty("id").GetGuid()}/start", options ?? new { }), HttpStatusCode.Accepted);
        Assert.Equal(0, done.GetProperty("error_rows").GetInt32());
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK, bool data = true)
    {
        var body = await response.ReadJsonAsync();
        Assert.True(response.StatusCode == expected, body.GetRawText());
        return data ? body.GetProperty("data") : body;
    }

    private async Task<HttpClient> ClientAsync(string label)
    {
        var world = await factory.SeedCatalogWorldAsync(label);
        return await factory.CreateBearerClientAsync(world.OwnerEmail);
    }
}
