// <copyright file="ConvertRequisitionsCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class ConvertRequisitionsCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public ConvertRequisitionsCommandHandlerTests()
    {
        _ = _harness.ActAs(TenantRoles.Admin);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public void HeaderStatusOf_FollowsTheConversionStateOfTheLines()
    {
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Approved);
        var first = _harness.AddRequisitionLine(requisition, "A", 4m, 1m);
        var second = _harness.AddRequisitionLine(requisition, "B", 4m, 1m);

        var untouched = ConvertRequisitionsCommandHandler.HeaderStatusOf([first, second]);
        first.AddConverted(4m, ordered: false);
        var partial = ConvertRequisitionsCommandHandler.HeaderStatusOf([first, second]);
        second.AddConverted(4m, ordered: false);
        var complete = ConvertRequisitionsCommandHandler.HeaderStatusOf([first, second]);

        Assert.Equal((RequisitionStatuses.Approved, RequisitionStatuses.PartiallyConverted, RequisitionStatuses.Converted), (untouched, partial, complete));
        Assert.Equal(RequisitionStatuses.Approved, ConvertRequisitionsCommandHandler.HeaderStatusOf([]));
        Assert.Throws<ArgumentNullException>(() => ConvertRequisitionsCommandHandler.HeaderStatusOf(null!));
    }

    [Fact]
    public async Task Handle_AnOrderBooksTheOrderedQuantityLinksTheLinesAndKeepsTheRequisitionPartiallyConverted()
    {
        var supplier = _harness.AddOrderableSupplier();
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Approved);
        var line = _harness.AddRequisitionLine(requisition, "Chairs", 10m, 5m);

        var result = await _harness.Send(new ConvertRequisitionsCommand { TargetType = ConversionTargets.PurchaseOrder, SupplierId = supplier.Id, Items = [new ConversionItem(line.Id, 4m)] });

        Assert.Equal((ConversionTargets.PurchaseOrder, "PO-2026-0001"), (result.TargetType, result.TargetDocumentNumber));
        var order = Assert.Single(_harness.Repository<PurchaseOrder>().Items);
        Assert.Equal(order.Id, result.TargetDocumentId);
        var link = Assert.Single(_harness.Repository<RequisitionDocumentLink>().Items);
        Assert.Equal((RequisitionDocumentLink.OrderTarget, order.Id, 4m, line.Id), (link.TargetDocumentType, link.TargetDocumentId, link.ConvertedQuantity, link.PurchaseRequisitionLineId));
        Assert.Equal(_harness.Repository<PurchaseOrderLine>().Items.Single().Id, link.TargetDocumentLineId);
        Assert.Equal(_harness.ActingUser, link.CreatedByUserId);
        Assert.Equal((4m, 4m), (line.ConvertedQuantity, line.QuantityOrdered));
        Assert.Equal((RequisitionStatuses.PartiallyConverted, true, null), (requisition.Status, requisition.IsLocked, requisition.ConvertedAt));
        var summary = Assert.Single(result.Requisitions);
        Assert.Equal((requisition.Id, RequisitionStatuses.PartiallyConverted), (summary.Id, summary.Status));
        Assert.Single(result.Links);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.AtLeastOnce);
    }

    [Fact]
    public async Task Handle_ConvertingEverythingMarksTheRequisitionConvertedAtTheCurrentInstant()
    {
        var supplier = _harness.AddOrderableSupplier();
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Approved);
        var line = _harness.AddRequisitionLine(requisition, "Chairs", 10m, 5m);

        var result = await _harness.Send(new ConvertRequisitionsCommand { TargetType = ConversionTargets.PurchaseOrder, SupplierId = supplier.Id, Items = [new ConversionItem(line.Id, 10m)] });

        Assert.Equal((RequisitionStatuses.Converted, _harness.Now), (requisition.Status, requisition.ConvertedAt));
        Assert.Equal(_harness.Now, Assert.Single(result.Requisitions).ConvertedAt);
        Assert.Equal(RequisitionLineStatuses.Ordered, line.SourcingStatus);
    }

    [Fact]
    public async Task Handle_AnRfqLocksTheQuantityForQuotationWithoutOrderingIt()
    {
        _ = _harness.AddOrderableSupplier();
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Approved);
        var line = _harness.AddRequisitionLine(requisition, "Chairs", 10m, 5m);

        var result = await _harness.Send(new ConvertRequisitionsCommand { TargetType = ConversionTargets.Rfq, Items = [new ConversionItem(line.Id, 6m)] });

        Assert.Equal((ConversionTargets.Rfq, "RFQ-2026-0001"), (result.TargetType, result.TargetDocumentNumber));
        var link = Assert.Single(_harness.Repository<RequisitionDocumentLink>().Items);
        Assert.Equal(RequisitionDocumentLink.RfqTarget, link.TargetDocumentType);
        Assert.Equal(_harness.Repository<RfqLine>().Items.Single().Id, link.TargetDocumentLineId);
        Assert.Equal((6m, 6m, 0m), (line.ConvertedQuantity, line.QuantityQuoted, line.QuantityOrdered));
        Assert.Equal(RequisitionStatuses.PartiallyConverted, requisition.Status);
    }

    [Fact]
    public async Task Handle_ConsolidatedLinesShareOneDocumentLineButKeepTheirOwnLink()
    {
        var supplier = _harness.AddOrderableSupplier();
        var first = _harness.AddRequisition(status: RequisitionStatuses.Approved);
        var second = _harness.AddRequisition(status: RequisitionStatuses.Approved);
        var one = _harness.AddRequisitionLine(first, "Chairs", 2m, 5m);
        var two = _harness.AddRequisitionLine(second, "Chairs", 3m, 5m);

        var result = await _harness.Send(new ConvertRequisitionsCommand
        {
            TargetType = ConversionTargets.PurchaseOrder,
            SupplierId = supplier.Id,
            ConsolidateMatchingItems = true,
            Items = [new ConversionItem(one.Id, 2m), new ConversionItem(two.Id, 3m)],
        });

        var orderLine = Assert.Single(_harness.Repository<PurchaseOrderLine>().Items);
        Assert.Equal(5m, orderLine.QuantityOrdered);
        var links = _harness.Repository<RequisitionDocumentLink>().Items;
        Assert.Equal(2, links.Count);
        Assert.All(links, l => Assert.Equal(orderLine.Id, l.TargetDocumentLineId));
        Assert.Equal(2, result.Links.Count);
        Assert.Equal([RequisitionStatuses.Converted, RequisitionStatuses.Converted], result.Requisitions.Select(r => r.Status));
        Assert.Null(_harness.Repository<PurchaseOrder>().Items.Single().PurchaseRequisitionId);
    }

    [Fact]
    public async Task Handle_ARequisitionWithAnUntouchedLineStaysPartiallyConverted()
    {
        _ = _harness.AddOrderableSupplier();
        var requisition = _harness.AddRequisition(status: RequisitionStatuses.Approved);
        var converted = _harness.AddRequisitionLine(requisition, "A", 2m, 1m);
        _ = _harness.AddRequisitionLine(requisition, "B", 2m, 1m);

        var result = await _harness.Send(new ConvertRequisitionsCommand { TargetType = ConversionTargets.Rfq, Items = [new ConversionItem(converted.Id, 2m)] });

        Assert.Equal(RequisitionStatuses.PartiallyConverted, Assert.Single(result.Requisitions).Status);
    }

    [Fact]
    public async Task Handle_AMemberWhoMayNotConvertIsForbiddenAndNothingChanges()
    {
        var line = _harness.AddRequisitionLine(_harness.AddRequisition(status: RequisitionStatuses.Approved), "A", 2m, 1m);
        _ = _harness.ActAs(TenantRoles.Member);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new ConvertRequisitionsCommand { TargetType = ConversionTargets.Rfq, Items = [new ConversionItem(line.Id, 1m)] }));

        Assert.Empty(_harness.Repository<RequisitionDocumentLink>().Items);
        Assert.Equal(0m, line.ConvertedQuantity);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_APlanErrorPropagatesBeforeAnyDocumentIsCreated()
    {
        var line = _harness.AddRequisitionLine(_harness.AddRequisition(status: RequisitionStatuses.Approved), "A", 2m, 1m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new ConvertRequisitionsCommand { TargetType = ConversionTargets.Rfq, Items = [new ConversionItem(line.Id, 9m)] }));

        Assert.Equal(["items.0.quantity"], error.Errors.Keys);
        Assert.Empty(_harness.Repository<Rfq>().Items);
    }

    [Fact]
    public async Task Handle_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<ConvertRequisitionsCommand, ConversionResult>().Handle(null!, CancellationToken.None));
}
