// <copyright file="LandedCostFixtures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.LandedCosts;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// Builders shared by the landed cost tests: receipts with valued lines, landed costs and their allocations.
/// </summary>
public static class LandedCostFixtures
{
    public static (PurchaseReceipt Receipt, PurchaseReceiptLine Line, PurchaseOrderLine OrderLine) AddValuedReceipt(
        this ProcurementHarness harness,
        decimal accepted = 10m,
        decimal unitPrice = 5m,
        decimal? unitCost = null,
        decimal? unitWeight = null,
        string number = "RCV-1")
    {
        ArgumentNullException.ThrowIfNull(harness);
        var order = harness.AddFulfilmentOrder();
        var orderLine = harness.AddFulfilmentLine(order, quantity: accepted, unitPrice: unitPrice);
        if (unitWeight is { } weight)
        {
            ProcurementHarness.SetProperty(orderLine, nameof(PurchaseOrderLine.UnitWeight), weight);
        }

        var receipt = harness.AddPurchaseReceipt(order, number);
        var line = harness.AddPurchaseReceiptLine(receipt, orderLine, accepted, accepted, 0m);
        if (unitCost is { } cost)
        {
            line.Value(cost, inspectionRequired: false);
        }

        return (receipt, line, orderLine);
    }

    public static LandedCost AddLandedCost(this ProcurementHarness harness, string status = LandedCostStatuses.Draft, string number = "LC-1", decimal amount = 100m, string day = "2026-12-05")
    {
        ArgumentNullException.ThrowIfNull(harness);
        var cost = new LandedCost(number, "freight", LandedCostTypes.ByQuantity, amount, "EUR", TestDays.Of(day));
        cost.AssignTenant(harness.Tenant);
        if (string.Equals(status, LandedCostStatuses.Posted, StringComparison.Ordinal))
        {
            cost.Post(harness.Now);
        }
        else if (string.Equals(status, LandedCostStatuses.Cancelled, StringComparison.Ordinal))
        {
            cost.Cancel();
        }

        harness.Repository<LandedCost>().Items.Add(cost);
        return cost;
    }

    public static LandedCostAllocation AddAllocation(this ProcurementHarness harness, LandedCost cost, PurchaseReceiptLine line, decimal basis = 10m, decimal amount = 100m)
    {
        ArgumentNullException.ThrowIfNull(harness);
        ArgumentNullException.ThrowIfNull(cost);
        ArgumentNullException.ThrowIfNull(line);
        var allocation = new LandedCostAllocation(cost.Id, line.PurchaseReceiptId, line.Id, basis, amount);
        allocation.AssignTenant(harness.Tenant);
        harness.Repository<LandedCostAllocation>().Items.Add(allocation);
        return allocation;
    }

    public static LandedCostInput ValidLandedCostInput(IEnumerable<Guid> receiptIds, string method = LandedCostTypes.ByQuantity) => new()
    {
        CostType = "freight",
        AllocationMethod = method,
        Amount = 100m,
        Currency = null,
        CostDate = TestDays.Of("2026-12-05"),
        Description = " Sea freight ",
        PurchaseReceiptIds = [.. receiptIds.Select(id => id.ToString())],
    };
}
