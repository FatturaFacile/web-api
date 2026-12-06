// <copyright file="ProcurementInvoiceMatchResolutionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementMatchingTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementInvoiceMatchResolutionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task RequestCreditNote_KeepsTheInvoiceOnHoldAndRecordsTheResolution()
    {
        var (_, http, run, _, _) = await BlockedRunAsync("ResCredit");
        using var owned = http;

        var result = await http.PostForDataAsync($"{MatchingRoot}/runs/{run}/request-credit-note", new { reason = "Price is wrong", expected_credit_amount = 50 }, HttpStatusCode.OK);

        Assert.Equal("pending_credit_note", result.GetProperty("status").GetString());
        Assert.True(result.GetProperty("is_blocking").GetBoolean());
        Assert.Equal(1, result.GetProperty("resolutions").GetArrayLength());
    }

    [Fact]
    public async Task RequestCreditNote_WithoutAReasonOrWithANegativeAmount_Returns422()
    {
        var (_, http, run, _, _) = await BlockedRunAsync("ResCredit422");
        using var owned = http;

        var noReason = await http.PostAsJsonBodyAsync($"{MatchingRoot}/runs/{run}/request-credit-note", new { });
        var negative = await http.PostAsJsonBodyAsync($"{MatchingRoot}/runs/{run}/request-credit-note", new { reason = "Wrong", expected_credit_amount = -1 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        Assert.Contains("reason", await noReason.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, negative.StatusCode);
        Assert.Contains("expected_credit_amount", await negative.ErrorKeysAsync());
    }

    [Fact]
    public async Task Rematch_CreatesANewCurrentRun()
    {
        var (world, http, run, _, _) = await BlockedRunAsync("ResRematch");
        using var owned = http;

        var result = await http.PostForDataAsync($"{MatchingRoot}/runs/{run}/rematch", new { reason = "Order corrected" }, HttpStatusCode.OK);

        Assert.NotEqual(run, result.IdOf());
        Assert.True(result.GetProperty("is_current").GetBoolean());
        Assert.Equal(2, await factory.MatchRunCountAsync(world.Tenant));
    }

    [Fact]
    public async Task PartialResolution_AcceptsTheChosenLines()
    {
        var (_, http, run, line, _) = await BlockedRunAsync("ResPartial");
        using var owned = http;

        var result = await http.PostForDataAsync($"{MatchingRoot}/runs/{run}/partial-resolution", new { reason = "Accept the price", line_ids = new[] { line } }, HttpStatusCode.OK);

        Assert.Equal(run, result.IdOf());
        Assert.Equal(1, result.GetProperty("resolutions").GetArrayLength());
    }

    [Fact]
    public async Task PartialResolution_WithInvalidLines_Returns422()
    {
        var (_, http, run, _, _) = await BlockedRunAsync("ResPartial422");
        using var owned = http;

        var empty = await http.PostAsJsonBodyAsync($"{MatchingRoot}/runs/{run}/partial-resolution", new { reason = "x", line_ids = Array.Empty<Guid>() });
        var missing = await http.PostAsJsonBodyAsync($"{MatchingRoot}/runs/{run}/partial-resolution", new { reason = "x" });
        var foreign = await http.PostAsJsonBodyAsync($"{MatchingRoot}/runs/{run}/partial-resolution", new { reason = "x", line_ids = new[] { Guid.NewGuid() } });
        var duplicate = await http.PostAsJsonBodyAsync($"{MatchingRoot}/runs/{run}/partial-resolution", new { reason = "x", line_ids = new[] { run, run } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Contains("line_ids", await missing.ErrorKeysAsync());
    }

    [Fact]
    public async Task Override_ReleasesTheInvoiceAndNeedsTheApprovalRight()
    {
        var (world, http, run, _, _) = await BlockedRunAsync("ResOverride");
        using var owned = http;
        var noApproval = await factory.AddApprovalDeniedUserAsync(world.Tenant);
        using var denied = await factory.CreateBearerClientAsync(noApproval);

        var forbidden = await denied.PostAsJsonBodyAsync($"{MatchingRoot}/runs/{run}/override", new { reason = "Approved by the buyer" });
        var result = await http.PostForDataAsync($"{MatchingRoot}/runs/{run}/override", new { reason = "Approved by the buyer" }, HttpStatusCode.OK);

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal("override_approved", result.GetProperty("status").GetString());
        Assert.False(result.GetProperty("is_blocking").GetBoolean());
    }

    [Fact]
    public async Task Override_WithAShortReason_Returns422()
    {
        var (_, http, run, _, _) = await BlockedRunAsync("ResOverride422");
        using var owned = http;

        var response = await http.PostAsJsonBodyAsync($"{MatchingRoot}/runs/{run}/override", new { reason = "no" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("reason", await response.ErrorKeysAsync());
    }

    [Fact]
    public async Task Resolutions_OfAMatchedRun_Return422()
    {
        var world = await factory.SeedProcurementWorldAsync("ResMatched");
        var scenario = await factory.AddMatchScenarioAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var run = (await http.RunMatchAsync(scenario)).IdOf();

        var credit = await http.PostAsJsonBodyAsync($"{MatchingRoot}/runs/{run}/request-credit-note", new { reason = "Nothing wrong" });
        var overrideResponse = await http.PostAsJsonBodyAsync($"{MatchingRoot}/runs/{run}/override", new { reason = "Nothing to override" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, credit.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, overrideResponse.StatusCode);
    }

    [Fact]
    public async Task Resolutions_OfUnknownOrForeignRuns_Return404()
    {
        var (_, foreignHttp, foreignRun, _, _) = await BlockedRunAsync("ResForeign");
        using var ownedForeign = foreignHttp;
        var world = await factory.SeedProcurementWorldAsync("ResOther");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new { reason = "Some reason here", line_ids = new[] { Guid.NewGuid() } };

        foreach (var action in new[] { "request-credit-note", "rematch", "partial-resolution", "override" })
        {
            var foreign = await http.PostAsJsonBodyAsync($"{MatchingRoot}/runs/{foreignRun}/{action}", body);
            var unknown = await http.PostAsJsonBodyAsync($"{MatchingRoot}/runs/{Guid.NewGuid()}/{action}", body);
            Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        }
    }

    [Fact]
    public async Task Resolution_WithTheSameIdempotencyKey_IsAppliedOnce()
    {
        var (_, http, run, _, _) = await BlockedRunAsync("ResIdem");
        using var owned = http;
        var body = new { reason = "Price is wrong" };

        using var first = await http.PostIdempotentAsync($"{MatchingRoot}/runs/{run}/request-credit-note", body, "match-credit-key-1");
        using var second = await http.PostIdempotentAsync($"{MatchingRoot}/runs/{run}/request-credit-note", body, "match-credit-key-1");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        var shown = await http.ReadDataAsync($"{MatchingRoot}/runs/{run}");
        Assert.Equal(1, shown.GetProperty("resolutions").GetArrayLength());
    }

    private async Task<(ProcurementWorld World, HttpClient Http, Guid Run, Guid Line, MatchScenario Scenario)> BlockedRunAsync(string label)
    {
        var world = await factory.SeedProcurementWorldAsync(label);
        var scenario = await factory.AddMatchScenarioAsync(world.Tenant, invoicePrice: 20m);
        var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var run = await http.RunMatchAsync(scenario);
        var line = run.GetProperty("lines").EnumerateArray().First().IdOf();
        return (world, http, run.IdOf(), line, scenario);
    }
}
