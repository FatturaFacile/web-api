// <copyright file="PurchaseOrderContractConsumptionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchaseOrderContractConsumptionTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Release_DoesNothingForAnOrderWithoutAnAgreement()
    {
        var supplier = _harness.AddSupplier();
        var contract = _harness.AddContract(supplier.Id, configure: c => c.SetAmounts(1000m, 200m, null));
        var order = _harness.AddOrder(supplier.Id, "PO-1", "2026-12-01");
        _ = _harness.AddOrderLine(order, 4m, 10m);

        await Consumption().ReleaseAsync(order, CancellationToken.None);

        Assert.Equal(200m, contract.ConsumedAmount);
    }

    [Fact]
    public async Task Release_DoesNothingWhenTheOrderHasNoLines()
    {
        var supplier = _harness.AddSupplier();
        var contract = _harness.AddContract(supplier.Id, configure: c => c.SetAmounts(1000m, 200m, null));
        var order = _harness.AddOrder(supplier.Id, "PO-1", "2026-12-01");
        order.LinkSources(contract.Id, purchaseRequisitionId: null);

        await Consumption().ReleaseAsync(order, CancellationToken.None);

        Assert.Equal(200m, contract.ConsumedAmount);
    }

    [Fact]
    public async Task Release_GivesBackTheQuantityOfTheAgreementLinesAndTheNetAmount()
    {
        var supplier = _harness.AddSupplier();
        var contract = _harness.AddContract(supplier.Id, configure: c => c.SetAmounts(1000m, 200m, null));
        var contractLine = _harness.AddContractLine(contract.Id, configure: l => l.SetCommittedQuantity(100m));
        contractLine.Release(10m);
        var order = _harness.AddOrder(supplier.Id, "PO-1", "2026-12-01");
        order.LinkSources(contract.Id, purchaseRequisitionId: null);
        _ = _harness.AddOrderLine(order, 4m, 10m, l => l.LinkSources(supplierCatalogId: null, contractLine.Id));
        _ = _harness.AddOrderLine(order, 2m, 10m);

        await Consumption().ReleaseAsync(order, CancellationToken.None);

        Assert.Equal((6m, 140m), (contractLine.ReleasedQuantity, contract.ConsumedAmount));
    }

    [Fact]
    public async Task Release_SkipsAgreementLinesAndContractsThatNoLongerExist()
    {
        var supplier = _harness.AddSupplier();
        var order = _harness.AddOrder(supplier.Id, "PO-1", "2026-12-01");
        order.LinkSources(Guid.NewGuid(), purchaseRequisitionId: null);
        _ = _harness.AddOrderLine(order, 4m, 10m, l => l.LinkSources(supplierCatalogId: null, Guid.NewGuid()));

        var error = await Record.ExceptionAsync(() => Consumption().ReleaseAsync(order, CancellationToken.None));

        Assert.Null(error);
    }

    [Fact]
    public async Task Release_RejectsANullOrder() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Consumption().ReleaseAsync(order: null!, CancellationToken.None));

    private PurchaseOrderContractConsumption Consumption() => _harness.Service<PurchaseOrderContractConsumption>();
}
