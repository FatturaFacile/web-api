// <copyright file="ValuationEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Domain.Inventory;

public sealed class ValuationEntitiesTests
{
    [Fact]
    public void Snapshot_RecordsTheFigures_AndRefusesABlankMethod()
    {
        var warehouse = Guid.NewGuid();
        var item = Guid.NewGuid();
        var snapshot = new StockValuationSnapshot(warehouse, item, new DateOnly(2026, 12, 12));
        var company = Guid.NewGuid();
        var tenant = Guid.NewGuid();

        snapshot.AssignTenant(tenant);
        snapshot.AssignCompany(company);
        snapshot.Record("fifo", 10m, 2.5m, 25m);

        Assert.Equal((warehouse, item, new DateOnly(2026, 12, 12), tenant, company), (snapshot.WarehouseId, snapshot.StockItemId, snapshot.SnapshotDate, snapshot.TenantId, snapshot.CompanyId));
        Assert.Equal(("fifo", 10m, 2.5m, 25m), (snapshot.ValuationMethod, snapshot.QuantityOnHand, snapshot.UnitCost, snapshot.TotalValuation));
        Assert.Throws<ArgumentException>(() => snapshot.Record(" ", 1m, 1m, 1m));
    }

    [Fact]
    public void Warehouse_Rename_TrimsAndRefusesBlankValues()
    {
        var warehouse = new Warehouse("OLD", "Old name");

        warehouse.Rename(" NEW ", " New name ");

        Assert.Equal(("NEW", "New name"), (warehouse.Code, warehouse.Name));
        Assert.Throws<ArgumentException>(() => warehouse.Rename(" ", "Name"));
        Assert.Throws<ArgumentException>(() => warehouse.Rename("CODE", string.Empty));
    }

    [Fact]
    public void Category_KeepsItsLedgerAccounts()
    {
        var category = new StockItemCategory("CAT", "Goods");
        var inventory = Guid.NewGuid();
        var cogs = Guid.NewGuid();

        category.SetAccounts(inventory, cogs, null, null);

        Assert.Equal(inventory, category.InventoryAccountId);
        Assert.Equal(cogs, category.CogsAccountId);
        Assert.Null(category.PpvAccountId);
        Assert.Null(category.LandedCostClearingAccountId);
    }

    [Fact]
    public void Item_CanOverrideTheValuationMethodOfItsCategory()
    {
        var item = new StockItem(Guid.NewGuid(), "SKU", "Item");

        item.SetValuationMethod("standard_cost");
        Assert.Equal("standard_cost", item.ValuationMethod);
        item.SetValuationMethod(null);
        Assert.Null(item.ValuationMethod);
    }
}
