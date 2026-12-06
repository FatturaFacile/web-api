// <copyright file="RfqAwardPlannerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RfqAwardPlannerTests
{
    private static readonly DateOnly Today = new(2026, 12, 1);

    private readonly Guid _rfq = Guid.NewGuid();
    private readonly RfqLine _first;
    private readonly RfqLine _second;
    private readonly RfqBid _cheap;
    private readonly RfqBid _dear;
    private readonly RfqBidLine _cheapFirst;
    private readonly RfqBidLine _cheapSecond;
    private readonly RfqBidLine _dearFirst;
    private readonly RfqBidLine _dearSecondNoBid;
    private readonly RfqAwardSnapshot _snapshot;

    public RfqAwardPlannerTests()
    {
        _first = new RfqLine(_rfq, 1, "One", 5m);
        _second = new RfqLine(_rfq, 2, "Two", 5m);
        _cheap = new RfqBid(_rfq, Guid.NewGuid(), Guid.NewGuid());
        _dear = new RfqBid(_rfq, Guid.NewGuid(), Guid.NewGuid());
        _cheapFirst = new RfqBidLine(_cheap.Id, _first.Id, isNoBid: false, 5m, 10m, 0m);
        _cheapSecond = new RfqBidLine(_cheap.Id, _second.Id, isNoBid: false, 5m, 10m, 0m);
        _dearFirst = new RfqBidLine(_dear.Id, _first.Id, isNoBid: false, 5m, 12m, 0m);
        _dearSecondNoBid = new RfqBidLine(_dear.Id, _second.Id, isNoBid: true, 0m, 0m, 0m);
        _snapshot = new RfqAwardSnapshot(
            [_first, _second],
            [_cheap, _dear],
            new Dictionary<Guid, IReadOnlyList<RfqBidLine>>
            {
                [_cheap.Id] = [_cheapFirst, _cheapSecond],
                [_dear.Id] = [_dearFirst, _dearSecondNoBid],
            });
    }

    [Fact]
    public void Plan_Full_AwardsEveryQuotedLineOfTheChosenBid()
    {
        var items = RfqAwardPlanner.Plan(new AwardRfqCommand(_rfq) { BidId = _cheap.Id }, _snapshot, Today);

        Assert.Equal([_first.Id, _second.Id], items.Select(i => i.RfqLine.Id));
        Assert.All(items, item => Assert.Same(_cheap, item.Bid));
    }

    [Fact]
    public void Plan_Full_SkipsTheNoBidLines()
    {
        var items = RfqAwardPlanner.Plan(new AwardRfqCommand(_rfq) { BidId = _dear.Id }, _snapshot, Today);

        var item = Assert.Single(items);
        Assert.Same(_dearFirst, item.BidLine);
    }

    [Fact]
    public void Plan_Full_FindsTheLastBidOfTheSupplier()
    {
        var items = RfqAwardPlanner.Plan(new AwardRfqCommand(_rfq) { SupplierId = _dear.SupplierId }, _snapshot, Today);

        Assert.Same(_dear, items[0].Bid);
    }

    [Fact]
    public void Plan_Full_RejectsAnUnknownBidOrSupplier()
    {
        var byBid = Assert.Throws<RequestValidationException>(() => RfqAwardPlanner.Plan(new AwardRfqCommand(_rfq) { BidId = Guid.NewGuid() }, _snapshot, Today));
        var bySupplier = Assert.Throws<RequestValidationException>(() => RfqAwardPlanner.Plan(new AwardRfqCommand(_rfq) { SupplierId = Guid.NewGuid() }, _snapshot, Today));

        Assert.Equal(["bid_id"], byBid.Errors.Keys);
        Assert.Equal(["bid_id"], bySupplier.Errors.Keys);
    }

    [Fact]
    public void Plan_Full_RejectsAnExpiredBid()
    {
        _cheap.Revise(Header(validUntil: Today.AddDays(-1)));

        var error = Assert.Throws<RequestValidationException>(() => RfqAwardPlanner.Plan(new AwardRfqCommand(_rfq) { BidId = _cheap.Id }, _snapshot, Today));

        Assert.Equal(["bid_id"], error.Errors.Keys);
    }

    [Fact]
    public void Plan_Full_AcceptsABidThatExpiresToday()
    {
        _cheap.Revise(Header(validUntil: Today));

        var items = RfqAwardPlanner.Plan(new AwardRfqCommand(_rfq) { BidId = _cheap.Id }, _snapshot, Today);

        Assert.Equal(2, items.Count);
    }

    [Fact]
    public void Plan_Full_RejectsABidWithoutQuotedLines()
    {
        var empty = new RfqBid(_rfq, Guid.NewGuid(), Guid.NewGuid());
        var snapshot = new RfqAwardSnapshot([_first], [empty], new Dictionary<Guid, IReadOnlyList<RfqBidLine>>());

        var error = Assert.Throws<RequestValidationException>(() => RfqAwardPlanner.Plan(new AwardRfqCommand(_rfq) { BidId = empty.Id }, snapshot, Today));

        Assert.Equal(["bid_id"], error.Errors.Keys);
    }

    [Fact]
    public void Plan_Split_AllocatesEachLineToTheChosenBidLine()
    {
        var command = new AwardRfqCommand(_rfq)
        {
            AwardMode = "split",
            LineAwards = [new RfqLineAward(_first.Id, _dearFirst.Id), new RfqLineAward(_second.Id, _cheapSecond.Id)],
        };

        var items = RfqAwardPlanner.Plan(command, _snapshot, Today);

        Assert.Equal([_dear.Id, _cheap.Id], items.Select(i => i.Bid.Id));
    }

    [Fact]
    public void Plan_Split_RejectsAnEmptyAllocationList()
    {
        var error = Assert.Throws<RequestValidationException>(() => RfqAwardPlanner.Plan(new AwardRfqCommand(_rfq) { AwardMode = "split" }, _snapshot, Today));

        Assert.Equal(["line_awards"], error.Errors.Keys);
    }

    [Fact]
    public void Plan_Split_RejectsADuplicateLine()
    {
        var command = new AwardRfqCommand(_rfq)
        {
            AwardMode = "split",
            LineAwards = [new RfqLineAward(_first.Id, _dearFirst.Id), new RfqLineAward(_first.Id, _cheapFirst.Id)],
        };

        var error = Assert.Throws<RequestValidationException>(() => RfqAwardPlanner.Plan(command, _snapshot, Today));

        Assert.Equal(["line_awards.1.rfq_line_id"], error.Errors.Keys);
    }

    [Fact]
    public void Plan_Split_RejectsALineOfAnotherRfq()
    {
        var command = new AwardRfqCommand(_rfq) { AwardMode = "split", LineAwards = [new RfqLineAward(Guid.NewGuid(), _cheapFirst.Id)] };

        var error = Assert.Throws<RequestValidationException>(() => RfqAwardPlanner.Plan(command, _snapshot, Today));

        Assert.Equal(["line_awards.0.rfq_line_id"], error.Errors.Keys);
    }

    [Fact]
    public void Plan_Split_RejectsAnUnknownBidLine()
    {
        var command = new AwardRfqCommand(_rfq) { AwardMode = "split", LineAwards = [new RfqLineAward(_first.Id, Guid.NewGuid())] };

        var error = Assert.Throws<RequestValidationException>(() => RfqAwardPlanner.Plan(command, _snapshot, Today));

        Assert.Equal(["line_awards.0.supplier_bid_line_id"], error.Errors.Keys);
    }

    [Fact]
    public void Plan_Split_RejectsABidLineThatQuotesAnotherLine()
    {
        var command = new AwardRfqCommand(_rfq) { AwardMode = "split", LineAwards = [new RfqLineAward(_first.Id, _cheapSecond.Id)] };

        var error = Assert.Throws<RequestValidationException>(() => RfqAwardPlanner.Plan(command, _snapshot, Today));

        Assert.Equal(["line_awards.0.supplier_bid_line_id"], error.Errors.Keys);
    }

    [Fact]
    public void Plan_Split_RejectsANoBidLine()
    {
        var command = new AwardRfqCommand(_rfq) { AwardMode = "split", LineAwards = [new RfqLineAward(_second.Id, _dearSecondNoBid.Id)] };

        var error = Assert.Throws<RequestValidationException>(() => RfqAwardPlanner.Plan(command, _snapshot, Today));

        Assert.Equal(["line_awards.0.supplier_bid_line_id"], error.Errors.Keys);
    }

    [Fact]
    public void Plan_Split_RejectsAnExpiredBid()
    {
        _cheap.Revise(Header(validUntil: Today.AddDays(-2)));
        var command = new AwardRfqCommand(_rfq) { AwardMode = "split", LineAwards = [new RfqLineAward(_first.Id, _cheapFirst.Id)] };

        var error = Assert.Throws<RequestValidationException>(() => RfqAwardPlanner.Plan(command, _snapshot, Today));

        Assert.Equal(["bid_id"], error.Errors.Keys);
    }

    [Fact]
    public void Plan_RejectsMissingArguments()
    {
        Assert.Throws<ArgumentNullException>(() => RfqAwardPlanner.Plan(null!, _snapshot, Today));
        Assert.Throws<ArgumentNullException>(() => RfqAwardPlanner.Plan(new AwardRfqCommand(_rfq), null!, Today));
    }

    private static RfqBidHeader Header(DateOnly validUntil) => new(
        QuoteReference: null,
        QuoteDate: Today,
        ValidUntil: validUntil,
        Currency: "EUR",
        ExchangeRateToRfq: 1m,
        PaymentTermsDays: 0,
        Incoterms: null,
        ShippingCost: 0m,
        CustomsDutyPercent: 0m,
        InsuranceCost: 0m,
        OtherLandedCharges: 0m,
        LeadTimeDays: null,
        Status: InvitationStatuses.BidSubmittedStatus,
        Notes: null,
        IpAddress: null,
        UserAgent: null,
        SubmittedAt: null);
}
