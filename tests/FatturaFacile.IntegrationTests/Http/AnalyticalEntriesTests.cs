// <copyright file="AnalyticalEntriesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The entries of the analytical ledger: manual adjustments, allocation vectors, derivation, list filters and reversal.</summary>
/// <param name="factory">The API host.</param>
public sealed class AnalyticalEntriesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/analytical/entries";
    private const string Centers = "/api/v1/analytical/centers";
    private const string Rules = "/api/v1/analytical/derivation-rules";

    [Fact]
    public async Task Entry_IsPostedShownListedAndReversed()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnEntry");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var cost = await Center(client, AnalyticalCentersTests.Body("CC"));
        var profit = await Center(client, AnalyticalCentersTests.Body("PC", type: "PROFIT_CENTER", category: "PROFIT"));
        var defaults = await Center(client, new { code = "CCD", name = "With defaults", center_type = "COST_CENTER", category = "STRUCTURAL", default_profit_center_id = profit, default_cost_element_type = "FIXED_DIRECT" });

        using var posted = await client.PostAsJsonAsync(Root, new
        {
            posting_date = "2027-03-15",
            description = "Adjustment",
            currency = "CHF",
            gl_journal_entry_id = Guid.NewGuid(),
            invoice_id = Guid.NewGuid(),
            lines = new object[]
            {
                new { amount = 100.5, cost_element_type = "VARIABLE_DIRECT", cost_center_id = cost, description = "First" },
                new { amount = -60, cost_center_id = defaults },
            },
        });
        var entry = (await posted.ReadJsonAsync()).GetProperty("data");
        var path = $"{Root}/{entry.Id()}";
        using var shown = await reader.GetAtAsync(path);
        using var listed = await reader.GetAtAsync(Root);
        using var byPeriod = await reader.GetAtAsync($"{Root}?period_key=2027-03&entry_type=MANUAL_ADJUSTMENT&source_type=manual");
        using var byCenter = await reader.GetAtAsync($"{Root}?cost_center_id={cost}");
        using var byProfit = await reader.GetAtAsync($"{Root}?profit_center_id={profit}");
        using var byOther = await reader.GetAtAsync($"{Root}?period_key=2027-04");
        using var byBadId = await reader.GetAtAsync($"{Root}?cost_center_id=nope");
        using var byIds = await reader.GetAtAsync($"{Root}?source_id={Guid.NewGuid()}&apportionment_run_id={Guid.NewGuid()}&gl_journal_entry_id={Guid.NewGuid()}&invoice_id={Guid.NewGuid()}&project_id={Guid.NewGuid()}&product_line_id={Guid.NewGuid()}");
        using var values = await reader.GetAtAsync($"{Root}?grid_values=entry_type");
        using var missing = await reader.GetAtAsync($"{Root}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Created, posted.StatusCode);
        Assert.Equal(("MANUAL_ADJUSTMENT", "2027-03", "CHF", "manual", "Adjustment", false), (Text(entry, "entry_type"), Text(entry, "period_key"), Text(entry, "currency"), Text(entry, "source_type"), Text(entry, "description"), entry.GetProperty("is_reversed").GetBoolean()));
        var lines = entry.GetProperty("lines").EnumerateArray().ToList();
        Assert.Equal(2, lines.Count);
        Assert.Equal((1, 100.5m, "VARIABLE_DIRECT", "MANUAL", "First", cost), (lines[0].GetProperty("line_number").GetInt32(), lines[0].GetProperty("amount").GetDecimal(), Text(lines[0], "cost_element_type"), Text(lines[0], "derivation_source"), Text(lines[0], "description"), Text(lines[0], "cost_center_id")));
        Assert.Equal((2, -60m, "FIXED_DIRECT", "MASTER_DEFAULT", profit), (lines[1].GetProperty("line_number").GetInt32(), lines[1].GetProperty("amount").GetDecimal(), Text(lines[1], "cost_element_type"), Text(lines[1], "derivation_source"), Text(lines[1], "profit_center_id")));
        Assert.Equal("MASTER_DEFAULT", lines[1].GetProperty("derivation_meta").GetProperty("provenance").GetProperty("profit_center_id").GetString());
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(2, (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("lines").GetArrayLength());
        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await byPeriod.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await byCenter.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await byProfit.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await byOther.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await byBadId.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await byIds.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        using var inUse = await client.DeleteAtAsync($"{Centers}/{cost}");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, inUse.StatusCode);
        Assert.Equal("analytical_center_in_use", (await inUse.ReadJsonAsync()).RuleCode());

        using var reversed = await client.PostAsJsonAsync($"{path}/reverse", new { reason = "Posted twice" });
        var reversal = (await reversed.ReadJsonAsync()).GetProperty("data");
        using var original = await reader.GetAtAsync(path);
        using var again = await client.PostAsJsonAsync($"{path}/reverse", new { });
        using var reverseTheReversal = await client.PostAsJsonAsync($"{Root}/{reversal.Id()}/reverse", new { });
        using var unknown = await client.PostAsJsonAsync($"{Root}/{Guid.NewGuid()}/reverse", new { });

        Assert.Equal(HttpStatusCode.Created, reversed.StatusCode);
        Assert.Equal(("REVERSAL", "Posted twice"), (Text(reversal, "entry_type"), Text(reversal, "description")));
        Assert.Equal([-100.5m, 60m], reversal.GetProperty("lines").EnumerateArray().Select(l => l.GetProperty("amount").GetDecimal()));
        var after = (await original.ReadJsonAsync()).GetProperty("data");
        Assert.True(after.GetProperty("is_reversed").GetBoolean());
        Assert.Equal(reversal.Id(), Text(after, "reversed_by_entry_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal("analytical_entry_already_reversed", (await again.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reverseTheReversal.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Reversal_WithoutABody_UsesTheDefaultDescription()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnEntryRev");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var cost = await Center(client, AnalyticalCentersTests.Body("CC"));
        var id = await Post(client, new { posting_date = "2027-05-02", lines = new object[] { new { amount = 10, cost_element_type = "REVENUE", cost_center_id = cost } } });

        using var empty = new ByteArrayContent([]);
        using var reversed = await client.PostAsync($"{Root}/{id}/reverse", empty);
        using var tooLong = await client.PostAsJsonAsync($"{Root}/{id}/reverse", new { reason = new string('r', 256) });
        using var wrongType = await client.PostAsJsonAsync($"{Root}/{id}/reverse", new { reason = 5 });

        Assert.Equal(HttpStatusCode.Created, reversed.StatusCode);
        Assert.Equal("Reversal of " + id, Text((await reversed.ReadJsonAsync()).GetProperty("data"), "description"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        (await tooLong.ReadJsonAsync()).AssertErrors("reason");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        (await wrongType.ReadJsonAsync()).AssertErrors("reason");
    }

    [Fact]
    public async Task Vectors_SplitALineByPercentageOrByAmount()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnEntryVec");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var a = await Center(client, AnalyticalCentersTests.Body("A"));
        var b = await Center(client, AnalyticalCentersTests.Body("B"));
        var c = await Center(client, AnalyticalCentersTests.Body("C"));
        var profit = await Center(client, AnalyticalCentersTests.Body("P", type: "PROFIT_CENTER", category: "PROFIT"));

        using var byPercentage = await client.PostAsJsonAsync(Root, new
        {
            posting_date = "2027-03-31",
            lines = new object[]
            {
                new
                {
                    amount = 100,
                    cost_element_type = "FIXED_DIRECT",
                    vectors = new object[]
                    {
                        new { cost_center_id = a, percentage = 33.3333 },
                        new { cost_center_id = b, percentage = 33.3333 },
                        new { cost_center_id = c, percentage = 33.3334, cost_element_type = "VARIABLE_DIRECT" },
                    },
                },
            },
        });
        using var byAmount = await client.PostAsJsonAsync(Root, new
        {
            posting_date = "2027-03-31",
            lines = new object[]
            {
                new
                {
                    amount = -100,
                    cost_element_type = "FIXED_DIRECT",
                    cost_center_id = a,
                    vectors = new object[]
                    {
                        new { amount = -40 },
                        new { cost_center_id = (Guid?)null, profit_center_id = profit, amount = -60 },
                    },
                },
            },
        });
        var percentageLines = (await byPercentage.ReadJsonAsync()).GetProperty("data").GetProperty("lines").EnumerateArray().ToList();
        var amountLines = (await byAmount.ReadJsonAsync()).GetProperty("data").GetProperty("lines").EnumerateArray().ToList();

        Assert.Equal(HttpStatusCode.Created, byPercentage.StatusCode);
        Assert.Equal([33.33m, 33.33m, 33.34m], percentageLines.Select(l => l.GetProperty("amount").GetDecimal()));
        Assert.Equal([33.3333m, 33.3333m, 33.3334m], percentageLines.Select(l => l.GetProperty("split_percentage").GetDecimal()));
        Assert.Equal(["FIXED_DIRECT", "FIXED_DIRECT", "VARIABLE_DIRECT"], percentageLines.Select(l => Text(l, "cost_element_type")));
        Assert.Equal(HttpStatusCode.Created, byAmount.StatusCode);
        Assert.Equal([-40m, -60m], amountLines.Select(l => l.GetProperty("amount").GetDecimal()));
        Assert.Equal([40m, 60m], amountLines.Select(l => l.GetProperty("split_percentage").GetDecimal()));
        Assert.Equal(a, Text(amountLines[0], "cost_center_id"));
        Assert.Equal(JsonValueKind.Null, amountLines[1].GetProperty("cost_center_id").ValueKind);
        Assert.Equal(profit, Text(amountLines[1], "profit_center_id"));
    }

    [Fact]
    public async Task Entry_IsRefused_WhenTheBusinessRulesBreak()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnEntryRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var a = await Center(client, AnalyticalCentersTests.Body("A"));
        var b = await Center(client, AnalyticalCentersTests.Body("B"));
        var old = await Center(client, new { code = "OLD", name = "Old", center_type = "COST_CENTER", category = "STRUCTURAL", valid_to = "2026-12-31" });
        var later = await Center(client, new { code = "LATER", name = "Later", center_type = "COST_CENTER", category = "STRUCTURAL", valid_from = "2028-01-01" });
        var vanished = await Center(client, AnalyticalCentersTests.Body("GONE"));
        var account = Guid.NewGuid();
        using var rule = await client.PostAsJsonAsync(Rules, new { name = "Gone", priority = 1, account_id = account, cost_center_id = vanished, cost_element_type = "FIXED_DIRECT" });
        using var removed = await client.DeleteAtAsync($"{Centers}/{vanished}");

        using var mixed = await Raw(client, new { amount = 10, cost_element_type = "FIXED_DIRECT", vectors = new object[] { new { cost_center_id = a, percentage = 50 }, new { cost_center_id = b, amount = 5 } } });
        using var neither = await Raw(client, new { amount = 10, cost_element_type = "FIXED_DIRECT", vectors = new object[] { new { cost_center_id = a } } });
        using var amountSum = await Raw(client, new { amount = 10, cost_element_type = "FIXED_DIRECT", vectors = new object[] { new { cost_center_id = a, amount = 4 }, new { cost_center_id = b, amount = 5 } } });
        using var percentageSum = await Raw(client, new { amount = 10, cost_element_type = "FIXED_DIRECT", vectors = new object[] { new { cost_center_id = a, percentage = 50 }, new { cost_center_id = b, percentage = 40 } } });
        using var noTarget = await Raw(client, new { amount = 10, cost_element_type = "FIXED_DIRECT" });
        using var noElement = await Raw(client, new { amount = 10, cost_center_id = a });
        using var inactive = await Raw(client, new { amount = 10, cost_element_type = "FIXED_DIRECT", cost_center_id = old });
        using var notYetValid = await Raw(client, new { amount = 10, cost_element_type = "FIXED_DIRECT", cost_center_id = later });
        using var deletedCenter = await Raw(client, new { amount = 10, account_id = account });

        Assert.Equal(HttpStatusCode.Created, rule.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        await AssertRule(mixed, "analytical_vector_mixed_modes");
        await AssertRule(neither, "analytical_vector_value_required");
        await AssertRule(amountSum, "analytical_vector_amount_sum");
        await AssertRule(percentageSum, "analytical_vector_percentage_sum");
        await AssertRule(noTarget, "analytical_line_target_required");
        await AssertRule(noElement, "analytical_line_cost_element_required");
        await AssertRule(inactive, "analytical_posting_center_inactive");
        await AssertRule(notYetValid, "analytical_posting_center_inactive");
        await AssertRule(deletedCenter, "analytical_posting_center_missing");
    }

    [Fact]
    public async Task Entry_TakesItsDimensionsFromTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnEntryDerive");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var cost = await Center(client, AnalyticalCentersTests.Body("RC"));
        var profit = await Center(client, AnalyticalCentersTests.Body("RP", type: "PROFIT_CENTER", category: "PROFIT"));
        var account = Guid.NewGuid();
        using var rule = await client.PostAsJsonAsync(Rules, new { name = "By account", priority = 5, account_id = account, cost_center_id = cost, profit_center_id = profit, cost_element_type = "INDIRECT_AUXILIARY" });
        var ruleId = (await rule.ReadJsonAsync()).GetProperty("data").Id();

        using var posted = await Raw(client, new { amount = 25.25, account_id = account });
        var line = (await posted.ReadJsonAsync()).GetProperty("data").GetProperty("lines")[0];

        Assert.Equal(HttpStatusCode.Created, posted.StatusCode);
        Assert.Equal((cost, profit, "INDIRECT_AUXILIARY", "RULE", 25.25m), (Text(line, "cost_center_id"), Text(line, "profit_center_id"), Text(line, "cost_element_type"), Text(line, "derivation_source"), line.GetProperty("amount").GetDecimal()));
        var meta = line.GetProperty("derivation_meta");
        Assert.Equal("RULE", meta.GetProperty("provenance").GetProperty("cost_center_id").GetString());
        Assert.Equal([ruleId], meta.GetProperty("rule_ids").EnumerateArray().Select(i => i.GetString()));
    }

    [Fact]
    public async Task Entry_IsRefused_WhenTheFormIsWrong()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnEntryForm");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var a = await Center(client, AnalyticalCentersTests.Body("A"));
        var unknown = Guid.NewGuid();

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var noLines = await client.PostAsJsonAsync(Root, new { posting_date = "2027-03-01", lines = Array.Empty<object>() });
        using var wrongTypes = await client.PostAsJsonAsync(Root, new { posting_date = "01/03/2027", description = 5, lines = new object[] { new { amount = "abc", cost_center_id = "nope", vectors = "none" } } });
        using var notArray = await client.PostAsJsonAsync(Root, new { posting_date = "2027-03-01", lines = new { amount = 1 } });
        using var invalid = await client.PostAsJsonAsync(Root, new
        {
            posting_date = "2027-03-01",
            description = new string('d', 256),
            currency = "EU",
            lines = new object[]
            {
                new { cost_element_type = "MISC", description = new string('x', 256), cost_center_id = unknown, profit_center_id = unknown, vectors = Array.Empty<object>() },
                new
                {
                    amount = 5,
                    vectors = new object[]
                    {
                        new { cost_center_id = unknown, profit_center_id = unknown, cost_element_type = "MISC", percentage = 0 },
                        new { cost_center_id = a, percentage = 101 },
                    },
                },
            },
        });
        using var unknownVectorCenter = await client.PostAsJsonAsync(Root, new { posting_date = "2027-03-01", lines = new object[] { new { amount = 1, cost_element_type = "FIXED_DIRECT", cost_center_id = a, vectors = new object[] { new { cost_center_id = unknown, amount = 1 } } } } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("posting_date", "lines");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noLines.StatusCode);
        (await noLines.ReadJsonAsync()).AssertErrors("lines");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        (await wrongTypes.ReadJsonAsync()).AssertErrors("posting_date", "description", "lines.0.amount", "lines.0.cost_center_id", "lines.0.vectors");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notArray.StatusCode);
        (await notArray.ReadJsonAsync()).AssertErrors("lines");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("description", "currency", "lines.0.amount", "lines.0.cost_element_type", "lines.0.description", "lines.0.cost_center_id", "lines.0.profit_center_id", "lines.0.vectors", "lines.1.vectors.0.cost_center_id", "lines.1.vectors.0.profit_center_id", "lines.1.vectors.0.cost_element_type", "lines.1.vectors.0.percentage", "lines.1.vectors.1.percentage");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownVectorCenter.StatusCode);
        (await unknownVectorCenter.ReadJsonAsync()).AssertErrors("lines.0.vectors.0.cost_center_id");
    }

    [Fact]
    public async Task Entries_AreProtectedByModuleAccessAndTenant()
    {
        var world = await factory.SeedPurchasesWorldAsync("AnEntryAcl");
        var other = await factory.SeedPurchasesWorldAsync("AnEntryAclOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var cost = await Center(client, AnalyticalCentersTests.Body("ACL"));
        var id = await Post(client, new { posting_date = "2027-06-01", lines = new object[] { new { amount = 1, cost_element_type = "REVENUE", cost_center_id = cost } } });

        using var readerPosts = await reader.PostAsJsonAsync(Root, new { posting_date = "2027-06-01", lines = new object[] { new { amount = 1, cost_element_type = "REVENUE", cost_center_id = cost } } });
        using var readerReverses = await reader.PostAsJsonAsync($"{Root}/{id}/reverse", new { });
        using var memberReads = await member.GetAtAsync(Root);
        using var strangerList = await stranger.GetAtAsync(Root);
        using var strangerShow = await stranger.GetAtAsync($"{Root}/{id}");
        using var strangerReverse = await stranger.PostAsJsonAsync($"{Root}/{id}/reverse", new { });
        using var foreignCenter = await stranger.PostAsJsonAsync(Root, new { posting_date = "2027-06-01", lines = new object[] { new { amount = 1, cost_element_type = "REVENUE", cost_center_id = cost } } });

        Assert.Equal(HttpStatusCode.Forbidden, readerPosts.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerReverses.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberReads.StatusCode);
        Assert.Empty((await strangerList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.NotFound, strangerShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, strangerReverse.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignCenter.StatusCode);
        (await foreignCenter.ReadJsonAsync()).AssertErrors("lines.0.cost_center_id");
    }

    private static async Task AssertRule(HttpResponseMessage response, string code)
    {
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(code, (await response.ReadJsonAsync()).RuleCode());
    }

    private static Task<HttpResponseMessage> Raw(HttpClient client, object line) =>
        client.PostAsJsonAsync(Root, new { posting_date = "2027-03-15", lines = new[] { line } });

    private static async Task<string> Center(HttpClient client, object body)
    {
        using var response = await client.PostAsJsonAsync(Centers, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static async Task<string> Post(HttpClient client, object body)
    {
        using var response = await client.PostAsJsonAsync(Root, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static string Text(JsonElement row, string name) => row.GetProperty(name).GetString()!;
}
