// <copyright file="ProcurementRfqActionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementRequisitionsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementRfqsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementRfqActionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Publish_OpensBiddingAndInvitesTheSuppliers()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqPublish");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateRfqAsync([supplier]);

        using var response = await http.PostAsJsonAsync($"{Rfqs}/{id}/publish", new { });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("bidding_open", data.GetProperty("status").GetString());
        Assert.Equal("sent", await factory.InvitationStatusAsync(id, supplier));
    }

    [Fact]
    public async Task Publish_RejectsAnRfqThatWasAlreadyPublished()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqPublishTwice");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateRfqAsync([supplier]);
        await http.PublishRfqAsync(id);

        using var response = await http.PostAsJsonAsync($"{Rfqs}/{id}/publish", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("status", await response.ErrorKeysAsync());
    }

    [Fact]
    public async Task Publish_RejectsASupplierThatCannotBeOrderedFrom()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqPublishBlocked");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateRfqAsync([supplier]);
        await factory.AddSupplierDocumentAsync(world.Tenant, supplier, "DURC", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-30)), mandatory: true);

        using var response = await http.PostAsJsonAsync($"{Rfqs}/{id}/publish", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("draft", (await factory.RfqStateAsync(id)).Status);
    }

    [Fact]
    public async Task Issue_MarksADraftAsIssued()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqIssue");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateRfqAsync([supplier]);

        using var response = await http.PostAsJsonAsync($"{Rfqs}/{id}/issue", new { });
        using var again = await http.PostAsJsonAsync($"{Rfqs}/{id}/issue", new { });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("issued", (await response.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
    }

    [Fact]
    public async Task ExtendDeadline_MovesTheDeadlineLater()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqExtend");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateRfqAsync([supplier]);
        await http.PublishRfqAsync(id);
        var later = DateTime.UtcNow.AddDays(30);

        using var response = await http.PostAsJsonAsync($"{Rfqs}/{id}/extend-deadline", new { submission_deadline = later.ToString("o", CultureInfo.InvariantCulture) });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(data.GetProperty("submission_deadline").GetDateTime() > DateTime.UtcNow.AddDays(25));
    }

    [Fact]
    public async Task ExtendDeadline_RejectsMissingPastAndEarlierDeadlines()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqExtendInvalid");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateRfqAsync([supplier]);

        using var missing = await http.PostAsJsonAsync($"{Rfqs}/{id}/extend-deadline", new { });
        using var past = await http.PostAsJsonAsync($"{Rfqs}/{id}/extend-deadline", new { submission_deadline = DateTime.UtcNow.AddDays(-1).ToString("o", CultureInfo.InvariantCulture) });
        using var earlier = await http.PostAsJsonAsync($"{Rfqs}/{id}/extend-deadline", new { submission_deadline = DateTime.UtcNow.AddDays(2).ToString("o", CultureInfo.InvariantCulture) });
        using var noBody = await http.PostAsync($"{Rfqs}/{id}/extend-deadline", content: null);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, past.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, earlier.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noBody.StatusCode);
    }

    [Fact]
    public async Task ExtendDeadline_RejectsACancelledRfq()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqExtendCancelled");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateRfqAsync([supplier]);
        using var cancel = await http.PostAsJsonAsync($"{Rfqs}/{id}/cancel", new { });

        using var response = await http.PostAsJsonAsync($"{Rfqs}/{id}/extend-deadline", new { submission_deadline = DateTime.UtcNow.AddDays(30).ToString("o", CultureInfo.InvariantCulture) });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Fact]
    public async Task Cancel_CancelsTheRfqAndReleasesTheRequisitionQuantity()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqCancel");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var requisition = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Approved, new RequisitionSeed { Quantity = 10m });
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var created = await http.PostAsJsonAsync(Rfqs + "/from-requisitions", new
        {
            purchase_requisition_ids = new[] { requisition },
            title = "To cancel",
            submission_deadline = DateTime.UtcNow.AddDays(10).ToString("o", CultureInfo.InvariantCulture),
            supplier_ids = new[] { supplier },
        });
        var id = Guid.Parse((await created.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(10m, (await factory.RequisitionLinesAsync(requisition))[0].Quoted);

        using var response = await http.PostAsJsonAsync($"{Rfqs}/{id}/cancel", new { reason = "Budget frozen" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("cancelled", (await response.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(0m, (await factory.RequisitionLinesAsync(requisition))[0].Quoted);
    }

    [Fact]
    public async Task Cancel_NotifiesAPublishedRfqAndRejectsASecondCancellation()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqCancelTwice");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateRfqAsync([supplier]);
        await http.PublishRfqAsync(id);

        using var first = await http.PostAsJsonAsync($"{Rfqs}/{id}/cancel", new { });
        using var second = await http.PostAsJsonAsync($"{Rfqs}/{id}/cancel", new { });
        using var tooLong = await http.PostAsJsonAsync($"{Rfqs}/{id}/cancel", new { reason = new string('r', 1001) });

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, second.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(["reason"], await tooLong.ErrorKeysAsync());
    }

    [Fact]
    public async Task Quotes_RecordsTheQuoteOfAnIssuedRfqAndFeedsTheComparison()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqQuotes");
        var cheap = await factory.AddSupplierAsync(world.Tenant, "SUP-1", "Cheap");
        var dear = await factory.AddSupplierAsync(world.Tenant, "SUP-2", "Dear");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateRfqAsync([cheap, dear]);
        using var issue = await http.PostAsJsonAsync($"{Rfqs}/{id}/issue", new { });
        var lines = await factory.RfqLineIdsAsync(id);

        using var first = await http.PostAsJsonAsync($"{Rfqs}/{id}/quotes", LegacyQuote(cheap, lines[0], 10m));
        using var second = await http.PostAsJsonAsync($"{Rfqs}/{id}/quotes", LegacyQuote(dear, lines[0], 12m));
        var comparison = await http.ReadDataAsync($"{Rfqs}/{id}/comparison");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal(JsonValueKind.Object, comparison.ValueKind);
        Assert.Equal(2, (await factory.RfqStateAsync(id)).Bids);
    }

    [Fact]
    public async Task Quotes_RejectsInvalidDuplicateAndStrangerQuotes()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqQuotesInvalid");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var stranger = await factory.AddSupplierAsync(world.Tenant, "SUP-9");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateRfqAsync([supplier]);
        var lines = await factory.RfqLineIdsAsync(id);

        using var draft = await http.PostAsJsonAsync($"{Rfqs}/{id}/quotes", LegacyQuote(supplier, lines[0], 10m));
        using var issue = await http.PostAsJsonAsync($"{Rfqs}/{id}/issue", new { });
        using var empty = await http.PostAsJsonAsync($"{Rfqs}/{id}/quotes", new { });
        using var notInvited = await http.PostAsJsonAsync($"{Rfqs}/{id}/quotes", LegacyQuote(stranger, lines[0], 10m));
        using var ok = await http.PostAsJsonAsync($"{Rfqs}/{id}/quotes", LegacyQuote(supplier, lines[0], 10m));
        using var duplicate = await http.PostAsJsonAsync($"{Rfqs}/{id}/quotes", LegacyQuote(supplier, lines[0], 11m));
        using var unknown = await http.PostAsJsonAsync($"{Rfqs}/{Guid.NewGuid()}/quotes", LegacyQuote(supplier, lines[0], 10m));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, draft.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(["lines", "quote_date", "supplier_id"], await empty.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notInvited.StatusCode);
        Assert.Equal(HttpStatusCode.Created, ok.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task ComparisonMatrix_ScoresTheSubmittedBids()
    {
        var setup = await SeedBidsAsync("RfqMatrix");

        var matrix = await setup.Http.ReadDataAsync($"{Rfqs}/{setup.Rfq}/comparison-matrix");

        Assert.Equal(2, matrix.GetProperty("columns").GetArrayLength());
        Assert.Equal(1, matrix.GetProperty("rows").GetArrayLength());
        Assert.True(matrix.GetProperty("can_award").GetBoolean());
        Assert.Equal(JsonValueKind.String, matrix.GetProperty("recommendations").GetProperty("lowest_total_cost_bid_id").ValueKind);
        setup.Http.Dispose();
    }

    [Fact]
    public async Task ComparisonMatrix_HidesTheBidsOfASealedRfqUntilTheDeadline()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqMatrixSealed");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var created = await http.PostAsJsonAsync(Rfqs, new
        {
            title = "Sealed",
            submission_deadline = DateTime.UtcNow.AddDays(10).ToString("o", CultureInfo.InvariantCulture),
            sealed_bidding = true,
            supplier_ids = new[] { supplier },
            lines = new[] { new { description = "L", quantity = 5 } },
        });
        var id = Guid.Parse((await created.ReadJsonAsync()).GetProperty("data").Id());
        await http.PublishRfqAsync(id);
        var token = await factory.OpenInvitationAsync(id, supplier);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        await anonymous.SubmitBidAsync(token, await factory.RfqLineIdsAsync(id), 10m);

        var matrix = await http.ReadDataAsync($"{Rfqs}/{id}/comparison-matrix");
        using var award = await http.PostAsJsonAsync($"{Rfqs}/{id}/award", new { award_mode = "full", supplier_id = supplier });

        Assert.True(matrix.GetProperty("is_sealed").GetBoolean());
        Assert.False(matrix.GetProperty("can_award").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, award.StatusCode);
        Assert.Contains("sealed_bidding", await award.ErrorKeysAsync());
    }

    [Fact]
    public async Task Award_Full_CreatesADraftOrderForTheWinner()
    {
        var setup = await SeedBidsAsync("RfqAwardFull");

        using var response = await setup.Http.PostAsJsonAsync($"{Rfqs}/{setup.Rfq}/award", new { award_mode = "full", supplier_id = setup.Cheap, notes = "Go" });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("awarded", data.GetProperty("rfq").GetProperty("status").GetString());
        Assert.Equal(1, data.GetProperty("purchase_orders").GetArrayLength());
        Assert.Equal(1, await factory.OrderCountAsync(setup.Tenant));
        Assert.True((await factory.RfqStateAsync(setup.Rfq)).Awarded);
        setup.Http.Dispose();
    }

    [Fact]
    public async Task Award_Split_CreatesOneOrderPerWinningSupplier()
    {
        var setup = await SeedBidsAsync("RfqAwardSplit", twoLines: true);
        var bids = await factory.BidIdsAsync(setup.Rfq);
        var lines = await factory.RfqLineIdsAsync(setup.Rfq);
        var firstLine = await factory.BidLineForAsync(bids[0], lines[0]);
        var secondLine = await factory.BidLineForAsync(bids[1], lines[1]);

        using var response = await setup.Http.PostAsJsonAsync($"{Rfqs}/{setup.Rfq}/award", new
        {
            award_mode = "split",
            line_awards = new[]
            {
                new { rfq_line_id = lines[0], supplier_bid_line_id = firstLine },
                new { rfq_line_id = lines[1], supplier_bid_line_id = secondLine },
            },
        });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(2, data.GetProperty("purchase_orders").GetArrayLength());
        Assert.Equal(2, await factory.OrderCountAsync(setup.Tenant));
        setup.Http.Dispose();
    }

    [Fact]
    public async Task Award_LegacyShape_ReturnsTheOrderAlone()
    {
        var setup = await SeedBidsAsync("RfqAwardLegacy");
        var bids = await factory.BidIdsAsync(setup.Rfq);

        using var response = await setup.Http.PostAsJsonAsync($"{Rfqs}/{setup.Rfq}/award", new { supplier_quote_id = bids[0] });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.False(data.TryGetProperty("purchase_orders", out _));
        Assert.Equal("draft", data.GetProperty("status").GetString());
        setup.Http.Dispose();
    }

    [Fact]
    public async Task Award_WithAnIdempotencyKey_ReplaysTheSameResponse()
    {
        var setup = await SeedBidsAsync("RfqAwardIdem");
        var key = Guid.NewGuid().ToString("N");
        var body = new { award_mode = "full", supplier_id = setup.Cheap };

        using var first = await setup.Http.PostIdempotentAsync($"{Rfqs}/{setup.Rfq}/award", body, key);
        using var second = await setup.Http.PostIdempotentAsync($"{Rfqs}/{setup.Rfq}/award", body, key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal(1, await factory.OrderCountAsync(setup.Tenant));
        setup.Http.Dispose();
    }

    [Fact]
    public async Task Award_RejectsASecondAward()
    {
        var setup = await SeedBidsAsync("RfqAwardTwice");
        using var first = await setup.Http.PostAsJsonAsync($"{Rfqs}/{setup.Rfq}/award", new { award_mode = "full", supplier_id = setup.Cheap });

        using var second = await setup.Http.PostAsJsonAsync($"{Rfqs}/{setup.Rfq}/award", new { award_mode = "full", supplier_id = setup.Dear });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, second.StatusCode);
        Assert.Equal(1, await factory.OrderCountAsync(setup.Tenant));
        setup.Http.Dispose();
    }

    [Fact]
    public async Task Award_RejectsInvalidRequests()
    {
        var setup = await SeedBidsAsync("RfqAwardInvalid");
        var lines = await factory.RfqLineIdsAsync(setup.Rfq);

        using var mode = await setup.Http.PostAsJsonAsync($"{Rfqs}/{setup.Rfq}/award", new { award_mode = "partial" });
        using var split = await setup.Http.PostAsJsonAsync($"{Rfqs}/{setup.Rfq}/award", new { award_mode = "split" });
        using var stranger = await setup.Http.PostAsJsonAsync($"{Rfqs}/{setup.Rfq}/award", new { award_mode = "full", supplier_id = Guid.NewGuid() });
        using var foreignLine = await setup.Http.PostAsJsonAsync($"{Rfqs}/{setup.Rfq}/award", new
        {
            award_mode = "split",
            line_awards = new[] { new { rfq_line_id = lines[0], supplier_bid_line_id = Guid.NewGuid() } },
        });
        using var past = await setup.Http.PostAsJsonAsync($"{Rfqs}/{setup.Rfq}/award", new { award_mode = "full", supplier_id = setup.Cheap, expected_delivery_date = "2000-01-01" });

        Assert.Equal(["award_mode"], await mode.ErrorKeysAsync());
        Assert.Equal(["line_awards"], await split.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignLine.StatusCode);
        Assert.Equal(["expected_delivery_date"], await past.ErrorKeysAsync());
        Assert.Equal(0, await factory.OrderCountAsync(setup.Tenant));
        setup.Http.Dispose();
    }

    [Fact]
    public async Task Award_RejectsAnRfqWithoutBids()
    {
        var world = await factory.SeedProcurementWorldAsync("RfqAwardNoBids");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateRfqAsync([supplier]);
        await http.PublishRfqAsync(id);

        using var response = await http.PostAsJsonAsync($"{Rfqs}/{id}/award", new { award_mode = "full", supplier_id = supplier });
        using var draft = await http.PostAsJsonAsync($"{Rfqs}/{await http.CreateRfqAsync([supplier], "Draft")}/award", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, draft.StatusCode);
    }

    private static object LegacyQuote(Guid supplier, Guid line, decimal price) => new
    {
        supplier_id = supplier,
        quote_reference = "Q-" + price.ToString(CultureInfo.InvariantCulture),
        quote_date = DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        lead_time_days = 5,
        lines = new[] { new { rfq_line_id = line, unit_price = price, quantity = 5, tax_rate = 22 } },
    };

    private async Task<BidSetup> SeedBidsAsync(string label, bool twoLines = false)
    {
        var world = await factory.SeedProcurementWorldAsync(label);
        var cheap = await factory.AddSupplierAsync(world.Tenant, "SUP-1", "Cheap");
        var dear = await factory.AddSupplierAsync(world.Tenant, "SUP-2", "Dear");
        var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var items = new List<object> { new { description = "One", quantity = 5 } };
        if (twoLines)
        {
            items.Add(new { description = "Two", quantity = 5 });
        }

        using var created = await http.PostAsJsonAsync(Rfqs, new
        {
            title = "Bids",
            submission_deadline = DateTime.UtcNow.AddDays(10).ToString("o", CultureInfo.InvariantCulture),
            supplier_ids = new[] { cheap, dear },
            lines = items,
        });
        var rfq = Guid.Parse((await created.ReadJsonAsync()).GetProperty("data").Id());
        await http.PublishRfqAsync(rfq);
        var lines = await factory.RfqLineIdsAsync(rfq);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        await anonymous.SubmitBidAsync(await factory.OpenInvitationAsync(rfq, cheap), lines, 10m, 5);
        await anonymous.SubmitBidAsync(await factory.OpenInvitationAsync(rfq, dear), lines, 12m, 9);
        return new BidSetup(world.Tenant, rfq, cheap, dear, http);
    }

    private sealed record BidSetup(Guid Tenant, Guid Rfq, Guid Cheap, Guid Dear, HttpClient Http);
}
