// <copyright file="LandedCostPresenterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.LandedCosts;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class LandedCostPresenterTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public void Map_ShowsTheAmountsWithTheirScaleAndTheAllocations()
    {
        var (_, line, _) = _harness.AddValuedReceipt();
        var cost = _harness.AddLandedCost(amount: 100.5m);
        var allocation = _harness.AddAllocation(cost, line, 10m, 100.5m);

        var dto = LandedCostPresenter.Map(cost, [allocation]);

        Assert.Equal((cost.Id, "LC-1", "freight", LandedCostTypes.ByQuantity, LandedCostStatuses.Draft, "100.50", "EUR"), (dto.Id, dto.LandedCostNumber, dto.CostType, dto.AllocationMethod, dto.Status, dto.Amount, dto.Currency));
        Assert.Equal(new DateOnly(2026, 12, 5), dto.CostDate);
        var row = Assert.Single(dto.Allocations!);
        Assert.Equal((line.PurchaseReceiptId, line.Id, "10.0000", "100.50"), (row.PurchaseReceiptId, row.PurchaseReceiptLineId, row.BasisValue, row.AllocatedAmount));
        Assert.Null(row.StockItemId);
        Assert.Null(dto.JournalEntryId);
        Assert.Null(dto.PostedAt);
    }

    [Fact]
    public void Map_LeavesTheAllocationsOutWhenTheyAreNotLoaded()
    {
        var cost = _harness.AddLandedCost(LandedCostStatuses.Posted);

        var dto = LandedCostPresenter.Map(cost, allocations: null);

        Assert.Null(dto.Allocations);
        Assert.Equal(_harness.Now, dto.PostedAt);
    }

    [Fact]
    public void Map_RefusesAMissingLandedCost() => Assert.Throws<ArgumentNullException>(() => LandedCostPresenter.Map(null!, allocations: null));
}
