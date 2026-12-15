// <copyright file="CreditScoresTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The credit scores of the customers and the credit limit they support.</summary>
/// <param name="factory">The API host.</param>
public sealed class CreditScoresTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/credit-management";
    private const string Scores = Root + "/scores";
    private const string Factors = Root + "/scorecard/factors";
    private const string Bands = Root + "/scorecard/bands";

    private static DateOnly Today => DateOnly.FromDateTime(DateTime.UtcNow);

    [Fact]
    public async Task Score_TakesTheManualInputs_AndKeepsItsBreakdown()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmScore");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var factorA = await SeedManualScorecardAsync(client);
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente Rating", country: "IT");
        var other = await factory.AddContactAsync(world.Tenant, "Altro Cliente", country: "IT");

        using var created = await client.PostAsJsonAsync(Scores, new { customer_id = customer, manual_inputs = new { a = 80m, b = 50m }, notes = "First review" });
        var score = (await created.ReadJsonAsync()).GetProperty("data");
        using var reweighted = await client.PutAtAsync($"{Factors}/{factorA}", new { weight = 10m });
        using var shown = await client.GetAtAsync($"{Scores}/{score.Id()}");
        using var second = await client.PostAsJsonAsync(Scores, new { customer_id = customer, manual_inputs = new { a = 90m, b = 90m } });
        using var third = await client.PostAsJsonAsync(Scores, new { customer_id = other, manual_inputs = new { a = 10m, b = 10m } });
        using var all = await client.GetAtAsync(Scores);
        using var filtered = await client.GetAtAsync($"{Scores}?customer_id={customer}");
        using var nobody = await client.GetAtAsync($"{Scores}?customer_id=nope");
        using var asReader = await reader.GetAtAsync(Scores);
        using var deniedWrite = await reader.PostAsJsonAsync(Scores, new { customer_id = customer });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal((68m, "C", "medium", "Cliente Rating", "First review"), (score.GetProperty("score").AsDecimal(), Text(score, "rating"), Text(score, "risk_level"), Text(score, "customer_name"), Text(score, "notes")));
        var lines = score.GetProperty("breakdown").EnumerateArray().ToList();
        Assert.Equal(["a", "b"], lines.Select(l => Text(l, "code")));
        Assert.Equal(("80.00", "80.00", "60.00", "4800.00"), (Text(lines[0], "raw_value"), Text(lines[0], "sub_score"), Text(lines[0], "weight"), Text(lines[0], "contribution")));
        Assert.Equal(HttpStatusCode.OK, reweighted.StatusCode);
        var kept = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("60.00", Text(kept.GetProperty("breakdown")[0], "weight"));
        Assert.Equal(90m, (await second.ReadJsonAsync()).GetProperty("data").GetProperty("score").AsDecimal());
        Assert.Equal("A", Text((await second.ReadJsonAsync()).GetProperty("data"), "rating"));
        Assert.Equal("C", Text((await third.ReadJsonAsync()).GetProperty("data"), "rating"));
        Assert.Equal(3, (await all.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        var history = (await filtered.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(2, history.Count);
        Assert.All(history, h => Assert.Equal("Cliente Rating", Text(h, "customer_name")));
        Assert.Empty((await nobody.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, asReader.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedWrite.StatusCode);
    }

    [Fact]
    public async Task Score_IsRefused_WhenTheScorecardOrTheCustomerIsIncomplete()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmScoreRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente Regole", country: "IT");

        using var noCustomer = await client.PostAsJsonAsync(Scores, new { });
        using var unknown = await client.PostAsJsonAsync(Scores, new { customer_id = Guid.NewGuid() });
        using var noFactors = await client.PostAsJsonAsync(Scores, new { customer_id = customer });
        using var factor = await client.PostAsJsonAsync(Factors, new { code = "opinion", name = "Opinion", source = "manual", weight = 10m });
        using var noInput = await client.PostAsJsonAsync(Scores, new { customer_id = customer });
        using var outOfRange = await client.PostAsJsonAsync(Scores, new { customer_id = customer, manual_inputs = new { opinion = 150m } });
        using var wrongType = await client.PostAsJsonAsync(Scores, new { customer_id = customer, manual_inputs = new { opinion = "high" }, notes = new string('n', 2001) });
        using var noBand = await client.PostAsJsonAsync(Scores, new { customer_id = customer, manual_inputs = new { opinion = 50m } });
        using var missing = await client.GetAtAsync($"{Scores}/{Guid.NewGuid()}");

        (await noCustomer.ReadJsonAsync()).AssertErrors("customer_id");
        Assert.Equal("credit_management_customer_not_found", (await unknown.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_scorecard_missing_factors", (await noFactors.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.Created, factor.StatusCode);
        var manual = await noInput.ReadJsonAsync();
        Assert.Equal("credit_management_scorecard_manual_missing", manual.RuleCode());
        Assert.True(manual.HasError("manual_inputs.opinion"));
        (await outOfRange.ReadJsonAsync()).AssertErrors("manual_inputs.opinion");
        (await wrongType.ReadJsonAsync()).AssertErrors("manual_inputs.opinion", "notes");
        Assert.Equal("credit_management_scorecard_no_band", (await noBand.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_score_not_found", (await missing.ReadJsonAsync()).RuleCode());
    }

    [Fact]
    public async Task Score_ReadsTheReceivablesOfTheCustomer()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmScoreAuto");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var defaults = await client.PostEmptyAsync(Root + "/scorecard/defaults");
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente Scaduto", country: "IT");
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-CM-1", Today.AddMonths(-14), Today.AddDays(-30), 1000m);
        _ = await factory.SeedLimitAsync(world.Tenant, customer, granted: 500m);

        using var created = await client.PostAsJsonAsync(Scores, new { customer_id = customer, manual_inputs = new { analyst_opinion = 80m } });

        Assert.Equal(HttpStatusCode.Created, defaults.StatusCode);
        var score = (await created.ReadJsonAsync()).GetProperty("data");
        var lines = score.GetProperty("breakdown").EnumerateArray().ToDictionary(l => Text(l, "code"), l => l, StringComparer.Ordinal);
        Assert.Equal(["overdue_ratio", "max_days_overdue", "limit_utilisation", "relationship_months", "analyst_opinion"], lines.Keys);
        Assert.Equal(("100.00", "0.00"), (Text(lines["overdue_ratio"], "raw_value"), Text(lines["overdue_ratio"], "sub_score")));
        Assert.True(int.Parse(Text(lines["max_days_overdue"], "raw_value"), CultureInfo.InvariantCulture) >= 29);
        Assert.NotEqual(JsonValueKind.Null, lines["limit_utilisation"].GetProperty("raw_value").ValueKind);
        Assert.True(int.Parse(Text(lines["relationship_months"], "raw_value"), CultureInfo.InvariantCulture) >= 13);
        Assert.Equal(("80.00", "80.00"), (Text(lines["analyst_opinion"], "raw_value"), Text(lines["analyst_opinion"], "sub_score")));
        var weighted = lines.Values.Sum(l => decimal.Parse(Text(l, "contribution"), CultureInfo.InvariantCulture)) / 100m;
        Assert.Equal(Math.Round(weighted, 2, MidpointRounding.AwayFromZero), score.GetProperty("score").AsDecimal());
        Assert.Contains(Text(score, "rating"), new[] { "A", "B", "C", "D", "E" });
    }

    [Fact]
    public async Task Score_WithoutALimit_IsNeutralOnTheUtilisation()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmScoreNoLimit");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var defaults = await client.PostEmptyAsync(Root + "/scorecard/defaults");
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente Nuovo", country: "IT");

        using var created = await client.PostAsJsonAsync(Scores, new { customer_id = customer, manual_inputs = new { analyst_opinion = 100m } });

        Assert.Equal(HttpStatusCode.Created, defaults.StatusCode);
        var lines = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("breakdown").EnumerateArray().ToDictionary(l => Text(l, "code"), l => l, StringComparer.Ordinal);
        Assert.Equal(JsonValueKind.Null, lines["limit_utilisation"].GetProperty("raw_value").ValueKind);
        Assert.Equal("50.00", Text(lines["limit_utilisation"], "sub_score"));
        Assert.Equal(("0.00", "100.00", "0"), (Text(lines["overdue_ratio"], "raw_value"), Text(lines["overdue_ratio"], "sub_score"), Text(lines["relationship_months"], "raw_value")));
    }

    [Fact]
    public async Task LimitProposal_IsAShareOfTheQuarterlyTurnover_CappedByTheBand()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmProposal");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        _ = await SeedManualScorecardAsync(client);
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente Fatturato", country: "IT");
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-CM-A", Today.AddMonths(-2), Today.AddMonths(-1), 12_000m);
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-CM-B", Today.AddMonths(-6), Today.AddMonths(-5), 12_000m, paid: 12_000m);
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-CM-C", Today.AddMonths(-13), Today.AddMonths(-12), 5_000m);
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "PRO-CM-D", Today.AddDays(-5), null, 7_000m, type: InvoiceTypes.Proforma);
        _ = await factory.SeedLimitAsync(world.Tenant, customer, granted: 5_000m);
        var path = $"{Root}/customers/{customer}/limit-proposal";

        using var early = await client.GetAtAsync(path);
        using var unknown = await client.GetAtAsync($"{Root}/customers/{Guid.NewGuid()}/limit-proposal");
        using var scored = await client.PostAsJsonAsync(Scores, new { customer_id = customer, manual_inputs = new { a = 80m, b = 50m } });
        using var proposal = await reader.GetAtAsync(path);
        using var bandList = await client.GetAtAsync(Bands);
        var bandId = (await bandList.ReadJsonAsync()).GetProperty("data").EnumerateArray().Single(b => string.Equals(Text(b, "code"), "C", StringComparison.Ordinal)).Id();
        using var capped = await client.PutAtAsync($"{Bands}/{bandId}", new { limit_ceiling = 2_050m });
        using var cappedProposal = await client.GetAtAsync(path);

        Assert.Equal("credit_management_score_missing", (await early.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_customer_not_found", (await unknown.ReadJsonAsync()).RuleCode());
        var score = (await scored.ReadJsonAsync()).GetProperty("data");
        var data = (await proposal.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((score.Id(), "C", 68m, "medium"), (Text(data, "score_id"), Text(data, "rating"), data.GetProperty("score").AsDecimal(), Text(data, "risk_level")));
        Assert.Equal((6_000m, 3_600m, 5_000m), (data.GetProperty("quarterly_turnover").AsDecimal(), data.GetProperty("proposed_limit").AsDecimal(), data.GetProperty("current_limit").AsDecimal()));
        Assert.Equal(HttpStatusCode.OK, capped.StatusCode);
        Assert.Equal(2_000m, (await cappedProposal.ReadJsonAsync()).GetProperty("data").GetProperty("proposed_limit").AsDecimal());
    }

    private static string Text(JsonElement row, string name) => row.GetProperty(name).GetString()!;

    private static async Task<string> SeedManualScorecardAsync(HttpClient client)
    {
        using var a = await client.PostAsJsonAsync(Factors, new { code = "a", name = "Factor A", source = "manual", weight = 60m, sort_order = 1 });
        using var b = await client.PostAsJsonAsync(Factors, new { code = "b", name = "Factor B", source = "manual", weight = 40m, sort_order = 2 });
        using var top = await client.PostAsJsonAsync(Bands, new { code = "A", name = "Top", min_score = 80m, max_score = 100m, risk_level = "low", limit_multiplier = 1.5m, limit_ceiling = 50_000m });
        using var fair = await client.PostAsJsonAsync(Bands, new { code = "C", name = "Fair", min_score = 0m, max_score = 79.99m, risk_level = "medium", limit_multiplier = 0.6m, limit_ceiling = 30_000m });
        return (await a.ReadJsonAsync()).GetProperty("data").Id();
    }
}
