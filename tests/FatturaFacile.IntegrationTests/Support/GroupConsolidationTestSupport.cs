// <copyright file="GroupConsolidationTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Helpers of the group consolidation HTTP tests.</summary>
internal static class GroupConsolidationTestSupport
{
    /// <summary>The route of the module.</summary>
    public const string Root = "/api/v1/group-consolidation";

    /// <summary>The columns of a package.</summary>
    public const string Header = "account_code;account_name;nature;debit;credit;counterparty;ic_tag;opening_balance\n";

    /// <summary>The package of the holding.</summary>
    public const string HoldingCsv = Header + "1000;Cash;asset;906;0;;;700\n1100;Receivable;asset;94;0;S;ic_receivable;\n1600;Investment;asset;800;0;;;800\n3000;Capital;equity;0;1800;;;-1500\n";

    /// <summary>The package of the subsidiary.</summary>
    public const string SubsidiaryCsv = Header + "1000;Cash;asset;1100;0;;;900\n2100;Payable;liability;0;100;H;ic_payable;\n3000;Capital;equity;0;800;;;-900\n4000;Sales;revenue;0;200;;;\n";

    /// <summary>Creates a perimeter with a Swiss holding and an 80% Italian subsidiary, and its rates.</summary>
    /// <param name="client">The client.</param>
    /// <param name="holding">The company of the holding.</param>
    /// <param name="subsidiary">The company of the subsidiary, if any.</param>
    /// <param name="withRates">Whether the rates are saved.</param>
    /// <returns>The path of the perimeter and the nodes.</returns>
    public static async Task<(string Path, Guid Holding, Guid Subsidiary)> CreatePerimeterAsync(HttpClient client, Guid holding, Guid? subsidiary = null, bool withRates = true)
    {
        var perimeter = await DataAsync(
            () => client.PostJsonAsync(Root + "/perimeters", new
            {
                code = "=R 1",
                name = "Group",
                presentation_currency = "CHF",
                accounting_standard = "swiss_gaap_fer_30",
                fiscal_year = 2026,
                period_start = "2026-01-01",
                period_end = "2026-12-31",
            }),
            HttpStatusCode.Created);
        var path = Root + "/perimeters/" + perimeter.GetProperty("id").GetString();
        var parent = await DataAsync(
            () => client.PostJsonAsync(path + "/nodes", new { code = "H", name = "Holding", company_tenant_id = holding, country = "CH", functional_currency = "CHF", direct_ownership_pct = 100 }),
            HttpStatusCode.Created);
        var parentId = parent.GetProperty("id").GetGuid();
        var child = await DataAsync(
            () => client.PostJsonAsync(path + "/nodes", new
            {
                parent_node_id = parentId,
                code = "S",
                name = "Subsidiary",
                company_tenant_id = subsidiary,
                country = "IT",
                functional_currency = "EUR",
                direct_ownership_pct = 80,
                consolidation_method = "full_100",
                acquisition_date = "2025-01-01",
                acquisition_cost = 800,
                net_equity_at_acquisition = 800,
                goodwill_policy = "amortize",
                goodwill_amortization_years = 5,
                tax_rate_pct = 25,
            }),
            HttpStatusCode.Created);
        if (withRates)
        {
            await SaveRatesAsync(client, path);
        }

        return (path, parentId, child.GetProperty("id").GetGuid());
    }

    /// <summary>Saves the euro rates.</summary>
    /// <param name="client">The client.</param>
    /// <param name="path">The perimeter.</param>
    /// <returns>A task.</returns>
    public static async Task SaveRatesAsync(HttpClient client, string path) =>
        _ = await DataAsync(() => client.PutJsonAsync(path + "/fx-rates", new
        {
            rates = new[]
            {
                new { currency = "EUR", rate_type = "closing", rate = 0.94m },
                new { currency = "EUR", rate_type = "average", rate = 0.95m },
                new { currency = "EUR", rate_type = "historical", rate = 0.97m },
            },
        }));

    /// <summary>Imports both packages.</summary>
    /// <param name="client">The client.</param>
    /// <param name="holding">The holding.</param>
    /// <param name="subsidiary">The subsidiary.</param>
    /// <returns>A task.</returns>
    public static async Task ImportAsync(HttpClient client, Guid holding, Guid subsidiary)
    {
        await ImportAsync(client, holding, HoldingCsv);
        await ImportAsync(client, subsidiary, SubsidiaryCsv);
    }

    /// <summary>Sends a request and reads the data of its answer.</summary>
    /// <param name="send">The request.</param>
    /// <param name="expected">The expected status.</param>
    /// <returns>The data.</returns>
    public static async Task<JsonElement> DataAsync(Func<Task<HttpResponseMessage>> send, HttpStatusCode expected = HttpStatusCode.OK)
    {
        using var response = await send();
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    /// <summary>Sends a request that must fail and reads its error code.</summary>
    /// <param name="send">The request.</param>
    /// <param name="expected">The expected status.</param>
    /// <returns>The code.</returns>
    public static async Task<string?> CodeAsync(Func<Task<HttpResponseMessage>> send, HttpStatusCode expected = HttpStatusCode.UnprocessableEntity)
    {
        using var response = await send();
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("code").GetString();
    }

    private static async Task ImportAsync(HttpClient client, Guid node, string content)
    {
        using var form = new MultipartFormDataContent();
        using var file = new ByteArrayContent(Encoding.UTF8.GetBytes(content));
        file.Headers.ContentType = new MediaTypeHeaderValue("text/plain");
        form.Add(file, "file", "package.csv");
        using var response = await client.PostAsync(new Uri($"{Root}/nodes/{node}/package/import", UriKind.Relative), form);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }
}
