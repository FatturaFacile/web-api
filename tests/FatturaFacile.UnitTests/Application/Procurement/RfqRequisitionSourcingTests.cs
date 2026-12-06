// <copyright file="RfqRequisitionSourcingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RfqRequisitionSourcingTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public void QuantitiesOf_SumsTheQuantityByRequisitionLineAndSkipsTheFreeLines()
    {
        var requisitionLine = Guid.NewGuid();
        var other = Guid.NewGuid();
        var rfq = Guid.NewGuid();

        var quantities = RfqRequisitionSourcing.QuantitiesOf([Line(rfq, 1, 2m, requisitionLine), Line(rfq, 2, 3m, requisitionLine), Line(rfq, 3, 4m, other), Line(rfq, 4, 9m, null)]);

        Assert.Equal(2, quantities.Count);
        Assert.Equal((5m, 4m), (quantities[requisitionLine], quantities[other]));
    }

    [Fact]
    public void QuantitiesOf_RejectsMissingLines() =>
        Assert.Throws<ArgumentNullException>(() => RfqRequisitionSourcing.QuantitiesOf(null!));

    [Fact]
    public async Task QuotableLinesAsync_ListsTheOpenLinesOfAnApprovedRequisition()
    {
        var costCenter = Guid.NewGuid();
        var supplier = _harness.AddSupplier();
        var catalog = _harness.AddCatalog(supplier.Id, configure: c => c.SetInternalSku("SKU-1"));
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Approved, currency: "chf", costCenter: costCenter);
        var line = _harness.AddRequisitionLine(requisition, "Chairs", 10m, 5m, l => l.SetDetails(new RequisitionLineDetails(RequisitionLineStatuses.CatalogItem, null, catalog.Id, null, "BOX", 5.12345m, 51.23m, null, null)));
        _ = _harness.AddRequisitionLine(requisition, "Tables", 4m, 20m);

        var lines = await Sourcing().QuotableLinesAsync([requisition.Id], null, CancellationToken.None);

        Assert.Equal(2, lines.Count);
        var first = lines[0];
        Assert.Equal((line.Id, requisition.Id, requisition.RequisitionNumber, "CHF", costCenter), (first.Id, first.PurchaseRequisitionId, first.RequisitionNumber, first.Currency, first.CostCenterId));
        Assert.Equal(("SKU-1", "Chairs", 10m, "BOX", 5.1235m), (first.InternalSku, first.Description, first.RemainingQuantity, first.Uom, first.EstimatedUnitPrice));
        Assert.Equal(requisition.RequestedDeliveryDate, first.RequiredByDate);
        Assert.Null(lines[1].InternalSku);
        Assert.Equal("Tables", lines[1].Description);
    }

    [Fact]
    public async Task QuotableLinesAsync_AcceptsARequisitionThatIsAlreadyInSourcing()
    {
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Sourcing);
        _ = _harness.AddRequisitionLine(requisition);

        var lines = await Sourcing().QuotableLinesAsync([requisition.Id], null, CancellationToken.None);

        Assert.Single(lines);
    }

    [Fact]
    public async Task QuotableLinesAsync_SubtractsWhatWasQuotedOrderedOrConverted()
    {
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Approved);
        _ = _harness.AddRequisitionLine(requisition, "Quoted", 10m, 1m, l => l.LockForRfq(4m));
        _ = _harness.AddRequisitionLine(requisition, "Converted", 10m, 1m, l => l.AddConverted(7m, ordered: false));
        _ = _harness.AddRequisitionLine(requisition, "Ordered", 10m, 1m, l => l.AddConverted(10m, ordered: true));
        _ = _harness.AddRequisitionLine(requisition, "Exhausted", 10m, 1m, l => l.LockForRfq(10m));

        var lines = await Sourcing().QuotableLinesAsync([requisition.Id], null, CancellationToken.None);

        Assert.Equal([("Quoted", 6m), ("Converted", 3m)], lines.Select(l => (l.Description, l.RemainingQuantity)));
    }

    [Fact]
    public async Task QuotableLinesAsync_TakesOnlyTheRequestedLines()
    {
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Approved);
        var wanted = _harness.AddRequisitionLine(requisition, "Wanted");
        _ = _harness.AddRequisitionLine(requisition, "Skipped");

        var lines = await Sourcing().QuotableLinesAsync([requisition.Id], [wanted.Id], CancellationToken.None);

        Assert.Equal(wanted.Id, Assert.Single(lines).Id);
    }

    [Fact]
    public async Task QuotableLinesAsync_ReadsTheRequisitionsOneByOneWithoutRepeatingThem()
    {
        var first = _harness.AddRequisition(status: RequisitionStatuses.Approved);
        var second = _harness.AddRequisition(status: RequisitionStatuses.Approved);
        _ = _harness.AddRequisitionLine(first, "B-first");
        _ = _harness.AddRequisitionLine(second, "A-second");

        var lines = await Sourcing().QuotableLinesAsync([second.Id, first.Id, second.Id], null, CancellationToken.None);

        Assert.Equal(["A-second", "B-first"], lines.Select(l => l.Description));
    }

    [Fact]
    public async Task QuotableLinesAsync_RejectsAnUnknownRequisition()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Sourcing().QuotableLinesAsync([Guid.NewGuid()], null, CancellationToken.None));

        Assert.Equal(["purchase_requisition_ids"], error.Errors.Keys);
    }

    [Theory]
    [InlineData(RequisitionStatuses.Draft)]
    [InlineData(RequisitionStatuses.PendingApproval)]
    [InlineData(RequisitionStatuses.Cancelled)]
    public async Task QuotableLinesAsync_RejectsARequisitionThatIsNotApproved(string status)
    {
        var requisition = _harness.AddRequisition(status: status);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Sourcing().QuotableLinesAsync([requisition.Id], null, CancellationToken.None));

        Assert.Equal(["purchase_requisition_ids"], error.Errors.Keys);
    }

    [Fact]
    public async Task QuotableLinesAsync_RejectsAnExhaustedLineThatWasRequested()
    {
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Approved);
        var exhausted = _harness.AddRequisitionLine(requisition, "Exhausted", 10m, 1m, l => l.LockForRfq(10m));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Sourcing().QuotableLinesAsync([requisition.Id], [exhausted.Id], CancellationToken.None));

        Assert.Equal(["line_ids"], error.Errors.Keys);
    }

    [Fact]
    public async Task QuotableLinesAsync_RejectsARequestedLineOfAnotherRequisition()
    {
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Approved);
        _ = _harness.AddRequisitionLine(requisition);
        var foreign = Guid.NewGuid();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Sourcing().QuotableLinesAsync([requisition.Id], [foreign], CancellationToken.None));

        Assert.Equal(["line_ids"], error.Errors.Keys);
    }

    [Fact]
    public Task QuotableLinesAsync_RejectsAMissingList() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Sourcing().QuotableLinesAsync(null!, null, CancellationToken.None));

    [Fact]
    public async Task LockAsync_BooksTheQuantityAndMovesAnApprovedRequisitionToSourcing()
    {
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Approved);
        var line = _harness.AddRequisitionLine(requisition, quantity: 10m);

        await Sourcing().LockAsync(new Dictionary<Guid, decimal> { [line.Id] = 4m }, CancellationToken.None);

        Assert.Equal((4m, RequisitionLineStatuses.InQuotation), (line.QuantityQuoted, line.SourcingStatus));
        Assert.Equal(RequisitionStatuses.Sourcing, requisition.Status);
    }

    [Fact]
    public async Task LockAsync_LeavesARequisitionThatIsNotApprovedWhereItIs()
    {
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.PartiallyConverted);
        var line = _harness.AddRequisitionLine(requisition, quantity: 10m);

        await Sourcing().LockAsync(new Dictionary<Guid, decimal> { [line.Id] = 2m }, CancellationToken.None);

        Assert.Equal(2m, line.QuantityQuoted);
        Assert.Equal(RequisitionStatuses.PartiallyConverted, requisition.Status);
    }

    [Fact]
    public async Task LockAsync_AcceptsTheWholeQuantity()
    {
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Approved);
        var line = _harness.AddRequisitionLine(requisition, quantity: 10m);

        await Sourcing().LockAsync(new Dictionary<Guid, decimal> { [line.Id] = 10m }, CancellationToken.None);

        Assert.Equal(10m, line.QuantityQuoted);
    }

    [Fact]
    public async Task LockAsync_DoesNothingForAnEmptyBooking()
    {
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Approved);

        await Sourcing().LockAsync(new Dictionary<Guid, decimal>(), CancellationToken.None);

        Assert.Equal(RequisitionStatuses.Approved, requisition.Status);
    }

    [Fact]
    public async Task LockAsync_RejectsAnUnknownLine()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Sourcing().LockAsync(new Dictionary<Guid, decimal> { [Guid.NewGuid()] = 1m }, CancellationToken.None));

        Assert.Equal(["lines"], error.Errors.Keys);
    }

    [Fact]
    public async Task LockAsync_RejectsMoreThanTheUnquotedQuantity()
    {
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Approved);
        var line = _harness.AddRequisitionLine(requisition, quantity: 10m, configure: l => l.LockForRfq(6m));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Sourcing().LockAsync(new Dictionary<Guid, decimal> { [line.Id] = 5m }, CancellationToken.None));

        Assert.Equal(["lines"], error.Errors.Keys);
        Assert.Equal(6m, line.QuantityQuoted);
    }

    [Fact]
    public Task LockAsync_RejectsMissingQuantities() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Sourcing().LockAsync(null!, CancellationToken.None));

    [Fact]
    public async Task ReleaseAsync_GivesTheQuantityBackAndReopensTheRequisition()
    {
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Approved);
        var line = _harness.AddRequisitionLine(requisition, quantity: 10m);
        var rfq = AddRfq(RfqStatuses.BiddingOpen);
        await Sourcing().LockAsync(new Dictionary<Guid, decimal> { [line.Id] = 10m }, CancellationToken.None);
        _harness.UnitOfWork.Invocations.Clear();

        await Sourcing().ReleaseAsync(new Dictionary<Guid, decimal> { [line.Id] = 10m }, rfq.Id, CancellationToken.None);

        Assert.Equal((0m, RequisitionLineStatuses.Open), (line.QuantityQuoted, line.SourcingStatus));
        Assert.Equal(RequisitionStatuses.Approved, requisition.Status);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ReleaseAsync_KeepsTheRequisitionInSourcingWhileALineIsStillQuoted()
    {
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Sourcing);
        var line = _harness.AddRequisitionLine(requisition, quantity: 10m, configure: l => l.LockForRfq(10m));

        await Sourcing().ReleaseAsync(new Dictionary<Guid, decimal> { [line.Id] = 4m }, Guid.NewGuid(), CancellationToken.None);

        Assert.Equal((6m, RequisitionLineStatuses.InQuotation), (line.QuantityQuoted, line.SourcingStatus));
        Assert.Equal(RequisitionStatuses.Sourcing, requisition.Status);
    }

    [Fact]
    public async Task ReleaseAsync_KeepsTheRequisitionInSourcingWhileAnotherRfqIsActive()
    {
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Sourcing);
        var released = _harness.AddRequisitionLine(requisition, quantity: 10m, configure: l => l.LockForRfq(10m));
        var other = _harness.AddRequisitionLine(requisition, "Other", 10m);
        var current = AddRfq(RfqStatuses.BiddingOpen);
        var sibling = AddRfq(RfqStatuses.BiddingOpen);
        AddRfqLine(current, released.Id);
        AddRfqLine(sibling, other.Id);

        await Sourcing().ReleaseAsync(new Dictionary<Guid, decimal> { [released.Id] = 10m }, current.Id, CancellationToken.None);

        Assert.Equal(RequisitionStatuses.Sourcing, requisition.Status);
    }

    [Theory]
    [InlineData(RfqStatuses.Cancelled)]
    [InlineData(RfqStatuses.Expired)]
    public async Task ReleaseAsync_ReopensTheRequisitionWhenTheOtherRfqIsDead(string status)
    {
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Sourcing);
        var released = _harness.AddRequisitionLine(requisition, quantity: 10m, configure: l => l.LockForRfq(10m));
        var other = _harness.AddRequisitionLine(requisition, "Other", 10m);
        var current = AddRfq(RfqStatuses.BiddingOpen);
        var sibling = AddRfq(status);
        AddRfqLine(current, released.Id);
        AddRfqLine(sibling, other.Id);

        await Sourcing().ReleaseAsync(new Dictionary<Guid, decimal> { [released.Id] = 10m }, current.Id, CancellationToken.None);

        Assert.Equal(RequisitionStatuses.Approved, requisition.Status);
    }

    [Fact]
    public async Task ReleaseAsync_LeavesARequisitionThatIsNotInSourcingAlone()
    {
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.PartiallyConverted);
        var line = _harness.AddRequisitionLine(requisition, quantity: 10m, configure: l => l.LockForRfq(5m));

        await Sourcing().ReleaseAsync(new Dictionary<Guid, decimal> { [line.Id] = 5m }, null, CancellationToken.None);

        Assert.Equal(RequisitionStatuses.PartiallyConverted, requisition.Status);
    }

    [Fact]
    public async Task ReleaseAsync_DoesNothingForAnEmptyRelease()
    {
        await Sourcing().ReleaseAsync(new Dictionary<Guid, decimal>(), null, CancellationToken.None);

        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public Task ReleaseAsync_RejectsMissingQuantities() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Sourcing().ReleaseAsync(null!, null, CancellationToken.None));

    [Fact]
    public async Task ReopenAsync_MovesARequisitionInSourcingBackToApproved()
    {
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Sourcing);

        await Sourcing().ReopenAsync(requisition.Id, CancellationToken.None);

        Assert.Equal(RequisitionStatuses.Approved, requisition.Status);
    }

    [Fact]
    public async Task ReopenAsync_IgnoresARequisitionThatIsNotInSourcingOrDoesNotExist()
    {
        var approved = _harness.AddRequisition(status: RequisitionStatuses.Ordered);

        await Sourcing().ReopenAsync(approved.Id, CancellationToken.None);
        await Sourcing().ReopenAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Equal(RequisitionStatuses.Ordered, approved.Status);
    }

    [Fact]
    public async Task MarkOrderedAsync_OrdersTheAwardedLinesAndTheRequisitionOnceEveryLineIsOrdered()
    {
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Sourcing);
        var first = _harness.AddRequisitionLine(requisition, "First", 10m, configure: l => l.LockForRfq(6m));
        var second = _harness.AddRequisitionLine(requisition, "Second", 10m, configure: l => l.LockForRfq(4m));
        var rfq = AddRfq(RfqStatuses.BiddingOpen);
        var awardedFirst = AddRfqLine(rfq, first.Id, 6m);
        var awardedSecond = AddRfqLine(rfq, second.Id, 4m);
        awardedFirst.Award(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        awardedSecond.Award(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        await Sourcing().MarkOrderedAsync(rfq, CancellationToken.None);

        Assert.Equal((6m, RequisitionLineStatuses.Ordered), (first.QuantityOrdered, first.SourcingStatus));
        Assert.Equal((4m, RequisitionLineStatuses.Ordered), (second.QuantityOrdered, second.SourcingStatus));
        Assert.Equal(RequisitionStatuses.Ordered, requisition.Status);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task MarkOrderedAsync_LeavesTheRequisitionOpenWhileALineIsNotOrdered()
    {
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Sourcing);
        var awarded = _harness.AddRequisitionLine(requisition, "Awarded", 10m);
        var pending = _harness.AddRequisitionLine(requisition, "Pending", 10m);
        var unawarded = _harness.AddRequisitionLine(requisition, "Unawarded", 10m);
        var rfq = AddRfq(RfqStatuses.BiddingOpen);
        AddRfqLine(rfq, awarded.Id, 3m).Award(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        AddRfqLine(rfq, unawarded.Id, 3m);

        await Sourcing().MarkOrderedAsync(rfq, CancellationToken.None);

        Assert.Equal(3m, awarded.QuantityOrdered);
        Assert.Equal(0m, unawarded.QuantityOrdered);
        Assert.Equal(RequisitionLineStatuses.Open, pending.SourcingStatus);
        Assert.Equal(RequisitionStatuses.Sourcing, requisition.Status);
    }

    [Fact]
    public async Task MarkOrderedAsync_SkipsALineWhoseRequisitionLineIsGone()
    {
        var rfq = AddRfq(RfqStatuses.BiddingOpen);
        AddRfqLine(rfq, Guid.NewGuid(), 3m).Award(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        await Sourcing().MarkOrderedAsync(rfq, CancellationToken.None);

        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task MarkOrderedAsync_OrdersTheWholeRequisitionOfAnRfqWithoutLinkedLines()
    {
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Sourcing);
        var first = _harness.AddRequisitionLine(requisition, "First", 10m);
        var second = _harness.AddRequisitionLine(requisition, "Second", 5m);
        var rfq = AddRfq(RfqStatuses.BiddingOpen);
        rfq.SetOrigin(requisition.Id, null);

        await Sourcing().MarkOrderedAsync(rfq, CancellationToken.None);

        Assert.Equal(RequisitionStatuses.Ordered, requisition.Status);
        Assert.Equal((10m, 5m), (first.QuantityOrdered, second.QuantityOrdered));
        Assert.Equal(RequisitionLineStatuses.Ordered, first.SourcingStatus);
    }

    [Fact]
    public async Task MarkOrderedAsync_DoesNothingForAnRfqWithoutRequisition()
    {
        var rfq = AddRfq(RfqStatuses.BiddingOpen);
        var untouched = _harness.AddRequisition(status: RequisitionStatuses.Sourcing);

        await Sourcing().MarkOrderedAsync(rfq, CancellationToken.None);

        Assert.Equal(RequisitionStatuses.Sourcing, untouched.Status);
    }

    [Fact]
    public async Task MarkOrderedAsync_DoesNothingWhenTheRequisitionOfTheRfqIsGone()
    {
        var rfq = AddRfq(RfqStatuses.BiddingOpen);
        rfq.SetOrigin(Guid.NewGuid(), null);

        await Sourcing().MarkOrderedAsync(rfq, CancellationToken.None);

        Assert.Empty(_harness.Repository<PurchaseRequisition>().Items);
    }

    [Fact]
    public Task MarkOrderedAsync_RejectsAMissingRfq() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Sourcing().MarkOrderedAsync(null!, CancellationToken.None));

    private static RfqLine Line(Guid rfqId, int number, decimal quantity, Guid? requisitionLineId)
    {
        var line = new RfqLine(rfqId, number, "Line " + number.ToString(System.Globalization.CultureInfo.InvariantCulture), quantity);
        line.SetDetails(new RfqLineDetails(requisitionLineId, null, null, null, null, "PCS", null, null));
        return line;
    }

    private RfqRequisitionSourcing Sourcing() => _harness.Service<RfqRequisitionSourcing>();

    private Rfq AddRfq(string status)
    {
        var rfq = new Rfq("RFQ-" + (_harness.Repository<Rfq>().Items.Count + 1).ToString(System.Globalization.CultureInfo.InvariantCulture), "Tender");
        rfq.AssignTenant(_harness.Tenant);
        ProcurementHarness.SetProperty(rfq, nameof(Rfq.Status), status);
        _harness.Repository<Rfq>().Items.Add(rfq);
        return rfq;
    }

    private RfqLine AddRfqLine(Rfq rfq, Guid requisitionLineId, decimal quantity = 1m)
    {
        var line = Line(rfq.Id, _harness.Repository<RfqLine>().Items.Count + 1, quantity, requisitionLineId);
        _harness.Repository<RfqLine>().Items.Add(line);
        return line;
    }
}
