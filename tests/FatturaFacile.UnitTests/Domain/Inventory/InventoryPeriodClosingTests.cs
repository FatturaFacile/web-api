// <copyright file="InventoryPeriodClosingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Domain.Inventory;

public sealed class InventoryPeriodClosingTests
{
    private static readonly DateTime Now = new(2026, 12, 1, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Constructor_StartsClosedWithTheGenericStandard()
    {
        var warehouse = Guid.NewGuid();

        var closing = new InventoryPeriodClosing(warehouse, "2026-11");

        Assert.Equal((warehouse, "2026-11", InventoryPeriodClosing.Closed, InventoryPeriodClosing.GenericStandard), (closing.WarehouseId, closing.Period, closing.Status, closing.AccountingStandard));
        Assert.True(closing.IsClosed);
        Assert.Null(closing.GlInventoryBalance);
        Assert.Null(closing.TenantId);
        Assert.Null(closing.CompanyId);
    }

    [Fact]
    public void AssignTenantAndCompany_StoreTheScope()
    {
        var closing = new InventoryPeriodClosing(Guid.NewGuid(), "2026-11");
        var tenant = Guid.NewGuid();
        var company = Guid.NewGuid();

        closing.AssignTenant(tenant);
        closing.AssignCompany(company);

        Assert.Equal((tenant, company), (closing.TenantId, closing.CompanyId));
    }

    [Fact]
    public void Close_FreezesTheFiguresAndClearsTheLedgerAndReopeningFields()
    {
        var closing = new InventoryPeriodClosing(Guid.NewGuid(), "2026-11");
        var user = Guid.NewGuid();
        closing.Reopen(user, Now, "Wrong count");
        closing.RecordLedger(10m, 5m, Guid.NewGuid());

        closing.Close(new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 30), new InventoryPeriodFigures(3, 12.5m, 99.99m), 2, user, Now);

        Assert.Equal((new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 30)), (closing.PeriodStart, closing.PeriodEnd));
        Assert.Equal((3, 12.5m, 99.99m, 2), (closing.ItemsCount, closing.TotalQuantity, closing.TotalValuation, closing.Version));
        Assert.True(closing.IsClosed);
        Assert.Null(closing.GlInventoryBalance);
        Assert.Equal(0m, closing.GlAdjustment);
        Assert.Equal((user, Now), (closing.ClosedBy, closing.ClosedAt));
        Assert.Null(closing.ReopenedBy);
        Assert.Null(closing.ReopenedAt);
        Assert.Null(closing.ReopenReason);
    }

    [Fact]
    public void Close_RefusesMissingFigures()
    {
        var closing = new InventoryPeriodClosing(Guid.NewGuid(), "2026-11");

        _ = Assert.Throws<ArgumentNullException>(() => closing.Close(new DateOnly(2026, 11, 1), new DateOnly(2026, 11, 30), null!, 1, null, Now));
    }

    [Fact]
    public void RecordLedger_KeepsTheEarlierJournalWhenNoneIsPosted()
    {
        var closing = new InventoryPeriodClosing(Guid.NewGuid(), "2026-11");
        var journal = Guid.NewGuid();

        closing.RecordLedger(100m, 40m, journal);
        closing.RecordLedger(140m, 0m, null);

        Assert.Equal((140m, 0m, journal), (closing.GlInventoryBalance, closing.GlAdjustment, closing.JournalEntryId));
    }

    [Fact]
    public void Reopen_RecordsWhoWhenAndWhy()
    {
        var closing = new InventoryPeriodClosing(Guid.NewGuid(), "2026-11");
        var user = Guid.NewGuid();

        closing.Reopen(user, Now, "Late delivery note");

        Assert.False(closing.IsClosed);
        Assert.Equal((InventoryPeriodClosing.Reopened, user, Now, "Late delivery note"), (closing.Status, closing.ReopenedBy, closing.ReopenedAt, closing.ReopenReason));
    }

    [Fact]
    public void Line_KeepsTheValuationOfOneItem()
    {
        var closing = Guid.NewGuid();
        var item = Guid.NewGuid();
        var tenant = Guid.NewGuid();

        var line = new InventoryPeriodClosingLine(closing, item, "weighted_average", 4m, 2.5m, 10m);
        line.AssignTenant(tenant);

        Assert.Equal((closing, item, "weighted_average", 4m, 2.5m, 10m, tenant), (line.InventoryPeriodClosingId, line.StockItemId, line.ValuationMethod, line.QuantityOnHand, line.UnitCost, line.TotalValuation, line.TenantId));
    }
}
