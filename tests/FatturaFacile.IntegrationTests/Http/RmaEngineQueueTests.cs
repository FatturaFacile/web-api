// <copyright file="RmaEngineQueueTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ReturnsTestSupport;
using static FatturaFacile.IntegrationTests.Support.RmaEngineSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The queue of returns of the RMA engine, its KPI strip, the scanner and the list of carriers.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class RmaEngineQueueTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Queue_IsFilteredSortedAndSummarised()
    {
        var world = await factory.SeedReturnsWorldAsync("EngQueue");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var first = await client.RequestEngineRmaAsync(world, await client.SellAsync(world, 3));
        var second = await client.RequestEngineRmaAsync(world, await client.SellAsync(world, 3), channel: "ecommerce");
        var third = await client.RequestEngineRmaAsync(world, await client.SellAsync(world, 3));
        var fourth = await client.RequestEngineRmaAsync(world, await client.SellAsync(world, 3));
        var travelling = await client.DoEngineAsync(first.Id(), "approve", new { carrier_code = "swiss_post" });
        _ = await client.DoEngineAsync(third.Id(), "approve", new { rejection_reason = "No" });
        _ = await client.DoEngineAsync(fourth.Id(), "approve", new { generate_label = false });
        await factory.AgeEngineRmaAsync(first.Id(), 10);
        await factory.AgeEngineRmaAsync(second.Id(), 7);
        await factory.AgeEngineRmaAsync(fourth.Id(), 2, settledRefund: 40m);
        var tracking = travelling.GetProperty("tracking_number").GetString()!;

        async Task<JsonElement> ListAsync(string query)
        {
            using var response = await client.GetAtAsync(EngineRmas + query);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            return (await response.ReadJsonAsync()).Clone();
        }

        async Task<int> TotalAsync(string query) => (await ListAsync(query)).GetProperty("meta").GetProperty("total").GetInt32();

        var queries = new[]
        {
            string.Empty,
            "?status=requested",
            "?status=approved,in_transit",
            "?status=requested,rejected",
            "?stage=pending_approval",
            "?stage=in_transit",
            "?stage=ready_for_settlement",
            "?channel=ecommerce",
            "?carrier_code=swiss_post",
            $"?customer_id={world.Customer}",
            $"?customer_id={world.OtherCustomer}",
            "?search=acme",
            "?search=00002",
            $"?search={tracking}",
            "?search=zzz",
            "?aging_days=5",
            "?aging_days=8",
            $"?from={Day(Today.AddDays(-3))}",
            $"?to={Day(Today.AddDays(-8))}",
            $"?from={Day(Today)}&to={Day(Today)}",
            "?fiscal_country=CH",
            "?fiscal_country=IT",
            $"?legal_entity_id={Guid.NewGuid()}",
        };
        var totals = new List<int>();
        foreach (var query in queries)
        {
            totals.Add(await TotalAsync(query));
        }

        // A return follows the jurisdiction of the invoice it refers to, and the invoices sold here are Italian
        Assert.Equal([4, 1, 1, 2, 1, 1, 0, 1, 1, 4, 0, 4, 1, 1, 0, 2, 1, 2, 1, 1, 0, 4, 0], totals);

        var oldest = await ListAsync("?sort=aging");
        var byNumber = await ListAsync("?sort_by=rma_number&sort_dir=asc");
        var page = await ListAsync("?per_page=2&sort_by=rma_number&sort_dir=asc");
        Assert.Equal([EngineNumber(1), EngineNumber(2), EngineNumber(4), EngineNumber(3)], [.. oldest.GetProperty("data").EnumerateArray().Select(r => r.GetProperty("rma_number").GetString()!)]);
        Assert.Equal([EngineNumber(1), EngineNumber(2), EngineNumber(3), EngineNumber(4)], [.. byNumber.GetProperty("data").EnumerateArray().Select(r => r.GetProperty("rma_number").GetString()!)]);
        Assert.Equal((2, 4), (page.GetProperty("data").GetArrayLength(), page.GetProperty("meta").GetProperty("total").GetInt32()));
        Assert.Equal(1, byNumber.GetProperty("data")[0].GetProperty("lines").GetArrayLength());
        Assert.Equal(("Acme Returns", JsonValueKind.Null), (byNumber.GetProperty("data")[0].GetProperty("customer_name").GetString(), byNumber.GetProperty("data")[0].GetProperty("history").ValueKind));

        using var invalid = await client.GetAtAsync(EngineRmas + "?status=bogus&stage=x&channel=x&carrier_code=ups&aging_days=-1&legal_entity_id=x&fiscal_country=XX&customer_id=x&from=1&to=2&sort_by=nope");
        using var tooLong = await client.GetAtAsync(EngineRmas + "?search=" + new string('s', 101));
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "aging_days,carrier_code,channel,customer_id,fiscal_country,from,legal_entity_id,stage,status,to"), (invalid.StatusCode, string.Join(',', await invalid.ErrorKeysAsync())));
        Assert.Equal(["search"], await tooLong.ErrorKeysAsync());

        var summary = await SummaryAsync(client, string.Empty);
        var ecommerce = await SummaryAsync(client, "?channel=ecommerce");
        var ignored = await SummaryAsync(client, "?status=requested&stage=in_transit");
        Assert.Equal(summary.ToString(), ignored.ToString());
        Assert.Equal((1, 1), Stage(summary, "pending_approval"));
        Assert.Equal((1, 1), Stage(summary, "in_transit"));
        Assert.Equal((0, 0), Stage(summary, "awaiting_inspection"));
        Assert.Equal((0, 0), Stage(summary, "ready_for_settlement"));
        Assert.Equal((1, 40m), (summary.GetProperty("settled_this_month").GetInt32(), summary.GetProperty("refunded_this_month").AsDecimal()));
        Assert.Equal(((1, 1), (0, 0), 0, 0m), (Stage(ecommerce, "pending_approval"), Stage(ecommerce, "in_transit"), ecommerce.GetProperty("settled_this_month").GetInt32(), ecommerce.GetProperty("refunded_this_month").AsDecimal()));

        using var badSummary = await client.GetAtAsync(EngineRoot + "/summary?channel=x&from=2026");
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "channel,from"), (badSummary.StatusCode, string.Join(',', await badSummary.ErrorKeysAsync())));
    }

    [Fact]
    public async Task Scanner_FindsAReturnByItsNumberOrItsTrackingNumber()
    {
        var world = await factory.SeedReturnsWorldAsync("EngScan");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var rma = await client.RequestEngineRmaAsync(world, await client.SellAsync(world, 3));
        var traveling = await client.DoEngineAsync(rma.Id(), "approve", new { carrier_code = "dhl" });
        var tracking = traveling.GetProperty("tracking_number").GetString()!;

        using var byNumber = await client.GetAtAsync($"{EngineRoot}/scan/{EngineNumber(1)}");
        using var byTracking = await client.GetAtAsync($"{EngineRoot}/scan/{tracking}");
        using var unknown = await client.GetAtAsync($"{EngineRoot}/scan/NOPE-1");
        using var carriers = await client.GetAtAsync(EngineRoot + "/carriers");

        Assert.Equal((HttpStatusCode.OK, rma.Id()), (byNumber.StatusCode, (await byNumber.ReadJsonAsync()).GetProperty("data").Id()));
        Assert.Equal((HttpStatusCode.OK, rma.Id()), (byTracking.StatusCode, (await byTracking.ReadJsonAsync()).GetProperty("data").Id()));
        Assert.Equal((HttpStatusCode.NotFound, "rma_engine_not_found"), (unknown.StatusCode, await unknown.ProblemCodeAsync()));
        Assert.Equal(
            [("swiss_post", "Swiss Post"), ("dhl", "DHL"), ("brt", "BRT"), ("gls", "GLS")],
            [.. (await carriers.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(c => (c.GetProperty("code").GetString()!, c.GetProperty("name").GetString()!))]);
    }

    private static async Task<JsonElement> SummaryAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync(EngineRoot + "/summary" + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static (int Count, int Overdue) Stage(JsonElement summary, string name)
    {
        var value = summary.GetProperty(name);
        return (value.GetProperty("count").GetInt32(), value.GetProperty("overdue").GetInt32());
    }
}
