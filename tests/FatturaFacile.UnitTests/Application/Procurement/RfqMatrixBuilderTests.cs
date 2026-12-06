// <copyright file="RfqMatrixBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RfqMatrixBuilderTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private Supplier _a = null!;
    private Supplier _b = null!;
    private Rfq _rfq = null!;
    private RfqLine _first = null!;
    private RfqLine _second = null!;

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Build_RanksTheBidsAndPicksTheBestCellOfEachLine()
    {
        await SeedAsync();
        var bidA = _harness.AddBid(_rfq, _a, InvitationStatuses.BidSubmittedStatus, new RfqQuote(_first, 90m, 5), new RfqQuote(_second, 20m, 5));
        var bidB = _harness.AddBid(_rfq, _b, InvitationStatuses.BidSubmittedStatus, new RfqQuote(_first, 100m, 10));
        var bidLineA = BidLine(bidA, _first);

        var matrix = await BuildAsync(_harness.Now);

        Assert.Equal((_rfq.Id, _rfq.RfqNumber, _rfq.Title, _rfq.Status), (matrix["rfq_id"], matrix["rfq_number"], matrix["title"], matrix["status"]));
        Assert.Equal("EUR", matrix["currency_code"]);
        Assert.Equal(_rfq.EffectiveDeadline(), matrix["submission_deadline"]);
        Assert.Equal((false, false, true), (matrix["sealed_bidding"], matrix["is_sealed"], matrix["can_award"]));
        Assert.Equal(60, ((IReadOnlyDictionary<string, int>)matrix["evaluation_weights"]!)["price_weight"]);
        var columns = List(matrix, "columns");
        Assert.Equal([bidA.Id, bidB.Id], columns.Select(c => c["bid_id"]));
        var winner = columns[0];
        Assert.Equal((_a.CompanyName, _a.SupplierCode, _a.Rating), (winner["supplier_name"], winner["supplier_code"], winner["supplier_rating_grade"]));
        Assert.Equal(("Q-" + _a.SupplierCode, "EUR", "1.000000"), (winner["quote_reference"], winner["currency_code"], winner["exchange_rate_to_rfq"]));
        Assert.Equal((true, true, true), (winner["is_lowest_total_cost"], winner["is_highest_score"], winner["covers_all_lines"]));
        Assert.Equal(("82.50", 2), (winner["supplier_rating_score"], winner["quoted_line_count"]));
        Assert.Equal("510.0000", winner["total_net_amount"]);
        Assert.IsType<Dictionary<string, object?>>(winner["cost_breakdown"]);
        Assert.Equal((false, false, false), (columns[1]["is_lowest_total_cost"], columns[1]["is_highest_score"], columns[1]["covers_all_lines"]));
        var rows = List(matrix, "rows");
        Assert.Equal([1, 2], rows.Select(r => r["line_number"]));
        var row = rows[0];
        Assert.Equal((_first.Id, "Laptop", "5.0000", "PCS", "100.0000"), (row["rfq_line_id"], row["description"], row["quantity"], row["unit_of_measure"], row["target_unit_price"]));
        Assert.Equal("90.0000", row["best_unit_price"]);
        Assert.Equal(bidLineA.Id, row["recommended_bid_line_id"]);
        var cells = List(row, "cells");
        Assert.Equal(2, cells.Count);
        Assert.Equal((bidLineA.Id, false, "90.0000", "5.0000", true), (cells[0]["supplier_bid_line_id"], cells[0]["is_no_bid"], cells[0]["unit_price"], cells[0]["quoted_quantity"], cells[0]["is_lowest_price"]));
        Assert.False((bool)cells[1]["is_lowest_price"]!);
        Assert.Equal((true, false), (cells[0]["is_fastest_delivery"], cells[1]["is_fastest_delivery"]));
        var recommendations = (Dictionary<string, object?>)matrix["recommendations"]!;
        Assert.Equal((bidA.Id, bidA.Id), (recommendations["lowest_total_cost_bid_id"], recommendations["highest_score_bid_id"]));
        var optimal = (List<Dictionary<string, object?>>)recommendations["optimal_split_line_awards"]!;
        var cheapest = (List<Dictionary<string, object?>>)recommendations["lowest_price_split_line_awards"]!;
        Assert.Equal([_first.Id, _second.Id], optimal.Select(a => a["rfq_line_id"]));
        Assert.Equal([_first.Id, _second.Id], cheapest.Select(a => a["rfq_line_id"]));
        Assert.Equal((bidLineA.Id, _a.Id, bidA.Id), (optimal[0]["supplier_bid_line_id"], optimal[0]["supplier_id"], optimal[0]["bid_id"]));
    }

    [Fact]
    public async Task Build_ShowsAMissingLineAnswerAsANoBidCell()
    {
        await SeedAsync();
        _ = _harness.AddBid(_rfq, _a, InvitationStatuses.BidSubmittedStatus, new RfqQuote(_first, 90m, 5), new RfqQuote(_second, 20m, 5));
        var bidB = _harness.AddBid(_rfq, _b, InvitationStatuses.BidSubmittedStatus, new RfqQuote(_first, 100m, 10));

        var matrix = await BuildAsync(_harness.Now);

        var row = List(matrix, "rows")[1];
        Assert.Equal("20.0000", row["best_unit_price"]);
        var cell = List(row, "cells").Single(c => (Guid)c["bid_id"]! == bidB.Id);
        Assert.Equal((true, null, null), (cell["is_no_bid"], cell["supplier_bid_line_id"], cell["unit_price"]));
        Assert.Equal((false, false, false, false), (cell["is_lowest_price"], cell["is_fastest_delivery"], cell["is_highest_score"], cell["is_awarded"]));
    }

    [Fact]
    public async Task Build_LeavesTheNoBidLinesOutOfTheBestPrice()
    {
        await SeedAsync();
        var bidA = _harness.AddBid(_rfq, _a, InvitationStatuses.BidSubmittedStatus, new RfqQuote(_first, null), new RfqQuote(_second, 20m, 3));
        _ = _harness.AddBid(_rfq, _b, InvitationStatuses.BidSubmittedStatus, new RfqQuote(_first, 100m, 10), new RfqQuote(_second, null));

        var matrix = await BuildAsync(_harness.Now);

        var row = List(matrix, "rows")[0];
        Assert.Equal("100.0000", row["best_unit_price"]);
        var noBid = List(row, "cells").Single(c => (Guid)c["bid_id"]! == bidA.Id);
        Assert.Equal((true, false), (noBid["is_no_bid"], noBid["is_lowest_price"]));
        Assert.NotNull(noBid["supplier_bid_line_id"]);
    }

    [Fact]
    public async Task Build_ShowsTheAwardOfEachLine()
    {
        await SeedAsync();
        var bidA = _harness.AddBid(_rfq, _a, InvitationStatuses.BidSubmittedStatus, new RfqQuote(_first, 90m, 5), new RfqQuote(_second, 20m, 5));
        var winning = BidLine(bidA, _first);
        winning.SetAwarded(awarded: true);
        var order = Guid.NewGuid();
        _first.Award(_a.Id, winning.Id, order);

        var matrix = await BuildAsync(_harness.Now);

        var row = List(matrix, "rows")[0];
        Assert.Equal((_a.Id, winning.Id, order), (row["awarded_supplier_id"], row["awarded_bid_line_id"], row["generated_purchase_order_id"]));
        Assert.True((bool)List(row, "cells")[0]["is_awarded"]!);
    }

    [Fact]
    public async Task Build_HidesEveryPriceWhileTheBidsAreSealed()
    {
        await SeedAsync();
        Seal();
        var bidA = _harness.AddBid(_rfq, _a, InvitationStatuses.BidSubmittedStatus, new RfqQuote(_first, 90m, 5), new RfqQuote(_second, null));

        var matrix = await BuildAsync(_harness.Now);

        Assert.Equal((true, true, false), (matrix["sealed_bidding"], matrix["is_sealed"], matrix["can_award"]));
        var columns = List(matrix, "columns");
        Assert.Equal(2, columns.Count);
        var seen = columns.Single(c => (Guid)c["supplier_id"]! == _a.Id);
        Assert.Equal(bidA.Id, seen["bid_id"]);
        Assert.Equal((1, true, null, null), (seen["quoted_line_count"], seen["is_redacted"], seen["total_net_amount"], seen["cost_breakdown"]));
        Assert.Equal(("82.50", false, false), (seen["supplier_rating_score"], seen["covers_all_lines"], seen["is_lowest_total_cost"]));
        var waiting = columns.Single(c => (Guid)c["supplier_id"]! == _b.Id);
        Assert.Equal((null, 0, InvitationStatuses.Sent), (waiting["bid_id"], waiting["quoted_line_count"], waiting["status"]));
        Assert.Equal(bidA.SubmittedAt, seen["submitted_at"]);
        var rows = List(matrix, "rows");
        Assert.Equal(2, rows.Count);
        Assert.All(rows, row =>
        {
            Assert.Empty(List(row, "cells"));
            Assert.Null(row["best_unit_price"]);
            Assert.Null(row["recommended_bid_line_id"]);
            Assert.Null(row["awarded_supplier_id"]);
        });
        var recommendations = (Dictionary<string, object?>)matrix["recommendations"]!;
        Assert.Null(recommendations["lowest_total_cost_bid_id"]);
        Assert.Null(recommendations["highest_score_bid_id"]);
        Assert.Empty((List<Dictionary<string, object?>>)recommendations["optimal_split_line_awards"]!);
    }

    [Fact]
    public async Task Build_RevealsTheBidsOfASealedRfqOnceTheDeadlinePassed()
    {
        await SeedAsync();
        Seal();
        _ = _harness.AddBid(_rfq, _a, InvitationStatuses.BidSubmittedStatus, new RfqQuote(_first, 90m, 5));

        var matrix = await BuildAsync(_rfq.EffectiveDeadline().AddMinutes(1));

        Assert.Equal((true, false, true), (matrix["sealed_bidding"], matrix["is_sealed"], matrix["can_award"]));
        Assert.Single(List(matrix, "columns"));
    }

    [Fact]
    public async Task Build_CannotAwardAnRfqWithoutBidsOrOneThatIsNotAwardable()
    {
        await SeedAsync();

        var empty = await BuildAsync(_harness.Now);
        _ = _harness.AddBid(_rfq, _a, InvitationStatuses.BidSubmittedStatus, new RfqQuote(_first, 90m, 5));
        _rfq.Cancel();
        var cancelled = await BuildAsync(_harness.Now);

        Assert.False((bool)empty["can_award"]!);
        Assert.Empty(List(empty, "columns"));
        Assert.All(List(empty, "rows"), row => Assert.Empty(List(row, "cells")));
        Assert.False((bool)cancelled["can_award"]!);
        Assert.Single(List(cancelled, "columns"));
    }

    [Theory]
    [InlineData("", "EUR")]
    [InlineData("chf", "CHF")]
    public async Task Build_ReportsTheCurrencyInCapitals(string currency, string expected)
    {
        await SeedAsync();
        ProcurementHarness.SetProperty(_rfq, nameof(Rfq.Currency), currency);

        var matrix = await BuildAsync(_harness.Now);

        Assert.Equal(expected, matrix["currency_code"]);
    }

    [Fact]
    public async Task Build_NamesNobodyWhenTheSuppliersAreUnknown()
    {
        await SeedAsync();
        _ = _harness.AddBid(_rfq, _a, InvitationStatuses.BidSubmittedStatus, new RfqQuote(_first, 90m, 5));
        var scoring = await _harness.Service<RfqScoring>().ScoreAsync(_rfq, [], CancellationToken.None);

        var matrix = RfqMatrixBuilder.Build(_rfq, _harness.Now, scoring, Invitations(), new Dictionary<Guid, Supplier>());

        var column = Assert.Single(List(matrix, "columns"));
        Assert.Equal((string.Empty, string.Empty, null), (column["supplier_name"], column["supplier_code"], column["supplier_rating_grade"]));
        Assert.Equal([string.Empty, string.Empty], List(matrix, "invitations").Select(i => i["supplier_name"]));
    }

    [Fact]
    public async Task Build_ListsTheInvitationsWithTheirRating()
    {
        await SeedAsync();
        ProcurementHarness.SetProperty(_b, nameof(Supplier.RatingScore), 64m);
        _harness.InvitationOf(_a).MarkViewed(_harness.Now);
        _harness.InvitationOf(_b).Decline("busy", _harness.Now);

        var matrix = await BuildAsync(_harness.Now);

        var invitations = List(matrix, "invitations");
        Assert.Equal(2, invitations.Count);
        var viewed = invitations.Single(i => (Guid)i["supplier_id"]! == _a.Id);
        var declined = invitations.Single(i => (Guid)i["supplier_id"]! == _b.Id);
        Assert.Equal((_a.CompanyName, "82.50", InvitationStatuses.Viewed, _harness.Now), (viewed["supplier_name"], viewed["supplier_rating_score"], viewed["status"], viewed["first_viewed_at"]));
        Assert.Equal(("64.00", InvitationStatuses.Declined, "busy"), (declined["supplier_rating_score"], declined["status"], declined["declined_reason"]));
    }

    [Fact]
    public async Task Build_RejectsMissingArguments()
    {
        await SeedAsync();
        var scoring = await _harness.Service<RfqScoring>().ScoreAsync(_rfq, [], CancellationToken.None);
        var invitations = Invitations();
        var suppliers = new Dictionary<Guid, Supplier>();

        Assert.Throws<ArgumentNullException>(() => RfqMatrixBuilder.Build(null!, _harness.Now, scoring, invitations, suppliers));
        Assert.Throws<ArgumentNullException>(() => RfqMatrixBuilder.Build(_rfq, _harness.Now, null!, invitations, suppliers));
        Assert.Throws<ArgumentNullException>(() => RfqMatrixBuilder.Build(_rfq, _harness.Now, scoring, null!, suppliers));
        Assert.Throws<ArgumentNullException>(() => RfqMatrixBuilder.Build(_rfq, _harness.Now, scoring, invitations, null!));
    }

    private static List<Dictionary<string, object?>> List(IReadOnlyDictionary<string, object?> source, string key) =>
        (List<Dictionary<string, object?>>)source[key]!;

    private static RfqBidLine BidLineOf(ProcurementHarness harness, RfqBid bid, RfqLine line) =>
        harness.Repository<RfqBidLine>().Items.Single(l => l.SupplierQuoteId == bid.Id && l.RfqLineId == line.Id);

    private RfqBidLine BidLine(RfqBid bid, RfqLine line) => BidLineOf(_harness, bid, line);

    private async Task SeedAsync()
    {
        _a = _harness.AddOrderableSupplier("SUP-A");
        _b = _harness.AddOrderableSupplier("SUP-B");
        _rfq = await _harness.PublishRfqAsync(_a, _b);
        _first = _harness.Repository<RfqLine>().Items.Single();
        _second = _harness.AddRfqLine(_rfq);
    }

    private void Seal() =>
        _rfq.Revise(new RfqHeader(_rfq.Title, _rfq.Description, _rfq.Currency, _rfq.Incoterms, _rfq.EffectiveDeadline(), _rfq.ExpectedDeliveryDate, _rfq.Weights(), SealedBidding: true, _rfq.CostCenterId, _rfq.Notes));

    private List<RfqInvitation> Invitations() => [.. _harness.Repository<RfqInvitation>().Items];

    private async Task<IReadOnlyDictionary<string, object?>> BuildAsync(DateTime now)
    {
        var scoring = await _harness.Service<RfqScoring>().ScoreAsync(_rfq, [_a.Id, _b.Id], CancellationToken.None);
        var suppliers = new Dictionary<Guid, Supplier> { [_a.Id] = _a, [_b.Id] = _b };
        return RfqMatrixBuilder.Build(_rfq, now, scoring, Invitations(), suppliers);
    }
}
