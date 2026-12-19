// <copyright file="PurchaseOrderCallOffWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Application.Procurement.SupplierContracts;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

#pragma warning disable SA1312, IDE0059 // Deconstructed tuple elements keep the names of the recorded values.

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchaseOrderCallOffWriterTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Create_WritesADraftBlanketReleaseWithTheTotalsOfItsLines()
    {
        var supplier = _harness.AddOrderableSupplier(configure: s => s.SetCommercialTerms("EUR", "NET30", "EXW", 0m, "B"));
        var contractId = Guid.NewGuid();
        var (costCenter, project, catalog) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var draft = Draft(supplier.Id, contractId, costCenter, project, catalog);

        var result = await Writer().CreateAsync(draft, CancellationToken.None);

        var order = Assert.Single(_harness.Repository<PurchaseOrder>().Items);
        Assert.Equal((order.Id, "PO-2026-0001", PurchaseOrderTypes.BlanketRelease, PurchaseOrderStatus.Draft), (result.Id, result.OrderNumber, result.OrderType, result.Status));
        Assert.Equal((supplier.Id, contractId, "EUR", 60m), (result.SupplierId, result.SupplierContractId, result.Currency, result.NetAmount));
        Assert.Equal((TestDays.Of("2026-12-01"), TestDays.Of("2026-12-20")), (result.OrderDate, result.ExpectedDeliveryDate));
        Assert.Equal((60m, 12m, 72m), (order.TotalNet, order.TotalTax, order.TotalGross));
        Assert.Equal(("PO-2026-0001", PurchaseOrderTypes.BlanketRelease, contractId, _harness.Tenant), (order.PoNumber, order.OrderType, order.SupplierContractId, order.TenantId));
        Assert.Equal((costCenter, project, "Call-off", "NET30", "EXW", "{}"), (order.CostCenterId, order.ProjectId, order.Notes, order.PaymentTermsCode, order.Incoterms, order.ShippingAddress));
    }

    [Fact]
    public async Task Create_WritesTheLinesWithTheirTaxAndTotals()
    {
        var supplier = _harness.AddOrderableSupplier();
        var contractId = Guid.NewGuid();
        var catalog = Guid.NewGuid();

        _ = await Writer().CreateAsync(Draft(supplier.Id, contractId, null, null, catalog), CancellationToken.None);

        var lines = _harness.Repository<PurchaseOrderLine>().Items.OrderBy(l => l.LineNumber).ToList();
        Assert.Equal(2, lines.Count);
        Assert.Equal((1, "Bolts", "PCE", 5m, 10m, 22m), (lines[0].LineNumber, lines[0].Description, lines[0].Uom, lines[0].QuantityOrdered, lines[0].UnitPrice, lines[0].TaxRate));
        Assert.Equal((50m, 11m, 61m, catalog), (lines[0].LineNetAmount, lines[0].LineTaxAmount, lines[0].LineTotalAmount, lines[0].SupplierCatalogId));
        Assert.Equal((2, "Nuts", "BOX", 10m, 1m, 10m), (lines[1].LineNumber, lines[1].Description, lines[1].Uom, lines[1].LineNetAmount, lines[1].LineTaxAmount, lines[1].TaxRate));
        Assert.Equal((10m, TestDays.Of("2026-12-18")), (lines[1].QuantityBaseOrdered, lines[1].ExpectedDeliveryDate));
        Assert.All(lines, l => Assert.NotNull(l.SupplierContractLineId));
    }

    [Fact]
    public async Task Create_RecordsTheCreationEventOfACallOff()
    {
        var supplier = _harness.AddOrderableSupplier();

        var result = await Writer().CreateAsync(Draft(supplier.Id, Guid.NewGuid(), null, null, null), CancellationToken.None);

        var (DocumentType, DocumentId, Name, Payload) = Assert.Single(_harness.Events);
        Assert.Equal((result.Id, "created"), (DocumentId, Name));
        Assert.Equal(("PO-2026-0001", 72m, true), ((string)Payload!["po_number"]!, (decimal)Payload["total"]!, (bool)Payload["call_off"]!));
    }

    [Fact]
    public async Task Create_RefusesAnIneligibleSupplier()
    {
        var supplier = _harness.AddSupplier();
        _harness.UnlinkContact(supplier);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Writer().CreateAsync(Draft(supplier.Id, Guid.NewGuid(), null, null, null), CancellationToken.None));

        Assert.Contains("supplier_id", error.Errors.Keys);
        Assert.Empty(_harness.Repository<PurchaseOrder>().Items);
    }

    [Fact]
    public async Task Create_RefusesAMissingSupplier()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Writer().CreateAsync(Draft(Guid.NewGuid(), Guid.NewGuid(), null, null, null), CancellationToken.None));

        Assert.Contains("does not exist", Assert.Single(error.Errors["supplier_id"]), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Create_RejectsANullDraft() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Writer().CreateAsync(draft: null!, CancellationToken.None));

    private static CallOffOrderDraft Draft(Guid supplierId, Guid contractId, Guid? costCenter, Guid? project, Guid? catalog)
    {
        CallOffLineDraft[] lines =
        [
            new(Guid.NewGuid(), catalog, "Bolts", "PCE", 5m, 10m, 22m, TestDays.Of("2026-12-20"), 50m),
            new(Guid.NewGuid(), null, "Nuts", "BOX", 10m, 1m, 10m, TestDays.Of("2026-12-18"), 10m),
        ];
        return new CallOffOrderDraft(contractId, supplierId, "EUR", TestDays.Of("2026-12-01"), TestDays.Of("2026-12-20"), costCenter, project, "Call-off", 60m, lines);
    }

    private PurchaseOrderCallOffWriter Writer() => new(
        _harness.Repository<PurchaseOrder>(),
        _harness.Repository<PurchaseOrderLine>(),
        _harness.Repository<Supplier>(),
        _harness.Service<SupplierOrderEligibility>(),
        _harness.Service<PurchaseOrderJournal>(),
        _harness.Projects,
        _harness.TenantProvider.Object);
}
