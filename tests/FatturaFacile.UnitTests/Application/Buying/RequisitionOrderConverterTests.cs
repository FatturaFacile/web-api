// <copyright file="RequisitionOrderConverterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Buying;

public sealed class RequisitionOrderConverterTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Create_WritesADraftOrderWithTheLinesOfTheRequisition()
    {
        var supplier = _harness.AddOrderableSupplier();
        var requisition = Approved();
        var line = _harness.AddRequisitionLine(requisition, "Chairs", 10m, 5m);

        var (document, order) = await ConvertAsync(supplier.Id, [new ConversionItem(line.Id, 4m)], new ConvertRequisitionsCommand { Notes = "Rush" });

        Assert.Equal(("PO-2026-0001", PurchaseOrderStatus.Draft, supplier.Id, "EUR", "Rush"), (document.Number, order.Status, order.SupplierId, order.Currency, order.Notes));
        Assert.Equal((requisition.Id, 20m), (order.PurchaseRequisitionId, order.TotalNet));
        var orderLine = Assert.Single(_harness.Repository<PurchaseOrderLine>().Items);
        Assert.Equal(("Chairs", 4m, 5m, "PCS", _harness.Tenant), (orderLine.Description, orderLine.QuantityOrdered, orderLine.UnitPrice, orderLine.Uom, orderLine.TenantId));
        Assert.Equal([orderLine.Id], document.LineIds);
        Assert.Equal(order.Id, document.Id);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Create_TheDeliveryDateComesFromTheCommandThenFromTheFirstLineThenFromTodayPlusFourteenDays()
    {
        var supplier = _harness.AddOrderableSupplier();
        var withDate = Approved();
        var withoutDate = Approved(configure: r => r.Revise(new RequisitionHeader("Office", null, null, null, "normal", null, null, "EUR", null)));
        var dated = _harness.AddRequisitionLine(withDate, "Dated");
        var undated = _harness.AddRequisitionLine(withoutDate, "Undated");

        var (_, fromLine) = await ConvertAsync(supplier.Id, [new ConversionItem(dated.Id, 1m)]);
        var (_, fromToday) = await ConvertAsync(supplier.Id, [new ConversionItem(undated.Id, 1m)]);
        var (_, fromCommand) = await ConvertAsync(supplier.Id, [new ConversionItem(dated.Id, 1m), new ConversionItem(undated.Id, 1m)], new ConvertRequisitionsCommand { ExpectedDeliveryDate = new DateOnly(2027, 1, 15) });

        Assert.Equal(new DateOnly(2026, 12, 20), fromLine.ExpectedDeliveryDate);
        Assert.Equal(new DateOnly(2026, 12, 15), fromToday.ExpectedDeliveryDate);
        Assert.Equal(new DateOnly(2027, 1, 15), fromCommand.ExpectedDeliveryDate);
        var lines = _harness.Repository<PurchaseOrderLine>().Items.Where(l => l.PurchaseOrderId == fromCommand.Id).OrderBy(l => l.LineNumber).ToList();
        Assert.Equal([new DateOnly(2026, 12, 20), new DateOnly(2027, 1, 15)], lines.Select(l => l.ExpectedDeliveryDate));
    }

    [Fact]
    public async Task Create_AnUndatedLineTakesTheDateOfAnEarlierLine()
    {
        var supplier = _harness.AddOrderableSupplier();
        var dated = _harness.AddRequisitionLine(Approved(), "Dated");
        var undated = _harness.AddRequisitionLine(Approved(configure: r => r.Revise(new RequisitionHeader("Office", null, null, null, "normal", null, null, "EUR", null))), "Undated");

        var (document, order) = await ConvertAsync(supplier.Id, [new ConversionItem(dated.Id, 1m), new ConversionItem(undated.Id, 1m)]);

        var lines = _harness.Repository<PurchaseOrderLine>().Items.Where(l => l.PurchaseOrderId == order.Id).OrderBy(l => l.LineNumber).ToList();
        Assert.Equal(2, document.LineIds.Count);
        Assert.Equal([new DateOnly(2026, 12, 20), new DateOnly(2026, 12, 20)], lines.Select(l => l.ExpectedDeliveryDate));
    }

    [Fact]
    public async Task Create_ACatalogueEntryStaysOnTheLineOnlyForTheSameSupplier()
    {
        var supplier = _harness.AddOrderableSupplier("SUP-1");
        var other = _harness.AddOrderableSupplier("SUP-2");
        var own = _harness.AddCatalog(supplier.Id, "PN-1", "Own");
        var foreign = _harness.AddCatalog(other.Id, "PN-2", "Foreign");
        var requisition = Approved();
        var ownLine = _harness.AddRequisitionLine(requisition, "Own", 1m, 1m, l => l.SetDetails(Details(supplierCatalog: own.Id)));
        var foreignLine = _harness.AddRequisitionLine(requisition, "Foreign", 1m, 1m, l => l.SetDetails(Details(supplierCatalog: foreign.Id)));
        var unknownLine = _harness.AddRequisitionLine(requisition, "Unknown", 1m, 1m, l => l.SetDetails(Details(supplierCatalog: Guid.NewGuid())));

        var (_, order) = await ConvertAsync(supplier.Id, [new ConversionItem(ownLine.Id, 1m), new ConversionItem(foreignLine.Id, 1m), new ConversionItem(unknownLine.Id, 1m)]);

        var lines = _harness.Repository<PurchaseOrderLine>().Items.Where(l => l.PurchaseOrderId == order.Id).OrderBy(l => l.LineNumber).ToList();
        Assert.Equal([own.Id, null, null], lines.Select(l => l.SupplierCatalogId));
    }

    [Fact]
    public async Task Create_TheCostCenterAndTheProjectGoOnTheHeaderOnlyWhenEveryLineAgrees()
    {
        var supplier = _harness.AddOrderableSupplier();
        var (center, project) = (Guid.NewGuid(), Guid.NewGuid());
        var requisition = Approved();
        var first = _harness.AddRequisitionLine(requisition, "A", 1m, 1m, l => l.SetDetails(Details(costCenter: center, project: project)));
        var second = _harness.AddRequisitionLine(requisition, "B", 1m, 1m, l => l.SetDetails(Details(costCenter: center, project: Guid.NewGuid())));

        var (_, agreeing) = await ConvertAsync(supplier.Id, [new ConversionItem(first.Id, 1m)]);
        var (_, mixed) = await ConvertAsync(supplier.Id, [new ConversionItem(first.Id, 1m), new ConversionItem(second.Id, 1m)]);

        Assert.Equal((center, project), (agreeing.CostCenterId, agreeing.ProjectId));
        Assert.Equal((center, null), (mixed.CostCenterId, mixed.ProjectId));
        var line = _harness.Repository<PurchaseOrderLine>().Items.Single(l => l.PurchaseOrderId == agreeing.Id);
        Assert.Equal((center, project), (line.CostCenterId, line.ProjectId));
    }

    [Fact]
    public async Task Create_TheDepartmentIsThatOfTheFirstRequisitionAndTheRequisitionOnlyWhenThereIsOne()
    {
        var supplier = _harness.AddOrderableSupplier();
        var department = Guid.NewGuid();
        var first = Approved(configure: r => r.Revise(new RequisitionHeader("A", department, null, null, "normal", new DateOnly(2026, 12, 20), null, "EUR", null)));
        var second = Approved();
        var one = _harness.AddRequisitionLine(first, "A");
        var two = _harness.AddRequisitionLine(second, "B");

        var (_, single) = await ConvertAsync(supplier.Id, [new ConversionItem(one.Id, 1m)]);
        var (_, several) = await ConvertAsync(supplier.Id, [new ConversionItem(one.Id, 1m), new ConversionItem(two.Id, 1m)]);

        Assert.Equal((department, first.Id), (single.DepartmentId, single.PurchaseRequisitionId));
        Assert.Null(several.PurchaseRequisitionId);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Create_AMissingOrUnknownSupplierIsRefused(bool missing)
    {
        var line = _harness.AddRequisitionLine(Approved());
        var plan = await _harness.Service<RequisitionConversionPlanner>().PlanAsync([new ConversionItem(line.Id, 1m)], CancellationToken.None);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Converter().CreateAsync(missing ? null : Guid.NewGuid(), plan, plan.Prepared, new ConvertRequisitionsCommand(), CancellationToken.None));

        Assert.Equal(["supplier_id"], error.Errors.Keys);
        Assert.Empty(_harness.Repository<PurchaseOrder>().Items);
    }

    [Fact]
    public async Task Create_ASupplierThatCannotReceiveOrdersIsRefused()
    {
        var locked = _harness.AddOrderableSupplier(configure: s => s.SetLocked(true));
        var line = _harness.AddRequisitionLine(Approved());

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => ConvertAsync(locked.Id, [new ConversionItem(line.Id, 1m)]));

        Assert.Equal(["supplier_id"], error.Errors.Keys);
    }

    [Fact]
    public async Task Create_NullArguments_Throw()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => Converter().CreateAsync(Guid.NewGuid(), null!, [], new ConvertRequisitionsCommand(), CancellationToken.None));
        var line = _harness.AddRequisitionLine(Approved());
        var plan = await _harness.Service<RequisitionConversionPlanner>().PlanAsync([new ConversionItem(line.Id, 1m)], CancellationToken.None);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Converter().CreateAsync(Guid.NewGuid(), plan, null!, new ConvertRequisitionsCommand(), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Converter().CreateAsync(Guid.NewGuid(), plan, [], null!, CancellationToken.None));
    }

    private static RequisitionLineDetails Details(Guid? supplierCatalog = null, Guid? costCenter = null, Guid? project = null) =>
        new(RequisitionLineStatuses.FreeText, null, supplierCatalog, null, "PCS", 1m, 1m, costCenter, project);

    private PurchaseRequisition Approved(Action<PurchaseRequisition>? configure = null) =>
        _harness.AddRequisition(status: RequisitionStatuses.Approved, configure: configure);

    private async Task<(ConvertedDocument Document, PurchaseOrder Order)> ConvertAsync(Guid supplier, IReadOnlyList<ConversionItem> items, ConvertRequisitionsCommand? command = null)
    {
        var plan = await _harness.Service<RequisitionConversionPlanner>().PlanAsync(items, CancellationToken.None);
        var consolidation = RequisitionLineConsolidator.Consolidate(plan.Prepared, matching: false);
        var document = await Converter().CreateAsync(supplier, plan, consolidation.DocumentLines, command ?? new ConvertRequisitionsCommand(), CancellationToken.None);
        return (document, _harness.Repository<PurchaseOrder>().Items.Single(o => o.Id == document.Id));
    }

    private RequisitionOrderConverter Converter() => _harness.Service<RequisitionOrderConverter>();
}
