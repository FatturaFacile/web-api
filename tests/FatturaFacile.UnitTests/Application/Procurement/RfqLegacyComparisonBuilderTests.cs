// <copyright file="RfqLegacyComparisonBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RfqLegacyComparisonBuilderTests
{
    private readonly Rfq _rfq = new("RFQ-1", "Laptops");
    private readonly RfqLine _first;
    private readonly RfqLine _second;
    private readonly Supplier _cheap = new(Guid.NewGuid(), "SUP-C", "Cheap SA");
    private readonly Supplier _dear = new(Guid.NewGuid(), "SUP-D", "Dear SA");

    public RfqLegacyComparisonBuilderTests()
    {
        _first = new RfqLine(_rfq.Id, 1, "Laptop", 5m);
        _second = new RfqLine(_rfq.Id, 2, "Mouse", 10m);
    }

    [Fact]
    public void Build_RanksTheQuotesByTotalAndRecommendsTheCheapestThatCoversEveryLine()
    {
        var partial = Quote(_cheap, 100m, leadTime: 4);
        var complete = Quote(_dear, 150m, leadTime: 9);
        var lines = new Dictionary<Guid, IReadOnlyList<RfqBidLine>>
        {
            [partial.Id] = [BidLine(partial, _first, 10m, 100m, 4)],
            [complete.Id] = [BidLine(complete, _second, 3m, 30m, 9), BidLine(complete, _first, 12m, 120m, 9)],
        };

        var comparison = Build([_second, _first], [complete, partial], lines);

        Assert.Equal(_rfq.Id, comparison["rfq_id"]);
        var quotes = Quotes(comparison);
        Assert.Equal([partial.Id, complete.Id], quotes.Select(q => q["quote_id"]));
        Assert.Equal((_cheap.Id, "Cheap SA", _cheap.Rating, "100.00"), (quotes[0]["supplier_id"], quotes[0]["supplier_name"], quotes[0]["supplier_rating"], quotes[0]["total_amount"]));
        Assert.Equal((1, false, 4), (quotes[0]["lines_quoted"], quotes[0]["covers_all_lines"], quotes[0]["lead_time_days"]));
        Assert.Equal((2, true, 9), (quotes[1]["lines_quoted"], quotes[1]["covers_all_lines"], quotes[1]["lead_time_days"]));
        Assert.Equal((InvitationStatuses.BidReceived, new DateOnly(2027, 1, 1)), (quotes[0]["status"], quotes[0]["valid_until"]));
        Assert.Equal(complete.Id, comparison["recommended_quote_id"]);
    }

    [Fact]
    public void Build_ListsTheOffersOfEachLineByUnitPrice()
    {
        var first = Quote(_cheap, 200m, leadTime: 4);
        var second = Quote(_dear, 100m, leadTime: 9);
        var lines = new Dictionary<Guid, IReadOnlyList<RfqBidLine>>
        {
            [first.Id] = [BidLine(first, _first, 20m, 100m, 4), BidLine(first, _second, 5m, 50m, 4)],
            [second.Id] = [BidLine(second, _first, 15m, 75m, 9)],
        };

        var comparison = Build([_second, _first], [first, second], lines);

        var rows = (List<Dictionary<string, object?>>)comparison["lines"]!;
        Assert.Equal([_first.Id, _second.Id], rows.Select(r => r["rfq_line_id"]));
        var laptop = rows[0];
        Assert.Equal(("Laptop", "5.0000", "15.0000"), (laptop["description"], laptop["quantity"], laptop["best_unit_price"]));
        var offers = (List<Dictionary<string, object?>>)laptop["offers"]!;
        Assert.Equal([second.Id, first.Id], offers.Select(o => o["quote_id"]));
        Assert.Equal((_dear.Id, "15.0000", "75.00", 9), (offers[0]["supplier_id"], offers[0]["unit_price"], offers[0]["line_total"], offers[0]["lead_time_days"]));
        var mouse = rows[1];
        Assert.Equal("5.0000", mouse["best_unit_price"]);
        Assert.Single((List<Dictionary<string, object?>>)mouse["offers"]!);
    }

    [Fact]
    public void Build_HasNoRecommendationWhenNoQuoteCoversEveryLine()
    {
        var quote = Quote(_cheap, 100m, leadTime: 4);
        var lines = new Dictionary<Guid, IReadOnlyList<RfqBidLine>> { [quote.Id] = [BidLine(quote, _first, 10m, 100m, 4)] };

        var comparison = Build([_first, _second], [quote], lines);

        Assert.Null(comparison["recommended_quote_id"]);
    }

    [Fact]
    public void Build_DoesNotCountTheSameLineTwiceAsCoverage()
    {
        var quote = Quote(_cheap, 100m, leadTime: 4);
        var lines = new Dictionary<Guid, IReadOnlyList<RfqBidLine>> { [quote.Id] = [BidLine(quote, _first, 10m, 100m, 4), BidLine(quote, _first, 9m, 90m, 4)] };

        var comparison = Build([_first, _second], [quote], lines);

        var summary = Assert.Single(Quotes(comparison));
        Assert.Equal((2, false), (summary["lines_quoted"], summary["covers_all_lines"]));
    }

    [Fact]
    public void Build_ToleratesAQuoteWithoutLinesAndWithoutAKnownSupplier()
    {
        var quote = Quote(_cheap, 0m, leadTime: null);

        var comparison = RfqLegacyComparisonBuilder.Build(_rfq, [_first], [quote], new Dictionary<Guid, IReadOnlyList<RfqBidLine>>(), new Dictionary<Guid, Supplier>());

        var summary = Assert.Single(Quotes(comparison));
        Assert.Equal((null, null, 0, false, null), (summary["supplier_name"], summary["supplier_rating"], summary["lines_quoted"], summary["covers_all_lines"], summary["lead_time_days"]));
        Assert.Null(comparison["recommended_quote_id"]);
        var offers = (List<Dictionary<string, object?>>)((List<Dictionary<string, object?>>)comparison["lines"]!)[0]["offers"]!;
        Assert.Empty(offers);
    }

    [Fact]
    public void Build_HasNothingToCompareWithoutQuotes()
    {
        var comparison = Build([_first, _second], [], new Dictionary<Guid, IReadOnlyList<RfqBidLine>>());

        Assert.Empty(Quotes(comparison));
        Assert.Null(comparison["recommended_quote_id"]);
        var rows = (List<Dictionary<string, object?>>)comparison["lines"]!;
        Assert.Equal(2, rows.Count);
        Assert.All(rows, row => Assert.Null(row["best_unit_price"]));
    }

    [Fact]
    public void Build_RecommendsAQuoteOfAnRfqWithoutLines()
    {
        var quote = Quote(_cheap, 0m, leadTime: null);

        var comparison = Build([], [quote], new Dictionary<Guid, IReadOnlyList<RfqBidLine>>());

        Assert.Equal(quote.Id, comparison["recommended_quote_id"]);
    }

    [Fact]
    public void Build_RejectsMissingArguments()
    {
        var lines = new List<RfqLine>();
        var quotes = new List<RfqBid>();
        var quoteLines = new Dictionary<Guid, IReadOnlyList<RfqBidLine>>();
        var suppliers = new Dictionary<Guid, Supplier>();

        Assert.Throws<ArgumentNullException>(() => RfqLegacyComparisonBuilder.Build(null!, lines, quotes, quoteLines, suppliers));
        Assert.Throws<ArgumentNullException>(() => RfqLegacyComparisonBuilder.Build(_rfq, null!, quotes, quoteLines, suppliers));
        Assert.Throws<ArgumentNullException>(() => RfqLegacyComparisonBuilder.Build(_rfq, lines, null!, quoteLines, suppliers));
        Assert.Throws<ArgumentNullException>(() => RfqLegacyComparisonBuilder.Build(_rfq, lines, quotes, null!, suppliers));
        Assert.Throws<ArgumentNullException>(() => RfqLegacyComparisonBuilder.Build(_rfq, lines, quotes, quoteLines, null!));
    }

    private static List<Dictionary<string, object?>> Quotes(IReadOnlyDictionary<string, object?> comparison) =>
        (List<Dictionary<string, object?>>)comparison["quotes"]!;

    private static RfqBidLine BidLine(RfqBid quote, RfqLine line, decimal unitPrice, decimal lineTotal, int leadTime)
    {
        var bidLine = new RfqBidLine(quote.Id, line.Id, isNoBid: false, line.Quantity, unitPrice, 0m);
        bidLine.SetPricing(unitPrice, lineTotal, 22m, leadTime, null, null);
        return bidLine;
    }

    private RfqBid Quote(Supplier supplier, decimal total, int? leadTime)
    {
        var quote = new RfqBid(_rfq.Id, supplier.Id, Guid.NewGuid());
        quote.Revise(new RfqBidHeader(null, new DateOnly(2026, 12, 1), new DateOnly(2027, 1, 1), "EUR", 1m, 30, null, 0m, 0m, 0m, 0m, leadTime, InvitationStatuses.BidReceived, null, null, null, null));
        quote.SetTotals(total, total, 0m, total);
        return quote;
    }

    private IReadOnlyDictionary<string, object?> Build(IReadOnlyList<RfqLine> lines, IReadOnlyList<RfqBid> quotes, IReadOnlyDictionary<Guid, IReadOnlyList<RfqBidLine>> quoteLines)
    {
        var suppliers = new Dictionary<Guid, Supplier> { [_cheap.Id] = _cheap, [_dear.Id] = _dear };
        return RfqLegacyComparisonBuilder.Build(_rfq, lines, quotes, quoteLines, suppliers);
    }
}
