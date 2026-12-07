// <copyright file="LandedCostTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class LandedCostTests
{
    private static readonly DateOnly Day = new(2026, 12, 5);

    [Fact]
    public void New_IsADraftWithTheNormalisedCurrency()
    {
        var cost = new LandedCost(" LC-1 ", "freight", LandedCostTypes.ByValue, 10m, "chf", Day);

        Assert.Equal(("LC-1", LandedCostStatuses.Draft, "CHF"), (cost.LandedCostNumber, cost.Status, cost.Currency));
        Assert.Null(cost.PostedAt);
        Assert.Null(cost.JournalEntryId);
    }

    [Fact]
    public void AssignTenantAndCompany_StoreTheScope()
    {
        var cost = new LandedCost("LC-1", "freight", LandedCostTypes.ByValue, 10m, "EUR", Day);
        var tenant = Guid.NewGuid();
        var company = Guid.NewGuid();

        cost.AssignTenant(tenant);
        cost.AssignCompany(company);

        Assert.Equal((tenant, company), (cost.TenantId, cost.CompanyId));
    }

    [Fact]
    public void Describe_StoresTheReferencesAndTrimsTheDescription()
    {
        var cost = new LandedCost("LC-1", "freight", LandedCostTypes.ByValue, 10m, "EUR", Day);
        var invoice = Guid.NewGuid();
        var supplier = Guid.NewGuid();

        cost.Describe(invoice, supplier, " Sea ");

        Assert.Equal(invoice, cost.PassiveInvoiceId);
        Assert.Equal(supplier, cost.SupplierId);
        Assert.Equal("Sea", cost.Description);
    }

    [Fact]
    public void Describe_RefusesATooLongDescription()
    {
        var cost = new LandedCost("LC-1", "freight", LandedCostTypes.ByValue, 10m, "EUR", Day);

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => cost.Describe(null, null, new string('x', LandedCost.DescriptionMaxLength + 1)));
    }

    [Fact]
    public void Post_And_Cancel_MoveTheStatus()
    {
        var posted = new LandedCost("LC-1", "freight", LandedCostTypes.ByValue, 10m, "EUR", Day);
        var cancelled = new LandedCost("LC-2", "freight", LandedCostTypes.ByValue, 10m, "EUR", Day);
        var at = new DateTime(2026, 12, 6, 8, 0, 0, DateTimeKind.Utc);

        posted.Post(at);
        cancelled.Cancel();

        Assert.Equal((LandedCostStatuses.Posted, at), (posted.Status, posted.PostedAt!.Value));
        Assert.Equal(LandedCostStatuses.Cancelled, cancelled.Status);
    }

    [Fact]
    public void TypesAndMethods_ListTheAllowedValues()
    {
        Assert.Equal(["freight", "duty", "insurance", "handling", "other"], LandedCostTypes.CostTypes);
        Assert.Equal(["value", "weight", "quantity"], LandedCostTypes.Methods);
    }

    [Fact]
    public void AddLandedCost_AccumulatesOnTheReceiptAndItsLine()
    {
        var receipt = new PurchaseReceipt(Guid.NewGuid(), "RCV-1", Day, Guid.NewGuid());
        var line = new PurchaseReceiptLine(receipt.Id, Guid.NewGuid(), 1m, 1m, 0m);

        receipt.AddLandedCost(10.5m);
        receipt.AddLandedCost(2m);
        line.AddLandedCost(3m);

        Assert.Equal(12.5m, receipt.LandedCostAmount);
        Assert.Equal(3m, line.LandedCostAmount);
    }

    [Fact]
    public void Allocation_KeepsItsFigures()
    {
        var cost = Guid.NewGuid();
        var receipt = Guid.NewGuid();
        var line = Guid.NewGuid();
        var tenant = Guid.NewGuid();
        var allocation = new LandedCostAllocation(cost, receipt, line, 4m, 2m);

        allocation.AssignTenant(tenant);

        Assert.Equal((cost, receipt, line, 4m, 2m), (allocation.LandedCostId, allocation.PurchaseReceiptId, allocation.PurchaseReceiptLineId, allocation.BasisValue, allocation.AllocatedAmount));
        Assert.Equal(tenant, allocation.TenantId);
        Assert.Null(allocation.StockItemId);
    }

    [Fact]
    public void LinkJournalEntry_KeepsTheEntryThatBookedThePosting()
    {
        var cost = new LandedCost("LC-1", "freight", "by_value", 10m, "EUR", Day);
        var entry = Guid.NewGuid();

        cost.LinkJournalEntry(entry);

        Assert.Equal(entry, cost.JournalEntryId);
    }
}
