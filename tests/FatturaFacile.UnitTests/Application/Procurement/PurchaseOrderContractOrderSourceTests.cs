// <copyright file="PurchaseOrderContractOrderSourceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchaseOrderContractOrderSourceTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task List_IsEmptyWithoutOrdersOfTheAgreement()
    {
        var supplier = _harness.AddSupplier();
        var contract = _harness.AddContract(supplier.Id);

        var rows = await Source().ListAsync(contract.Id, CancellationToken.None);

        Assert.Empty(rows);
    }

    [Fact]
    public async Task List_MapsTheQuantitiesOfTheLinesInLineOrder()
    {
        var supplier = _harness.AddSupplier();
        var contract = _harness.AddContract(supplier.Id);
        var contractLine = _harness.AddContractLine(contract.Id);
        var order = _harness.AddOrder(supplier.Id, "PO-1", "2026-12-01");
        order.LinkSources(contract.Id, purchaseRequisitionId: null);
        _ = _harness.AddOrderLine(order, 10m, 5m, l => l.LinkSources(supplierCatalogId: null, contractLine.Id));
        _ = _harness.AddOrderLine(order, 4m, 2m, l => ProcurementHarness.SetProperty(l, nameof(PurchaseOrderLine.QuantityReceived), 3m));

        var rows = await Source().ListAsync(contract.Id, CancellationToken.None);

        Assert.Equal(2, rows.Count);
        Assert.Equal((contractLine.Id, 5m, 10m, 0m), (rows[0].SupplierContractLineId, rows[0].UnitPrice, rows[0].QuantityOrdered, rows[0].QuantityReceived));
        Assert.Equal((null, 2m, 4m, 3m), (rows[1].SupplierContractLineId, rows[1].UnitPrice, rows[1].QuantityOrdered, rows[1].QuantityReceived));
        Assert.Equal((0m, 0m, 0m), (rows[1].QuantityCancelled, rows[1].QuantityReturned, rows[1].QuantityInvoiced));
    }

    [Fact]
    public async Task List_ExcludesCancelledOrdersAndTheOrdersOfOtherAgreements()
    {
        var supplier = _harness.AddSupplier();
        var contract = _harness.AddContract(supplier.Id, "C-1");
        var other = _harness.AddContract(supplier.Id, "C-2");
        var kept = _harness.AddOrder(supplier.Id, "PO-1", "2026-12-01");
        kept.LinkSources(contract.Id, purchaseRequisitionId: null);
        var cancelled = _harness.AddOrder(supplier.Id, "PO-2", "2026-12-01", status: PurchaseOrderStatus.Cancelled);
        cancelled.LinkSources(contract.Id, purchaseRequisitionId: null);
        var elsewhere = _harness.AddOrder(supplier.Id, "PO-3", "2026-12-01");
        elsewhere.LinkSources(other.Id, purchaseRequisitionId: null);
        _ = _harness.AddOrderLine(kept, 1m, 1m);
        _ = _harness.AddOrderLine(cancelled, 2m, 1m);
        _ = _harness.AddOrderLine(elsewhere, 3m, 1m);

        var rows = await Source().ListAsync(contract.Id, CancellationToken.None);

        Assert.Equal(1m, Assert.Single(rows).QuantityOrdered);
    }

    private PurchaseOrderContractOrderSource Source() =>
        new(_harness.Repository<PurchaseOrder>(), _harness.Repository<PurchaseOrderLine>());
}
