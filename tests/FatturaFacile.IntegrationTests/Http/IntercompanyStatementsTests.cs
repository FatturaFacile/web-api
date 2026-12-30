// <copyright file="IntercompanyStatementsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ConsolidationRunSupport;
using static FatturaFacile.IntegrationTests.Support.IntercompanyTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP tests of the schedules, the statements, the cash flow and the consolidated packages of a run.</summary>
/// <param name="factory">The application factory.</param>
public sealed class IntercompanyStatementsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task SchedulesAndStatements_ReportTheRun_WithTheManualAdjustments()
    {
        var (http, runId, _) = await SetUpAsync("IcStatements");
        using var client = http;
        var run = $"{Root}/runs/{runId}";
        _ = await client.PostIcAsync(
            run + "/manual-adjustments",
            new
            {
                reference = "ADJ-1",
                reason = "Year end correction",
                lines = new[]
                {
                    new { account_code = "1100", account_type = "asset", debit = 10m, credit = 0m },
                    new { account_code = "3000", account_type = "equity", debit = 0m, credit = 10m },
                },
            },
            HttpStatusCode.Created);

        var shareholdings = await DataAsync(client, run + "/shareholdings");
        var nci = await DataAsync(client, run + "/nci-schedule");
        var statements = await DataAsync(client, run + "/statements?standard=oic17");
        var sheetOnly = await DataAsync(client, run + "/statements?statement=balance_sheet");
        var cashFlow = await DataAsync(client, run + "/cash-flow");
        using var badStandard = await client.GetAtAsync(run + "/statements?standard=usgaap");
        using var badStatement = await client.GetAtAsync(run + "/cash-flow?statement=notes");
        using var unknown = await client.GetAtAsync($"{Root}/runs/{Guid.NewGuid()}/statements");

        Assert.Equal(2, shareholdings.GetProperty("rows").GetArrayLength());
        Assert.Equal("0.0000", nci.GetProperty("total_nci_net_assets").GetString());
        Assert.Equal("oic17", statements.GetProperty("standard").GetString());
        Assert.Equal("true", statements.GetProperty("balance_sheet").GetProperty("totals").GetProperty("is_balanced").GetString());
        Assert.Equal("10.0000", statements.GetProperty("balance_sheet").GetProperty("sections")[0].GetProperty("total_eliminations").GetString());
        Assert.Equal("value_of_production", statements.GetProperty("income_statement").GetProperty("sections")[0].GetProperty("code").GetString());
        Assert.Equal("1210.0000", statements.GetProperty("cash_flow").GetProperty("closing_cash").GetString());
        Assert.Equal("fer30", sheetOnly.GetProperty("standard").GetString());
        Assert.Equal(JsonValueKind.Null, sheetOnly.GetProperty("income_statement").ValueKind);
        Assert.Equal("1210.0000", cashFlow.GetProperty("closing_cash").GetString());
        Assert.False(cashFlow.GetProperty("opening_available").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badStandard.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badStatement.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Packages_AreGeneratedListedReadAndDownloaded()
    {
        var (http, runId, _) = await SetUpAsync("IcPackage");
        using var client = http;
        var packages = $"{Root}/runs/{runId}/packages";

        var created = await client.PostIcAsync(packages, new { standard = "ifrs10" }, HttpStatusCode.Created);
        var id = created.GetProperty("id").GetString();
        var listed = await DataAsync(client, packages);
        var shown = await DataAsync(client, $"{Root}/packages/{id}");
        using var json = await client.GetAtAsync($"{Root}/packages/{id}/download");
        using var csv = await client.GetAtAsync($"{Root}/packages/{id}/download?format=csv");
        using var xlsx = await client.GetAtAsync($"{Root}/packages/{id}/download?format=xlsx");
        using var invalid = await client.PostAsJsonAsync(packages, new { });
        using var missing = await client.GetAtAsync($"{Root}/packages/{Guid.NewGuid()}");

        Assert.Equal(64, created.GetProperty("checksum").GetString()!.Length);
        Assert.Contains("balance_sheet", created.GetProperty("sections").EnumerateArray().Select(s => s.GetString()));
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal(JsonValueKind.Null, listed[0].GetProperty("payload").ValueKind);
        Assert.Equal("ifrs10", shown.GetProperty("payload").GetProperty("meta").GetProperty("standard").GetString());
        Assert.Equal("application/json", json.Content.Headers.ContentType!.MediaType);
        Assert.Equal("text/csv", csv.Content.Headers.ContentType!.MediaType);
        Assert.Equal(HttpStatusCode.OK, xlsx.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Access_NeedsEveryEntity_AndTheWritePermission()
    {
        var (http, runId, readerEmail) = await SetUpAsync("IcStatementsAccess");
        using var client = http;
        using var reader = await factory.CreateBearerClientAsync(readerEmail);

        using var partial = await reader.GetAtAsync($"{Root}/runs/{runId}/statements");
        using var write = await reader.PostAsJsonAsync($"{Root}/runs/{runId}/packages", new { standard = "fer30" });

        Assert.Equal(HttpStatusCode.Forbidden, partial.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
    }

    private static async Task<JsonElement> DataAsync(HttpClient client, string path)
    {
        using var response = await client.GetAtAsync(path);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private async Task<(HttpClient Client, string Run, string ReaderEmail)> SetUpAsync(string label)
    {
        var world = await factory.SeedLedgerWorldAsync(label);
        await factory.UseEuroAccountingAsync(world);
        var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var seed = await StatementsSeed.SeedAsync(client);
        var group = await client.CreateConsolidationGroupAsync("Group " + label);
        _ = await client.AddConsolidationMemberAsync(group, world.Tenant);
        await factory.GrantMembershipAsync(world.OwnerEmail, world.Foreign);
        _ = await client.AddConsolidationMemberAsync(group, world.Foreign);
        var run = await client.CreateRunAsync(group, seed.January);
        return (client, run.GetProperty("id").GetString()!, world.ReaderEmail);
    }
}
