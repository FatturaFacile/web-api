// <copyright file="AnalyticalDerivationTestTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The derivation preview of the analytical accounting: what the rules would give to a posting line.</summary>
/// <param name="factory">The API host.</param>
public sealed class AnalyticalDerivationTestTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/analytical/derivation-rules";
    private const string Test = Root + "/test";
    private const string Centers = "/api/v1/analytical/centers";

    [Fact]
    public async Task Preview_ResolvesManualRuleAndMasterDefaultDimensions()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnDerive");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var fallbackProfit = await Center(client, AnalyticalCentersTests.Body("FP", type: "PROFIT_CENTER", category: "PROFIT"));
        var rulesProfit = await Center(client, AnalyticalCentersTests.Body("RP", type: "PROFIT_CENTER", category: "PROFIT"));
        var cost = await Center(client, new { code = "CC", name = "CC", center_type = "COST_CENTER", category = "STRUCTURAL", default_profit_center_id = fallbackProfit, default_cost_element_type = "NON_OPERATING" });
        var account = Guid.NewGuid();
        var project = await client.CreateProjectAsync(world, "AN-DER-P1");
        var other = await client.CreateProjectAsync(world, "AN-DER-P2");
        var first = await Rule(client, new { name = "First", priority = 10, account_id = account, cost_center_id = cost, cost_element_type = "FIXED_DIRECT" });
        var second = await Rule(client, new { name = "Second", priority = 20, account_id = account, counterparty_type = "supplier", profit_center_id = rulesProfit, project_id = project });
        _ = await Rule(client, new { name = "Old", priority = 1, account_id = account, project_id = other, valid_to = "2026-12-31" });
        _ = await Rule(client, new { name = "Off", priority = 2, account_id = account, project_id = other, is_active = false });

        using var viaRule = await client.PostAsJsonAsync(Test, new { account_id = account, date = "2027-03-01" });
        using var manual = await client.PostAsJsonAsync(Test, new { account_id = account, date = "2027-03-01", @explicit = new { cost_element_type = "VARIABLE_DIRECT" } });
        using var specific = await client.PostAsJsonAsync(Test, new { account_id = account, counterparty_type = "supplier", date = "2027-03-01" });
        using var older = await client.PostAsJsonAsync(Test, new { account_id = account, date = "2026-06-01" });
        using var nothing = await client.PostAsJsonAsync(Test, new { });
        using var onlyCenter = await client.PostAsJsonAsync(Test, new { @explicit = new { cost_center_id = cost } });

        var rule = (await viaRule.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, viaRule.StatusCode);
        Assert.Equal((cost, fallbackProfit, "FIXED_DIRECT", "RULE"), (Dim(rule, "cost_center_id"), Dim(rule, "profit_center_id"), Dim(rule, "cost_element_type"), Text(rule, "source")));
        Assert.Equal("MASTER_DEFAULT", rule.GetProperty("provenance").GetProperty("profit_center_id").GetString());
        Assert.Equal([first], rule.GetProperty("rule_ids").EnumerateArray().Select(i => i.GetString()));

        var chosen = (await manual.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("VARIABLE_DIRECT", "MANUAL", cost), (Dim(chosen, "cost_element_type"), Text(chosen, "source"), Dim(chosen, "cost_center_id")));
        Assert.Equal("MANUAL", chosen.GetProperty("provenance").GetProperty("cost_element_type").GetString());

        var both = (await specific.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((cost, rulesProfit, project.ToString()), (Dim(both, "cost_center_id"), Dim(both, "profit_center_id"), Dim(both, "project_id")));
        Assert.Equal([first, second], both.GetProperty("rule_ids").EnumerateArray().Select(i => i.GetString()));

        var old = (await older.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(cost, Dim(old, "cost_center_id"));
        Assert.NotEqual(JsonValueKind.Null, old.GetProperty("dimensions").GetProperty("project_id").ValueKind);
        Assert.Equal(2, old.GetProperty("rule_ids").GetArrayLength());

        var empty = (await nothing.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("MANUAL", Text(empty, "source"));
        Assert.Empty(empty.GetProperty("rule_ids").EnumerateArray());
        Assert.Equal(JsonValueKind.Null, empty.GetProperty("dimensions").GetProperty("cost_center_id").ValueKind);

        var defaults = (await onlyCenter.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((fallbackProfit, "NON_OPERATING", "MANUAL"), (Dim(defaults, "profit_center_id"), Dim(defaults, "cost_element_type"), Text(defaults, "source")));
    }

    [Fact]
    public async Task Preview_IsRefused_WhenTheFormIsWrongOrAccessIsMissing()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnDeriveForm");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var invalid = await client.PostAsJsonAsync(Test, new { journal_type = new string('j', 41), counterparty_type = new string('c', 21), @explicit = new { cost_element_type = "MISC" } });
        using var wrongTypes = await client.PostAsJsonAsync(Test, new { date = "01/01/2027", account_id = "nope", journal_type = 5, @explicit = new { project_id = "nope" } });
        using var notObject = await client.PostAsJsonAsync(Test, new { @explicit = "none" });
        using var readerTests = await reader.PostAsJsonAsync(Test, new { });
        using var memberTests = await member.PostAsJsonAsync(Test, new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("journal_type", "counterparty_type", "explicit.cost_element_type");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        (await wrongTypes.ReadJsonAsync()).AssertErrors("date", "account_id", "journal_type", "explicit.project_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notObject.StatusCode);
        (await notObject.ReadJsonAsync()).AssertErrors("explicit");
        Assert.Equal(HttpStatusCode.Forbidden, readerTests.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberTests.StatusCode);
    }

    private static async Task<string> Center(HttpClient client, object body)
    {
        using var response = await client.PostAsJsonAsync(Centers, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static async Task<string> Rule(HttpClient client, object body)
    {
        using var response = await client.PostAsJsonAsync(Root, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static string Dim(JsonElement data, string name) => data.GetProperty("dimensions").GetProperty(name).GetString()!;

    private static string Text(JsonElement row, string name) => row.GetProperty(name).GetString()!;
}
