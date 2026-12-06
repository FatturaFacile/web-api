// <copyright file="RequisitionRfqConverterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class RequisitionRfqConverterTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Create_WritesADraftRfqForTheBuyerWithItsLinesAndInvitations()
    {
        var supplier = _harness.AddOrderableSupplier();
        var requisition = Approved();
        var line = _harness.AddRequisitionLine(requisition, "Chairs", 10m, 5m);

        var (document, rfq) = await ConvertAsync([new ConversionItem(line.Id, 4m)], new ConvertRequisitionsCommand { SupplierIds = [supplier.Id], Notes = "Rush" });

        Assert.Equal(("RFQ-2026-0001", RfqStatuses.Draft, "EUR", "Rush"), (document.Number, rfq.Status, rfq.Currency, rfq.Notes));
        Assert.Equal((requisition.Id, _harness.ActingUser, "RFQ from " + requisition.RequisitionNumber), (rfq.PurchaseRequisitionId, rfq.BuyerUserId, rfq.Title));
        var rfqLine = Assert.Single(_harness.Repository<RfqLine>().Items);
        Assert.Equal(("Chairs", 4m, "PCS", 5m, line.Id), (rfqLine.Description, rfqLine.Quantity, rfqLine.Uom, rfqLine.TargetUnitPrice, rfqLine.PurchaseRequisitionLineId));
        Assert.Equal("Source PR: " + requisition.RequisitionNumber, rfqLine.TechnicalSpecifications);
        Assert.Equal([rfqLine.Id], document.LineIds);
        Assert.Equal(supplier.Id, Assert.Single(_harness.Repository<RfqInvitation>().Items).SupplierId);
        var (type, id, name, _) = Assert.Single(_harness.Events);
        Assert.Equal((DocumentTypes.Rfq, rfq.Id, "created"), (type, id, name));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_ASingleSupplierIdIsInvitedAndAGivenTitleIsTrimmed()
    {
        var supplier = _harness.AddOrderableSupplier();
        var line = _harness.AddRequisitionLine(Approved());

        var (_, rfq) = await ConvertAsync([new ConversionItem(line.Id, 1m)], new ConvertRequisitionsCommand { SupplierId = supplier.Id, Title = "  Office chairs  " });

        Assert.Equal("Office chairs", rfq.Title);
        Assert.Equal(supplier.Id, Assert.Single(_harness.Repository<RfqInvitation>().Items).SupplierId);
    }

    [Fact]
    public async Task Create_WithoutASupplierTheFirstActiveOneIsInvitedAndSeveralRequisitionsGiveNoOrigin()
    {
        var supplier = _harness.AddOrderableSupplier();
        var first = _harness.AddRequisitionLine(Approved(), "A");
        var second = _harness.AddRequisitionLine(Approved(), "B");

        var (_, rfq) = await ConvertAsync([new ConversionItem(first.Id, 1m), new ConversionItem(second.Id, 1m)], new ConvertRequisitionsCommand());

        Assert.Null(rfq.PurchaseRequisitionId);
        Assert.StartsWith("RFQ from PR-", rfq.Title, StringComparison.Ordinal);
        Assert.Contains(", PR-", rfq.Title, StringComparison.Ordinal);
        Assert.Equal(supplier.Id, Assert.Single(_harness.Repository<RfqInvitation>().Items).SupplierId);
    }

    [Fact]
    public async Task Create_TheDeadlineDefaultsToTheEndOfTheDayTwoWeeksAhead()
    {
        _ = _harness.AddOrderableSupplier();
        var line = _harness.AddRequisitionLine(Approved());

        var (_, rfq) = await ConvertAsync([new ConversionItem(line.Id, 1m)], new ConvertRequisitionsCommand());

        Assert.Equal(new DateTime(2026, 12, 15, 23, 59, 59, DateTimeKind.Utc), rfq.SubmissionDeadline);
    }

    [Fact]
    public async Task Create_ADateOnlyDeadlineMovesToTheEndOfThatDayAndAnInstantIsKept()
    {
        _ = _harness.AddOrderableSupplier();
        var line = _harness.AddRequisitionLine(Approved());
        var instant = new DateTime(2026, 12, 20, 9, 30, 0, DateTimeKind.Utc);

        var (_, dateOnly) = await ConvertAsync([new ConversionItem(line.Id, 1m)], new ConvertRequisitionsCommand { SubmissionDeadline = new DateTime(2026, 12, 24, 0, 0, 0, DateTimeKind.Utc), ExpectedDeliveryDate = new DateOnly(2027, 2, 1) });
        var (_, exact) = await ConvertAsync([new ConversionItem(line.Id, 1m)], new ConvertRequisitionsCommand { SubmissionDeadline = instant });

        Assert.Equal(new DateTime(2026, 12, 24, 23, 59, 59, DateTimeKind.Utc), dateOnly.SubmissionDeadline);
        Assert.Equal(new DateOnly(2027, 2, 1), dateOnly.ExpectedDeliveryDate);
        Assert.Equal(instant, exact.SubmissionDeadline);
    }

    [Fact]
    public async Task Create_TheLineTakesTheCatalogItemAsSkuAndOnlyAPositivePriceAsTarget()
    {
        _ = _harness.AddOrderableSupplier();
        var catalog = Guid.NewGuid();
        var requisition = Approved();
        var priced = _harness.AddRequisitionLine(requisition, "Priced", 1m, 3m, l => l.SetDetails(new RequisitionLineDetails(RequisitionLineStatuses.CatalogItem, catalog, null, null, "BOX", 3m, 3m, null, null)));
        var free = _harness.AddRequisitionLine(requisition, "Free", 1m, 0m);

        var (_, rfq) = await ConvertAsync([new ConversionItem(priced.Id, 1m), new ConversionItem(free.Id, 1m)], new ConvertRequisitionsCommand());

        var lines = _harness.Repository<RfqLine>().Items.Where(l => l.RfqId == rfq.Id).OrderBy(l => l.LineNumber).ToList();
        Assert.Equal([catalog.ToString(), null], lines.Select(l => l.InternalSku));
        Assert.Equal([3m, null], lines.Select(l => l.TargetUnitPrice));
        Assert.Equal(["BOX", "PCS"], lines.Select(l => l.Uom));
    }

    [Fact]
    public async Task Create_ALongDescriptionIsTruncatedToTheColumnSize()
    {
        _ = _harness.AddOrderableSupplier();
        var line = _harness.AddRequisitionLine(Approved(), new string('x', 255));
        var prepared = new PreparedConversionLine(
            line.PurchaseRequisitionId, "PR-1", line.Id, null, null, new string('y', 300), 1m, "PCS", 1m, null, null, null, [line.Id]);
        var plan = await Planner().PlanAsync([new ConversionItem(line.Id, 1m)], CancellationToken.None);

        var document = await Converter().CreateAsync(plan, [prepared], new ConvertRequisitionsCommand(), _harness.Now, CancellationToken.None);

        Assert.Equal(255, _harness.Repository<RfqLine>().Items.Single(l => l.Id == document.LineIds[0]).Description.Length);
    }

    [Fact]
    public async Task Create_OnlyLinesOfASingleSourceAreLockedForTheRfqAndTheCostCenterIsTheFirstOneFound()
    {
        _ = _harness.AddOrderableSupplier();
        var center = Guid.NewGuid();
        var requisition = Approved();
        var lone = _harness.AddRequisitionLine(requisition, "Lone", 5m, 1m);
        var twinA = _harness.AddRequisitionLine(requisition, "Twin", 2m, 1m, l => l.SetDetails(Details(center)));
        var twinB = _harness.AddRequisitionLine(requisition, "Twin", 3m, 1m, l => l.SetDetails(Details(center)));
        var plan = await Planner().PlanAsync([new ConversionItem(lone.Id, 5m), new ConversionItem(twinA.Id, 2m), new ConversionItem(twinB.Id, 3m)], CancellationToken.None);
        var consolidation = RequisitionLineConsolidator.Consolidate(plan.Prepared, matching: true);

        var document = await Converter().CreateAsync(plan, consolidation.DocumentLines, new ConvertRequisitionsCommand(), _harness.Now, CancellationToken.None);

        Assert.Equal(2, document.LineIds.Count);
        Assert.Equal((5m, 0m, 0m), (lone.QuantityQuoted, twinA.QuantityQuoted, twinB.QuantityQuoted));
        Assert.Equal(RequisitionLineStatuses.InQuotation, lone.SourcingStatus);
        var rfq = _harness.Repository<Rfq>().Items.Single(r => r.Id == document.Id);
        Assert.Equal(center, rfq.CostCenterId);
        var merged = _harness.Repository<RfqLine>().Items.Single(l => l.Id == document.LineIds[1]);
        Assert.Equal((5m, null), (merged.Quantity, merged.PurchaseRequisitionLineId));
    }

    [Fact]
    public async Task Create_WithoutAnyActiveSupplierIsRefusedAndNothingIsSaved()
    {
        var line = _harness.AddRequisitionLine(Approved());

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => ConvertAsync([new ConversionItem(line.Id, 1m)], new ConvertRequisitionsCommand()));

        Assert.Equal(["supplier_ids"], error.Errors.Keys);
        Assert.Empty(_harness.Repository<Rfq>().Items);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Create_NullArguments_Throw()
    {
        var line = _harness.AddRequisitionLine(Approved());
        var plan = await Planner().PlanAsync([new ConversionItem(line.Id, 1m)], CancellationToken.None);
        var command = new ConvertRequisitionsCommand();

        await Assert.ThrowsAsync<ArgumentNullException>(() => Converter().CreateAsync(null!, [], command, _harness.Now, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Converter().CreateAsync(plan, null!, command, _harness.Now, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Converter().CreateAsync(plan, [], null!, _harness.Now, CancellationToken.None));
    }

    private static RequisitionLineDetails Details(Guid costCenter) =>
        new(RequisitionLineStatuses.FreeText, null, null, null, "PCS", 1m, 1m, costCenter, null);

    private PurchaseRequisition Approved() => _harness.AddRequisition(status: RequisitionStatuses.Approved);

    private async Task<(ConvertedDocument Document, Rfq Rfq)> ConvertAsync(IReadOnlyList<ConversionItem> items, ConvertRequisitionsCommand command)
    {
        var plan = await Planner().PlanAsync(items, CancellationToken.None);
        var consolidation = RequisitionLineConsolidator.Consolidate(plan.Prepared, matching: false);
        var document = await Converter().CreateAsync(plan, consolidation.DocumentLines, command, _harness.Now, CancellationToken.None);
        return (document, _harness.Repository<Rfq>().Items.Single(r => r.Id == document.Id));
    }

    private RequisitionConversionPlanner Planner() => _harness.Service<RequisitionConversionPlanner>();

    private RequisitionRfqConverter Converter() => _harness.Service<RequisitionRfqConverter>();
}
