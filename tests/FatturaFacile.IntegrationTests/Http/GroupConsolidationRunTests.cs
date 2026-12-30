// <copyright file="GroupConsolidationRunTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP tests of the packages, mappings, runs and journals of the group consolidation.</summary>
/// <param name="factory">The application.</param>
public sealed class GroupConsolidationRunTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/group-consolidation";
    private const string Header = "account_code;account_name;nature;debit;credit;counterparty;ic_tag\n";
    private const string HoldingCsv = Header + "1000;Cash;asset;906;0;;\n1100;Receivable;asset;94;0;S;ic_receivable\n1600;Investment;asset;800;0;;\n3000;Capital;equity;0;1800;;\n";
    private const string SubsidiaryCsv = Header + "1000;Cash;asset;1100;0;;\n2100;Payable;liability;0;100;H;ic_payable\n3000;Capital;equity;0;800;;\n4000;Sales;revenue;0;200;;\n";

    /// <summary>A perimeter is imported, checked, consolidated, finalized and reopened.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Consolidation_RunsEndToEnd()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("GcRun");
        using var http = client;
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var (path, holding, subsidiary) = await SetupAsync(client, world.Parent);

        var none = await DataAsync(() => client.GetAtAsync($"{Root}/nodes/{holding}/package"));
        using var early = await client.GetAtAsync(path + "/translation");
        var notReady = await DataAsync(() => client.GetAtAsync(path + "/validation"));
        using var blocked = await client.PostJsonAsync(path + "/execute", new { });
        using var external = await client.PostJsonAsync($"{Root}/nodes/{subsidiary}/package/extract", new { });

        using var first = await ImportAsync(client, holding, "h.csv", HoldingCsv);
        using var second = await ImportAsync(client, subsidiary, "s.csv", SubsidiaryCsv);
        var package = await DataAsync(() => client.GetAtAsync($"{Root}/nodes/{holding}/package"));
        var nodes = await DataAsync(() => client.GetAtAsync(path + "/nodes"));
        var ready = await DataAsync(() => client.GetAtAsync(path + "/validation"));
        using var forbidden = await reader.PostJsonAsync(path + "/execute", new { });
        using var tooSoon = await client.PostJsonAsync(path + "/finalize", new { });
        var run = await DataAsync(() => client.PostJsonAsync(path + "/execute", new { finalize = false }));
        var translation = await DataAsync(() => client.GetAtAsync(path + "/translation?lines=1"));
        var journals = await DataAsync(() => client.GetAtAsync(path + "/journals"));
        var minority = await DataAsync(() => client.GetAtAsync(path + "/journals?phase=phase_3_minority_interest"));
        var journalPath = $"{Root}/journals/{journals[0].GetProperty("id").GetString()}";
        var journal = await DataAsync(() => client.GetAtAsync(journalPath));
        using var automatic = await client.DeleteAtAsync(journalPath);
        using var notFinal = await client.PostJsonAsync(path + "/reopen", new { });
        var finalized = await DataAsync(() => client.PostJsonAsync(path + "/finalize", new { }));
        using var refused = await ImportAsync(client, holding, "h.csv", HoldingCsv);
        using var frozen = await client.PostJsonAsync(path + "/execute", new { });
        var reopened = await DataAsync(() => client.PostJsonAsync(path + "/reopen", new { }));
        var translatedOnly = await DataAsync(() => client.PostJsonAsync(path + "/execute", new { translate_only = true }));

        Assert.Equal(JsonValueKind.Null, none.ValueKind);
        Assert.Equal("consolidation_not_executed", await CodeAsync(early, HttpStatusCode.Conflict));
        Assert.False(notReady.GetProperty("ready").GetBoolean());
        Assert.Equal("validation_failed", await CodeAsync(blocked, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("node_is_external", await CodeAsync(external, HttpStatusCode.UnprocessableEntity));
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.True(package.GetProperty("is_balanced").GetBoolean());
        Assert.Equal("csv", package.GetProperty("source").GetString());
        Assert.Equal("1800.0000", package.GetProperty("total_debit").GetString());
        Assert.Equal(4, package.GetProperty("lines").GetArrayLength());
        Assert.True(nodes[0].GetProperty("has_package").GetBoolean());
        Assert.True(nodes[0].GetProperty("package_balanced").GetBoolean());
        Assert.True(ready.GetProperty("ready").GetBoolean());
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal("perimeter_not_executed", await CodeAsync(tooSoon, HttpStatusCode.Conflict));
        Assert.Equal("eliminated", run.GetProperty("perimeter").GetProperty("status").GetString());
        Assert.Equal(4, run.GetProperty("journals_count").GetInt32());
        Assert.Equal("179.2000", run.GetProperty("totals").GetProperty("goodwill").GetString());
        Assert.Equal("188.0000", run.GetProperty("totals").GetProperty("nci").GetString());
        Assert.Equal("-26.0000", run.GetProperty("totals").GetProperty("cta").GetString());
        Assert.Equal(2, translation.GetArrayLength());
        Assert.Equal(4, translation[0].GetProperty("lines").GetArrayLength());
        Assert.Equal(4, journals.GetArrayLength());
        Assert.Equal(1, minority.GetArrayLength());
        Assert.Equal(journal.GetProperty("total_debit").GetString(), journal.GetProperty("total_credit").GetString());
        Assert.Equal(journal.GetProperty("lines_count").GetInt32(), journal.GetProperty("lines").GetArrayLength());
        Assert.Equal("journal_is_automatic", await CodeAsync(automatic, HttpStatusCode.Conflict));
        Assert.Equal("perimeter_not_finalized", await CodeAsync(notFinal, HttpStatusCode.Conflict));
        Assert.Equal("finalized", finalized.GetProperty("status").GetString());
        Assert.Equal("perimeter_finalized", await CodeAsync(refused, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("perimeter_finalized", await CodeAsync(frozen, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("eliminated", reopened.GetProperty("status").GetString());
        Assert.Equal("translated", translatedOnly.GetProperty("perimeter").GetProperty("status").GetString());
        Assert.Equal(0, translatedOnly.GetProperty("journals_count").GetInt32());
    }

    /// <summary>Mappings and manual adjustments are maintained, and deletions take them along.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task MappingsAndAdjustments_AreMaintained()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("GcAdj");
        using var http = client;
        var (path, holding, subsidiary) = await SetupAsync(client, world.Parent);
        var mappingsPath = path + "/account-mappings";

        var saved = await DataAsync(() => client.PutJsonAsync(mappingsPath, new
        {
            mappings = new[] { new { node_id = (Guid?)null, source_account_code = "1000", group_account_code = "1100", ic_tag = (string?)null } },
        }));
        var listed = await DataAsync(() => client.GetAtAsync(mappingsPath));
        using var badTag = await client.PutJsonAsync(mappingsPath, new { mappings = new[] { new { source_account_code = "1", group_account_code = "1", ic_tag = "nope" } } });
        using var stranger = await client.PutJsonAsync(mappingsPath, new { mappings = new[] { new { node_id = Guid.NewGuid(), source_account_code = "1", group_account_code = "1" } } });
        using var imported = await ImportAsync(client, holding, "h.json", /*lang=json,strict*/ "[{\"account_code\":\"1000\",\"debit\":10},{\"account_code\":\"3000\",\"credit\":10}]");
        var mapped = (await imported.ReadJsonAsync()).GetProperty("data").GetProperty("lines")[0].GetProperty("group_account_code").GetString();
        using var wrongType = await ImportAsync(client, holding, "h.pdf", HoldingCsv);
        using var broken = await ImportAsync(client, holding, "h.csv", "account_code;debit\n1000;abc\n");

        var journals = path + "/journals";
        var posted = await DataAsync(() => client.PostJsonAsync(journals, Adjustment(holding, "10", "10")), HttpStatusCode.Created);
        using var unbalanced = await client.PostJsonAsync(journals, Adjustment(holding, "10", "9"));
        using var single = await client.PostJsonAsync(journals, new { description = "One", lines = new[] { new { account_code = "1000", debit = "1" } } });
        using var empty = await client.PostJsonAsync(journals, new { });
        using var removed = await client.DeleteAtAsync($"{Root}/journals/{posted.GetProperty("id").GetString()}");
        using var gone = await client.GetAtAsync($"{Root}/journals/{posted.GetProperty("id").GetString()}");
        var again = await DataAsync(() => client.PostJsonAsync(journals, Adjustment(holding, "5", "5")), HttpStatusCode.Created);

        using var deletedPackage = await client.DeleteAtAsync($"{Root}/nodes/{holding}/package");
        var after = await DataAsync(() => client.GetAtAsync($"{Root}/nodes/{holding}/package"));
        using var child = await client.DeleteAtAsync($"{Root}/nodes/{subsidiary}");
        using var parent = await client.DeleteAtAsync($"{Root}/nodes/{holding}");
        var left = await DataAsync(() => client.GetAtAsync(journals));
        using var perimeter = await client.DeleteAtAsync(path);

        Assert.Equal(1, saved.GetArrayLength());
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badTag.StatusCode);
        Assert.Equal("node_not_found", await CodeAsync(stranger, HttpStatusCode.NotFound));
        Assert.Equal("1100", mapped);
        Assert.True((await wrongType.ReadJsonAsync()).HasError("file"));
        Assert.Equal("package_number_invalid", await CodeAsync(broken, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("ADJ-2026-0001", posted.GetProperty("number").GetString());
        Assert.Equal("journal_unbalanced", await CodeAsync(unbalanced, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("journal_lines_missing", await CodeAsync(single, HttpStatusCode.UnprocessableEntity));
        Assert.True((await empty.ReadJsonAsync()).HasError("description"));
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal("journal_not_found", await CodeAsync(gone, HttpStatusCode.NotFound));
        Assert.Equal(2, again.GetProperty("lines_count").GetInt32());
        Assert.Equal(HttpStatusCode.OK, deletedPackage.StatusCode);
        Assert.Equal(JsonValueKind.Null, after.ValueKind);
        Assert.Equal(HttpStatusCode.OK, child.StatusCode);
        Assert.Equal(HttpStatusCode.OK, parent.StatusCode);
        Assert.Equal(0, left.GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, perimeter.StatusCode);
    }

    private static object Adjustment(Guid node, string debit, string credit) => new
    {
        description = "Adjustment",
        rationale = "GAAP",
        lines = new object[]
        {
            new { account_code = "1000", node_id = node, debit, credit = string.Empty },
            new { account_code = "3000", node_id = node, debit = string.Empty, credit },
        },
    };

    private static async Task<(string Path, Guid Holding, Guid Subsidiary)> SetupAsync(HttpClient client, Guid company)
    {
        var perimeter = await DataAsync(
            () => client.PostJsonAsync(Root + "/perimeters", new
            {
                code = "R-1",
                name = "Group",
                presentation_currency = "CHF",
                accounting_standard = "swiss_gaap_fer_30",
                fiscal_year = 2026,
                period_start = "2026-01-01",
                period_end = "2026-12-31",
            }),
            HttpStatusCode.Created);
        var path = Root + "/perimeters/" + perimeter.GetProperty("id").GetString();
        var holding = await DataAsync(
            () => client.PostJsonAsync(path + "/nodes", new { code = "H", name = "Holding", company_tenant_id = company, country = "CH", functional_currency = "CHF", direct_ownership_pct = 100 }),
            HttpStatusCode.Created);
        var holdingId = holding.GetProperty("id").GetGuid();
        var subsidiary = await DataAsync(
            () => client.PostJsonAsync(path + "/nodes", new
            {
                parent_node_id = holdingId,
                code = "S",
                name = "Subsidiary",
                country = "IT",
                functional_currency = "EUR",
                direct_ownership_pct = 80,
                consolidation_method = "full_100",
                acquisition_date = "2025-01-01",
                acquisition_cost = 800,
                net_equity_at_acquisition = 800,
                goodwill_policy = "amortize",
                goodwill_amortization_years = 5,
            }),
            HttpStatusCode.Created);
        _ = await DataAsync(() => client.PutJsonAsync(path + "/fx-rates", new
        {
            rates = new[]
            {
                new { currency = "EUR", rate_type = "closing", rate = 0.94m },
                new { currency = "EUR", rate_type = "average", rate = 0.95m },
                new { currency = "EUR", rate_type = "historical", rate = 0.97m },
            },
        }));
        return (path, holdingId, subsidiary.GetProperty("id").GetGuid());
    }

    private static async Task<HttpResponseMessage> ImportAsync(HttpClient client, Guid node, string fileName, string content)
    {
        using var form = new MultipartFormDataContent();
        using var file = new ByteArrayContent(Encoding.UTF8.GetBytes(content));
        file.Headers.ContentType = new MediaTypeHeaderValue("text/plain");
        form.Add(file, "file", fileName);
        return await client.PostAsync(new Uri($"{Root}/nodes/{node}/package/import", UriKind.Relative), form);
    }

    private static async Task<JsonElement> DataAsync(Func<Task<HttpResponseMessage>> send, HttpStatusCode expected = HttpStatusCode.OK)
    {
        using var response = await send();
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    private static async Task<string?> CodeAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("code").GetString();
    }
}
