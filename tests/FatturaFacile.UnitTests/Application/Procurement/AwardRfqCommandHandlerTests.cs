// <copyright file="AwardRfqCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class AwardRfqCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private Supplier _a = null!;
    private Supplier _b = null!;
    private Rfq _rfq = null!;
    private RfqLine _first = null!;
    private RfqLine _second = null!;

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_AwardsTheWholeBidAndCreatesTheOrder()
    {
        await SeedAsync();
        var bidA = Bid(_a, 90m, 20m);
        var bidB = Bid(_b, 100m, 25m);

        var result = await _harness.Send(new AwardRfqCommand(_rfq.Id) { BidId = bidA.Id });

        var rfq = result.Rfq;
        var order = Assert.Single(result.PurchaseOrders);
        Assert.Equal((RfqStatuses.Awarded, "full", _a.Id, bidA.Id, order.Id), (rfq.Status, rfq.AwardMode, rfq.AwardedSupplierId, rfq.AwardedQuoteId, rfq.PurchaseOrderId));
        Assert.Equal((_harness.Now, _harness.ActingUser), (rfq.AwardedAt, rfq.AwardedByUserId));
        Assert.Equal((_a.Id, _rfq.Id, 2), (order.SupplierId, order.RfqId, order.Lines.Count));
        Assert.Equal((InvitationStatuses.BidAwarded, InvitationStatuses.BidRejected), (bidA.Status, bidB.Status));
        Assert.All(BidLinesOf(bidA), l => Assert.True(l.IsAwarded));
        Assert.All(BidLinesOf(bidB), l => Assert.False(l.IsAwarded));
        Assert.Equal((_a.Id, order.Id), (_first.AwardedSupplierId, _first.GeneratedPurchaseOrderId));
        Assert.Equal((_a.Id, order.Id), (_second.AwardedSupplierId, _second.GeneratedPurchaseOrderId));
        Assert.Equal(InvitationStatuses.AwardedFull, _harness.InvitationOf(_a).Status);
        Assert.Equal(InvitationStatuses.NotAwarded, _harness.InvitationOf(_b).Status);
        Assert.Contains(_harness.Events, e => e.DocumentId == _rfq.Id && string.Equals(e.Name, "awarded", StringComparison.Ordinal));
        Assert.Equal([RfqNoticeKind.Awarded, RfqNoticeKind.Regret], _harness.Notifier.Notices.Select(n => n.Kind).Order());
        var award = _harness.Notifier.Notices.Single(n => n.Kind == RfqNoticeKind.Awarded);
        Assert.Equal((_a.Id, order.PoNumber, false), (award.SupplierId, Assert.Single(award.PurchaseOrderNumbers), award.IsPartialAward));
    }

    [Fact]
    public async Task Handle_FindsTheBidOfTheSupplier()
    {
        await SeedAsync();
        var bidA = Bid(_a, 90m, 20m);
        _ = Bid(_b, 100m, 25m);

        var result = await _harness.Send(new AwardRfqCommand(_rfq.Id) { SupplierId = _a.Id });

        Assert.Equal(bidA.Id, result.Rfq.AwardedQuoteId);
    }

    [Fact]
    public async Task Handle_SplitsTheAwardBetweenSuppliersAndCreatesAnOrderForEach()
    {
        await SeedAsync();
        var bidA = Bid(_a, 90m, 20m);
        var bidB = Bid(_b, 100m, 15m);
        var command = new AwardRfqCommand(_rfq.Id)
        {
            AwardMode = AwardRfqCommand.SplitMode,
            LineAwards = [new RfqLineAward(_first.Id, BidLine(bidA, _first).Id), new RfqLineAward(_second.Id, BidLine(bidB, _second).Id)],
        };

        var result = await _harness.Send(command);

        Assert.Equal("split", result.Rfq.AwardMode);
        Assert.Equal(2, result.PurchaseOrders.Count);
        Assert.Equal(new[] { _a.Id, _b.Id }.Order(), result.PurchaseOrders.Select(o => o.SupplierId).Order());
        Assert.Null(result.Rfq.AwardedSupplierId);
        Assert.Null(result.Rfq.AwardedQuoteId);
        Assert.Null(result.Rfq.PurchaseOrderId);
        Assert.Equal((InvitationStatuses.AwardedPartial, InvitationStatuses.AwardedPartial), (_harness.InvitationOf(_a).Status, _harness.InvitationOf(_b).Status));
        Assert.True(BidLine(bidA, _first).IsAwarded);
        Assert.False(BidLine(bidA, _second).IsAwarded);
        Assert.True(BidLine(bidB, _second).IsAwarded);
        Assert.All(_harness.Notifier.Notices, n => Assert.True(n.IsPartialAward));
        Assert.Equal((InvitationStatuses.BidAwarded, InvitationStatuses.BidAwarded), (bidA.Status, bidB.Status));
    }

    [Fact]
    public async Task Handle_AwardsEveryLineToOneSupplierOfASplitAsAFullAward()
    {
        await SeedAsync();
        var bidA = Bid(_a, 90m, 20m);
        _ = Bid(_b, 100m, 15m);
        var command = new AwardRfqCommand(_rfq.Id)
        {
            AwardMode = AwardRfqCommand.SplitMode,
            LineAwards = [new RfqLineAward(_first.Id, BidLine(bidA, _first).Id), new RfqLineAward(_second.Id, BidLine(bidA, _second).Id)],
        };

        var result = await _harness.Send(command);

        Assert.Equal((_a.Id, bidA.Id), (result.Rfq.AwardedSupplierId, result.Rfq.AwardedQuoteId));
        Assert.Equal(InvitationStatuses.AwardedFull, _harness.InvitationOf(_a).Status);
        Assert.Equal(InvitationStatuses.NotAwarded, _harness.InvitationOf(_b).Status);
    }

    [Fact]
    public async Task Handle_AwardsOnlyTheLinesOfASplitAndCallsTheAwardPartial()
    {
        await SeedAsync();
        var bidA = Bid(_a, 90m, 20m);
        _ = Bid(_b, 100m, 15m);
        var command = new AwardRfqCommand(_rfq.Id)
        {
            AwardMode = AwardRfqCommand.SplitMode,
            LineAwards = [new RfqLineAward(_first.Id, BidLine(bidA, _first).Id)],
        };

        var result = await _harness.Send(command);

        var order = Assert.Single(result.PurchaseOrders);
        Assert.Single(order.Lines);
        Assert.Equal(InvitationStatuses.AwardedPartial, _harness.InvitationOf(_a).Status);
        Assert.Null(_second.AwardedSupplierId);
        Assert.False(BidLine(bidA, _second).IsAwarded);
    }

    [Fact]
    public async Task Handle_PassesTheDeliveryDayAndTheNotesToTheOrder()
    {
        await SeedAsync();
        var bidA = Bid(_a, 90m, 20m);
        var delivery = new DateOnly(2027, 3, 1);

        var result = await _harness.Send(new AwardRfqCommand(_rfq.Id) { BidId = bidA.Id, ExpectedDeliveryDate = delivery, Notes = "  Rush " });

        var order = Assert.Single(result.PurchaseOrders);
        Assert.Equal((delivery, "Rush"), (order.ExpectedDeliveryDate, order.Notes));
    }

    [Fact]
    public async Task Handle_LeavesAnAlreadyRejectedBidRejected()
    {
        await SeedAsync();
        var bidA = Bid(_a, 90m, 20m);
        var bidB = Bid(_b, 100m, 25m, InvitationStatuses.BidRejected);

        _ = await _harness.Send(new AwardRfqCommand(_rfq.Id) { BidId = bidA.Id });

        Assert.Equal(InvitationStatuses.BidRejected, bidB.Status);
    }

    [Fact]
    public async Task Handle_StillAwardsWhenTheMailTransportIsDown()
    {
        await SeedAsync();
        var bidA = Bid(_a, 90m, 20m);
        _harness.Notifier.Fail = true;

        var result = await _harness.Send(new AwardRfqCommand(_rfq.Id) { BidId = bidA.Id });

        Assert.Equal(RfqStatuses.Awarded, result.Rfq.Status);
        Assert.Empty(_harness.Notifier.Notices);
    }

    [Fact]
    public async Task Handle_OrdersTheRequisitionLinesTheRfqWasBuiltFrom()
    {
        _a = _harness.AddOrderableSupplier("SUP-A");
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Approved);
        var source = _harness.AddRequisitionLine(requisition, "Chairs", 10m, 5m);
        var draft = await _harness.Send(new CreateRfqCommand
        {
            Title = "Chairs",
            SubmissionDeadline = _harness.Now.AddDays(10),
            SupplierIds = [_a.Id],
            Lines = [new RfqLineInput { Description = "Chairs", Quantity = 10m, SourceRequisitionLineId = source.Id }],
        });
        _ = await _harness.Send(new PublishRfqCommand(draft.Id));
        _rfq = _harness.TheRfq();
        var line = _harness.Repository<RfqLine>().Items.Single();
        var bid = _harness.AddBid(_rfq, _a, InvitationStatuses.BidSubmittedStatus, new RfqQuote(line, 4m, 3));

        _ = await _harness.Send(new AwardRfqCommand(_rfq.Id) { BidId = bid.Id });

        Assert.Equal((10m, RequisitionLineStatuses.Ordered), (source.QuantityOrdered, source.SourcingStatus));
        Assert.Equal(RequisitionStatuses.Ordered, requisition.Status);
    }

    [Theory]
    [InlineData(RfqStatuses.Draft)]
    [InlineData(RfqStatuses.Awarded)]
    [InlineData(RfqStatuses.Cancelled)]
    [InlineData(RfqStatuses.Expired)]
    public async Task Handle_RefusesAnRfqThatCannotBeAwarded(string status)
    {
        await SeedAsync();
        var bidA = Bid(_a, 90m, 20m);
        ProcurementHarness.SetProperty(_rfq, nameof(Rfq.Status), status);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new AwardRfqCommand(_rfq.Id) { BidId = bidA.Id }));

        Assert.Equal(["status"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RefusesToAwardWhileTheBidsAreSealed()
    {
        await SeedAsync();
        var bidA = Bid(_a, 90m, 20m);
        _rfq.Revise(new RfqHeader(_rfq.Title, _rfq.Description, _rfq.Currency, _rfq.Incoterms, _rfq.EffectiveDeadline(), _rfq.ExpectedDeliveryDate, _rfq.Weights(), SealedBidding: true, _rfq.CostCenterId, _rfq.Notes));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new AwardRfqCommand(_rfq.Id) { BidId = bidA.Id }));

        Assert.Equal(["sealed_bidding"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RefusesABidThatIsNotOnTheRfqAndAwardsNothing()
    {
        await SeedAsync();
        _ = Bid(_a, 90m, 20m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new AwardRfqCommand(_rfq.Id) { BidId = Guid.NewGuid() }));

        Assert.Equal(["bid_id"], error.Errors.Keys);
        Assert.Empty(_harness.Repository<PurchaseOrder>().Items);
        Assert.Equal(RfqStatuses.BiddingOpen, _rfq.Status);
    }

    [Fact]
    public Task Handle_FailsForAnUnknownRfq() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new AwardRfqCommand(Guid.NewGuid())));

    [Fact]
    public async Task Handle_RejectsAMissingRequest()
    {
        var handler = _harness.Handler<AwardRfqCommand, AwardRfqResult>();

        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    private RfqBid Bid(Supplier supplier, decimal firstPrice, decimal secondPrice, string status = InvitationStatuses.BidSubmittedStatus) =>
        _harness.AddBid(_rfq, supplier, status, new RfqQuote(_first, firstPrice, 5), new RfqQuote(_second, secondPrice, 5));

    private RfqBidLine BidLine(RfqBid bid, RfqLine line) =>
        _harness.Repository<RfqBidLine>().Items.Single(l => l.SupplierQuoteId == bid.Id && l.RfqLineId == line.Id);

    private List<RfqBidLine> BidLinesOf(RfqBid bid) =>
        [.. _harness.Repository<RfqBidLine>().Items.Where(l => l.SupplierQuoteId == bid.Id)];

    private void AddEmail(Supplier supplier) =>
        _harness.Repository<Contact>().Items.Single(c => c.Id == supplier.Id).SetChannels(supplier.SupplierCode.ToLowerInvariant() + "@acme.test", null);

    private async Task SeedAsync()
    {
        _a = _harness.AddOrderableSupplier("SUP-A");
        _b = _harness.AddOrderableSupplier("SUP-B");
        AddEmail(_a);
        AddEmail(_b);
        _rfq = await _harness.PublishRfqAsync(_a, _b);
        _first = _harness.Repository<RfqLine>().Items.Single();
        _second = _harness.AddRfqLine(_rfq);

        // Publishing invited the suppliers: the tests look at the award notices only.
        _harness.Notifier.Notices.Clear();
    }
}
