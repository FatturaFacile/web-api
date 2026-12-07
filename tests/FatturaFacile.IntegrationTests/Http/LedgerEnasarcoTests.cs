// <copyright file="LedgerEnasarcoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.EnasarcoTestSupport;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerEnasarcoTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Parameters_AreSavedListedAndReplaced()
    {
        using var world = await factory.SeedVatWorldAsync("EnParams");

        using var saved = await world.Client.PutAsJsonAsync(EnasarcoParametersRoot, ParameterBody());
        var json = await saved.ReadJsonAsync();
        using var replaced = await world.Client.PutAsJsonAsync(EnasarcoParametersRoot, new { year = 2026, agent_type = "single_mandate", rate_percent = 12.5, agent_share_percent = 50, annual_ceiling = 2000, minimum_contribution = 100, source = "Second" });
        _ = await world.Client.PutAsJsonAsync(EnasarcoParametersRoot, ParameterBody(2025, "multi_mandate"));
        var list = await world.Client.ReadDataAsync(EnasarcoParametersRoot);

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal("ENASARCO parameters saved successfully", json.GetProperty("message").GetString());
        Assert.Equal((2026, "single_mandate", "10.00", "0.00", "Test circular"), (json.GetProperty("data").GetProperty("year").GetInt32(), json.GetProperty("data").GetProperty("agent_type").GetString(), json.GetProperty("data").GetProperty("rate_percent").GetString(), json.GetProperty("data").GetProperty("minimum_contribution").GetString(), json.GetProperty("data").GetProperty("source").GetString()));
        Assert.Equal(HttpStatusCode.OK, replaced.StatusCode);
        Assert.Equal([(2026, "12.50", "100.00"), (2025, "10.00", "0.00")], list.EnumerateArray().Select(p => (p.GetProperty("year").GetInt32(), p.GetProperty("rate_percent").GetString()!, p.GetProperty("minimum_contribution").GetString()!)));
    }

    [Fact]
    public async Task SaveParameter_RejectsInvalidBodiesWith422()
    {
        using var world = await factory.SeedVatWorldAsync("EnParamsInvalid");

        using var empty = await world.Client.PutAsJsonAsync(EnasarcoParametersRoot, new { });
        using var ranges = await world.Client.PutAsJsonAsync(EnasarcoParametersRoot, new { year = 1999, agent_type = "other", rate_percent = 0, agent_share_percent = 101, annual_ceiling = 0, minimum_contribution = -1, source = new string('s', 256) });
        using var high = await world.Client.PutAsJsonAsync(EnasarcoParametersRoot, new { year = 2101, agent_type = "single_mandate", rate_percent = 100.5, agent_share_percent = 0, annual_ceiling = 1, source = "x" });
        using var types = await world.Client.PutAsJsonAsync(EnasarcoParametersRoot, new { year = "x", agent_type = 1, rate_percent = "a", agent_share_percent = "b", annual_ceiling = "c", minimum_contribution = "d", source = 2 });

        Assert.All(new[] { empty, ranges, high, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["agent_share_percent", "agent_type", "annual_ceiling", "rate_percent", "source", "year"], await ErrorKeysAsync(empty));
        Assert.Equal(["agent_share_percent", "agent_type", "annual_ceiling", "minimum_contribution", "rate_percent", "source", "year"], await ErrorKeysAsync(ranges));
        Assert.Equal(["agent_share_percent", "rate_percent", "year"], await ErrorKeysAsync(high));
        Assert.Contains("year", await ErrorKeysAsync(types));
    }

    [Fact]
    public async Task Generate_BooksThePrincipalShareAndSummarisesIt()
    {
        using var world = await factory.SeedVatWorldAsync("EnGenerate");
        var agent = await factory.AddAgentAsync(world.World.Tenant, "Agent One");
        await factory.AddAgentInvoiceAsync(world.World.Tenant, agent, new DateOnly(2026, 2, 10), 600m, "AG-1");
        _ = await world.Client.PutAsJsonAsync(EnasarcoParametersRoot, ParameterBody());
        await world.ConfigurePostingAccountsAsync();

        using var response = await world.Client.PostAsJsonAsync(EnasarcoStatementsRoot, new { year = 2026, quarter = 1, agent_type = "single_mandate" });
        var json = await response.ReadJsonAsync();
        var row = Assert.Single(json.GetProperty("data").EnumerateArray());
        using var again = await world.Client.PostAsJsonAsync(EnasarcoStatementsRoot, new { year = 2026, quarter = 1, agent_type = "single_mandate", agent_types = new[] { "single_mandate" } });
        var repeated = Assert.Single((await again.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        var journal = await world.Client.ReadDataAsync(JournalsRoot + "/" + row.GetProperty("journal_entry_id").GetString());
        var list = await world.Client.ReadDataAsync(EnasarcoStatementsRoot + "?year=2026&quarter=1");
        var summary = await world.Client.ReadDataAsync(EnasarcoSummaryRoot + "?year=2026");
        var quarter = await world.Client.ReadDataAsync(EnasarcoSummaryRoot + "?year=2026&quarter=1");
        var other = await world.Client.ReadDataAsync(EnasarcoSummaryRoot + "?year=2026&quarter=2");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("ENASARCO statements generated successfully", json.GetProperty("message").GetString());
        Assert.Equal((agent.ToString(), 1, "600.00", "600.00", "30.00", "30.00", "60.00"), (row.GetProperty("contact_id").GetString(), row.GetProperty("documents").GetInt32(), row.GetProperty("commissions").GetString(), row.GetProperty("subject_base").GetString(), row.GetProperty("agent_withheld").GetString(), row.GetProperty("principal_amount").GetString(), row.GetProperty("total_due").GetString()));
        Assert.Equal(row.GetProperty("id").GetString(), repeated.GetProperty("id").GetString());
        Assert.Equal(("enasarco_principal_statement", "2026-03-31", 2), (journal.GetProperty("source_document_type").GetString(), journal.GetProperty("posting_date").GetString(), journal.GetProperty("lines").GetArrayLength()));
        Assert.Equal(row.GetProperty("id").GetString(), Assert.Single(list.EnumerateArray()).GetProperty("id").GetString());
        Assert.Equal((1, 1, "60.00", 1), (summary.GetProperty("statements").GetInt32(), summary.GetProperty("agents").GetInt32(), summary.GetProperty("totals").GetProperty("total_due").GetString(), summary.GetProperty("quarters").GetArrayLength()));
        Assert.Equal((1, 1), (quarter.GetProperty("quarter").GetInt32(), quarter.GetProperty("statements").GetInt32()));
        Assert.Equal((0, "0.00"), (other.GetProperty("statements").GetInt32(), other.GetProperty("totals").GetProperty("total_due").GetString()));
    }

    [Fact]
    public async Task Generate_RefusesWhatCannotBeGenerated()
    {
        using var world = await factory.SeedVatWorldAsync("EnGenerateRefused");
        var agent = await factory.AddAgentAsync(world.World.Tenant, "Agent Two");
        await factory.AddAgentInvoiceAsync(world.World.Tenant, agent, new DateOnly(2026, 2, 10), 600m, "AG-2");
        await factory.AddAgentInvoiceAsync(world.World.Tenant, agent, new DateOnly(2026, 5, 10), 600m, "AG-3");
        const string path = EnasarcoStatementsRoot;

        using var noParameters = await world.Client.PostAsJsonAsync(path, new { year = 2026, quarter = 1, agent_type = "single_mandate" });
        _ = await world.Client.PutAsJsonAsync(EnasarcoParametersRoot, ParameterBody());
        using var otherType = await world.Client.PostAsJsonAsync(path, new { year = 2026, quarter = 1, agent_type = "single_mandate", agent_types = new[] { "multi_mandate" } });
        using var noAccounts = await world.Client.PostAsJsonAsync(path, new { year = 2026, quarter = 1, agent_type = "single_mandate" });
        await world.ConfigurePostingAccountsAsync();
        using var noPeriod = await world.Client.PostAsJsonAsync(path, new { year = 2026, quarter = 2, agent_type = "single_mandate" });
        using var empty = await world.Client.PostAsJsonAsync(path, new { });
        using var ranges = await world.Client.PostAsJsonAsync(path, new { year = 1999, quarter = 5, agent_type = "other", agent_types = new[] { "bogus" } });
        using var types = await world.Client.PostAsJsonAsync(path, new { year = "x", quarter = "y", agent_type = 1, agent_types = "z" });

        Assert.All(new[] { noParameters, otherType, noAccounts, noPeriod, empty, ranges, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["agent_type"], await ErrorKeysAsync(noParameters));
        Assert.Equal(["agent_type"], await ErrorKeysAsync(otherType));
        Assert.Equal(["agent_type", "quarter", "year"], await ErrorKeysAsync(empty));
        Assert.Contains("year", await ErrorKeysAsync(ranges));
        Assert.Contains("year", await ErrorKeysAsync(types));
    }

    [Fact]
    public async Task ListAndSummary_RejectInvalidQueriesWith422()
    {
        using var world = await factory.SeedVatWorldAsync("EnQueries");

        using var noQuery = await world.Client.GetAtAsync(EnasarcoStatementsRoot);
        using var badNumbers = await world.Client.GetAtAsync(EnasarcoStatementsRoot + "?year=abc&quarter=x");
        using var badRange = await world.Client.GetAtAsync(EnasarcoStatementsRoot + "?year=2026&quarter=5");
        using var noYear = await world.Client.GetAtAsync(EnasarcoSummaryRoot);
        using var badSummary = await world.Client.GetAtAsync(EnasarcoSummaryRoot + "?year=2026&quarter=0");
        using var badSummaryNumbers = await world.Client.GetAtAsync(EnasarcoSummaryRoot + "?year=abc&quarter=q");

        Assert.All(new[] { noQuery, badNumbers, badRange, noYear, badSummary, badSummaryNumbers }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["quarter", "year"], await ErrorKeysAsync(noQuery));
        Assert.Equal(["quarter", "year"], await ErrorKeysAsync(badNumbers));
        Assert.Equal(["quarter"], await ErrorKeysAsync(badRange));
        Assert.Equal(["year"], await ErrorKeysAsync(noYear));
        Assert.Equal(["quarter"], await ErrorKeysAsync(badSummary));
    }

    [Fact]
    public async Task Enasarco_DataOfAnotherTenantIsInvisibleAndNotUsed()
    {
        using var world = await factory.SeedVatWorldAsync("EnIsolation");
        using var other = await factory.SeedVatWorldAsync("EnIsolationOther");
        var theirAgent = await factory.AddAgentAsync(other.World.Tenant, "Their agent");
        await factory.AddAgentInvoiceAsync(other.World.Tenant, theirAgent, new DateOnly(2026, 2, 10), 600m, "TH-1");
        _ = await other.Client.PutAsJsonAsync(EnasarcoParametersRoot, ParameterBody());
        await other.ConfigurePostingAccountsAsync();
        _ = await other.Client.PostAsJsonAsync(EnasarcoStatementsRoot, new { year = 2026, quarter = 1, agent_type = "single_mandate" });
        _ = await world.Client.PutAsJsonAsync(EnasarcoParametersRoot, ParameterBody());
        await world.ConfigurePostingAccountsAsync();

        var parameters = await world.Client.ReadDataAsync(EnasarcoParametersRoot);
        var statements = await world.Client.ReadDataAsync(EnasarcoStatementsRoot + "?year=2026&quarter=1");
        var summary = await world.Client.ReadDataAsync(EnasarcoSummaryRoot + "?year=2026");
        using var generated = await world.Client.PostAsJsonAsync(EnasarcoStatementsRoot, new { year = 2026, quarter = 1, agent_type = "single_mandate" });
        var own = (await generated.ReadJsonAsync()).GetProperty("data");
        var theirs = await other.Client.ReadDataAsync(EnasarcoStatementsRoot + "?year=2026&quarter=1");

        Assert.Equal(1, parameters.GetArrayLength());
        Assert.Equal(0, statements.GetArrayLength());
        Assert.Equal(0, summary.GetProperty("statements").GetInt32());
        Assert.Equal(JsonValueKind.Array, own.ValueKind);
        Assert.Equal(0, own.GetArrayLength());
        Assert.Equal(1, theirs.GetArrayLength());
    }

    private static async Task<List<string>> ErrorKeysAsync(HttpResponseMessage response) =>
        [.. (await response.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal)];
}
