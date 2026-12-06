// <copyright file="CreateLandedCostCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.LandedCosts;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class CreateLandedCostCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_CreatesADraftAndAllocatesItByQuantity()
    {
        var (receipt, line, _) = _harness.AddValuedReceipt(accepted: 10m);
        var (_, second, _) = _harness.AddValuedReceipt(accepted: 30m, number: "RCV-2");

        var dto = await _harness.Send(new CreateLandedCostCommand(LandedCostFixtures.ValidLandedCostInput([receipt.Id, second.PurchaseReceiptId])));

        Assert.StartsWith("PO-2026-", dto.LandedCostNumber, StringComparison.Ordinal);
        Assert.Equal((LandedCostStatuses.Draft, "100.00", "EUR", "freight", "Sea freight"), (dto.Status, dto.Amount, dto.Currency, dto.CostType, dto.Description));
        Assert.Equal(["25.00", "75.00"], dto.Allocations!.OrderBy(a => a.AllocatedAmount, StringComparer.Ordinal).Select(a => a.AllocatedAmount));
        Assert.Contains(dto.Allocations!, a => a.PurchaseReceiptLineId == line.Id && string.Equals(a.BasisValue, "10.0000", StringComparison.Ordinal));
        Assert.Single(_harness.Repository<LandedCost>().Items);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_AllocatesByValueWithTheUnitCostOfTheReceiptLine()
    {
        var (receipt, _, _) = _harness.AddValuedReceipt(accepted: 10m, unitPrice: 5m, unitCost: 1m);
        var (_, second, _) = _harness.AddValuedReceipt(accepted: 10m, unitPrice: 3m, number: "RCV-2");

        var dto = await _harness.Send(new CreateLandedCostCommand(LandedCostFixtures.ValidLandedCostInput([receipt.Id, second.PurchaseReceiptId], LandedCostTypes.ByValue)));

        Assert.Equal(["10.0000", "30.0000"], dto.Allocations!.Select(a => a.BasisValue).Order(StringComparer.Ordinal));
        Assert.Equal(["25.00", "75.00"], dto.Allocations!.Select(a => a.AllocatedAmount).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Handle_AllocatesByWeight()
    {
        var (receipt, _, _) = _harness.AddValuedReceipt(accepted: 10m, unitWeight: 1m);

        var dto = await _harness.Send(new CreateLandedCostCommand(LandedCostFixtures.ValidLandedCostInput([receipt.Id], LandedCostTypes.ByWeight)));

        var row = Assert.Single(dto.Allocations!);
        Assert.Equal(("10.0000", "100.00"), (row.BasisValue, row.AllocatedAmount));
    }

    [Fact]
    public async Task Handle_StoresTheOptionalReferencesAndTheCurrency()
    {
        var (receipt, _, _) = _harness.AddValuedReceipt();
        var supplier = _harness.AddSupplier("SUP-X");
        var invoice = Guid.NewGuid();
        var input = LandedCostFixtures.ValidLandedCostInput([receipt.Id]);
        input = new LandedCostInput
        {
            CostType = input.CostType,
            AllocationMethod = input.AllocationMethod,
            Amount = 100.005m,
            Currency = " chf ",
            CostDate = input.CostDate,
            PassiveInvoiceId = invoice,
            SupplierId = supplier.Id,
            PurchaseReceiptIds = [receipt.Id.ToString(), receipt.Id.ToString()],
        };

        var dto = await _harness.Send(new CreateLandedCostCommand(input));

        Assert.Equal(("CHF", "100.01"), (dto.Currency, dto.Amount));
        Assert.Equal(invoice, dto.PassiveInvoiceId);
        Assert.Equal(supplier.Id, dto.SupplierId);
        Assert.Null(dto.Description);
        Assert.Single(dto.Allocations!);
        Assert.Equal(_harness.Tenant, _harness.Repository<LandedCost>().Items[0].TenantId);
    }

    [Fact]
    public async Task Handle_RefusesAReceiptThatDoesNotExist()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new CreateLandedCostCommand(LandedCostFixtures.ValidLandedCostInput([Guid.NewGuid()]))));

        Assert.Equal("purchase_receipt_ids", Assert.Single(error.Errors.Keys));
        Assert.Empty(_harness.Repository<LandedCost>().Items);
    }

    [Fact]
    public async Task Handle_RefusesAnAllocationWithoutBasis()
    {
        var (receipt, _, _) = _harness.AddValuedReceipt(accepted: 10m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new CreateLandedCostCommand(LandedCostFixtures.ValidLandedCostInput([receipt.Id], LandedCostTypes.ByWeight))));

        Assert.Equal("allocation_method", Assert.Single(error.Errors.Keys));
        Assert.Equal("No receipt line has a weight to allocate the cost on.", Assert.Single(error.Errors["allocation_method"]));
        Assert.Empty(_harness.Repository<LandedCost>().Items);
        Assert.Empty(_harness.Repository<LandedCostAllocation>().Items);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
