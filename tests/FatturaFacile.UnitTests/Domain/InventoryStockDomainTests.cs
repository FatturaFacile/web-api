// <copyright file="InventoryStockDomainTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Domain;

public sealed class InventoryStockDomainTests
{
    private static readonly DateTime Now = new(2026, 12, 10, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Adjustment_FollowsTheApprovalLifecycle()
    {
        var creator = Guid.CreateVersion7();
        var approver = Guid.CreateVersion7();
        var adjustment = new InventoryAdjustment(Guid.CreateVersion7(), "ADJ-2026-0001", "scrap", creator);

        Assert.Equal(InventoryAdjustment.Approved, adjustment.Status);
        adjustment.SetValue(-12.5m, "Broken pallet");
        adjustment.SubmitForApproval();
        Assert.Equal(InventoryAdjustment.PendingApproval, adjustment.Status);
        Assert.True(adjustment.IsLocked);
        adjustment.Approve(approver, Now);
        Assert.Equal(InventoryAdjustment.Approved, adjustment.Status);
        Assert.False(adjustment.IsLocked);
        Assert.Equal(approver, adjustment.ApprovedBy);
        Assert.Equal(Now, adjustment.ApprovedAt);
        Assert.Equal(-12.5m, adjustment.NetValuationChange);
        Assert.Equal("Broken pallet", adjustment.Notes);
        Assert.Equal(creator, adjustment.CreatedByUserId);
    }

    [Fact]
    public void Adjustment_CanBeRejected_AndMarkedAsPostedToTheLedger()
    {
        var adjustment = new InventoryAdjustment(Guid.CreateVersion7(), "ADJ-2026-0002", "found_stock", createdByUserId: null);
        var journal = Guid.CreateVersion7();
        var tenant = Guid.CreateVersion7();

        adjustment.SubmitForApproval();
        adjustment.Reject();
        adjustment.MarkPostedToLedger(journal, Now);
        adjustment.AssignTenant(tenant);
        adjustment.AssignCompany(null);

        Assert.Equal(InventoryAdjustment.Rejected, adjustment.Status);
        Assert.False(adjustment.IsLocked);
        Assert.Equal(journal, adjustment.JournalEntryId);
        Assert.Equal(Now, adjustment.GlPostedAt);
        Assert.Equal(tenant, adjustment.TenantId);
    }

    [Theory]
    [InlineData(StockMovement.In, 5, 5)]
    [InlineData(StockMovement.Out, 5, -5)]
    [InlineData(StockMovement.Adjustment, 5, 5)]
    [InlineData(StockMovement.AdjustmentIn, 5, 5)]
    [InlineData(StockMovement.Transfer, 5, 0)]
    public void Movement_SignsItsQuantityByType(string type, int quantity, int expected)
    {
        var movement = new StockMovement(productId: null, type, quantity);

        Assert.Equal(expected, movement.SignedQuantity);
    }

    [Fact]
    public void Movement_RecordsTheDoubleEntryAndItsExecution()
    {
        var item = Guid.CreateVersion7();
        var source = Guid.CreateVersion7();
        var destination = Guid.CreateVersion7();
        var lot = Guid.CreateVersion7();
        var origin = Guid.CreateVersion7();
        var user = Guid.CreateVersion7();
        var movement = new StockMovement(Guid.CreateVersion7(), StockMovement.Transfer, 3m);

        movement.RecordDoubleEntry(item, source, destination, lot, "PCE", 9m, "TRANSFER");
        movement.Execute("inventory_adjustment", origin, user, Now);

        Assert.Equal(item, movement.StockItemId);
        Assert.Equal(source, movement.SourceLocationId);
        Assert.Equal(destination, movement.DestinationLocationId);
        Assert.Equal(lot, movement.LotId);
        Assert.Equal("PCE", movement.Uom);
        Assert.Equal(9m, movement.TotalValuation);
        Assert.Equal("TRANSFER", movement.MovementType);
        Assert.Equal("inventory_adjustment", movement.OriginDocumentType);
        Assert.Equal(origin, movement.OriginDocumentId);
        Assert.Equal(user, movement.ExecutedByUserId);
        Assert.Equal(Now, movement.ExecutedAt);
    }

    [Fact]
    public void Item_ClassifiesAndOverridesItsAbcClass()
    {
        var item = new StockItem(Guid.CreateVersion7(), "SKU-1", "Item");

        item.Classify("B", Now);
        Assert.Equal("B", item.AbcClass);
        Assert.False(item.AbcClassLocked);

        item.OverrideClass("A", "Strategic", Now.AddDays(1));
        Assert.Equal("A", item.AbcClass);
        Assert.True(item.AbcClassLocked);
        Assert.Equal("Strategic", item.AbcOverrideReason);

        item.OverrideClass(abcClass: null, "Released", Now.AddDays(2));
        Assert.False(item.AbcClassLocked);
        Assert.Null(item.AbcOverrideReason);
        Assert.Equal("A", item.AbcClass);
    }

    [Fact]
    public void Item_DescribesItself()
    {
        var item = new StockItem(Guid.CreateVersion7(), "SKU-2", "Widget");
        var company = Guid.CreateVersion7();
        var product = Guid.CreateVersion7();

        item.Link(company, product);
        item.Describe("Desc", "4006381333931", "CUSTOM", "KGM", "serial");
        item.SetCostAndSize(2m, 2.5m, 1.5m, 0.02m);
        item.SetPickingRules("fefo", "expiry", 30, "best_before");
        item.SetActive(isActive: false);

        Assert.Equal(company, item.CompanyId);
        Assert.Equal(product, item.ProductId);
        Assert.Equal("4006381333931", item.BarcodeEan13);
        Assert.Equal("KGM", item.Uom);
        Assert.Equal("serial", item.TrackingType);
        Assert.Equal(2.5m, item.CurrentMovingAverageCost);
        Assert.Equal(1.5m, item.WeightKg);
        Assert.Equal("fefo", item.PickingStrategy);
        Assert.Equal(30, item.MinRemainingShelfLifeDays);
        Assert.False(item.IsActive);
    }

    [Fact]
    public void Bin_AppliesItsRules()
    {
        var bin = new WarehouseBin(Guid.CreateVersion7(), "B1", "BIN-1");

        bin.SetTypes("picking", "flow_rack");
        bin.SetCapacity(100m, 50m, 2m, 3);
        bin.SetLock(isLocked: true, "Count");
        bin.SetGeometry(4, 1m, 2m, 3m, 10m, 20m, 30m);
        bin.SetRules(allowMixedSkus: false, allowMixedLots: false, isHazmatAllowed: true, -5m, 25m, "A");

        Assert.Equal("picking", bin.BinType);
        Assert.Equal("flow_rack", bin.StorageType);
        Assert.Equal(100m, bin.MaxQuantity);
        Assert.Equal(3, bin.MaxHandlingUnits);
        Assert.True(bin.IsLocked);
        Assert.Equal("Count", bin.BlockReason);
        Assert.Equal(4, bin.PickSequence);
        Assert.Equal(30m, bin.HeightCm);
        Assert.False(bin.AllowMixedLots);
        Assert.True(bin.IsHazmatAllowed);
        Assert.Equal(-5m, bin.MinTempC);
        Assert.Equal("A", bin.AbcVelocityClass);
        Assert.Throws<ArgumentException>(() => bin.SetTypes(" ", "flow_rack"));
        Assert.Throws<ArgumentException>(() => bin.SetTypes("picking", string.Empty));
    }

    [Fact]
    public void Quant_TracksOnHandAndReserved()
    {
        var quant = new StockQuant(Guid.CreateVersion7(), Guid.CreateVersion7(), lotId: null);

        quant.Add(10m);
        quant.SetReserved(4m);
        quant.Add(-2m);
        quant.AssignCompany(null);

        Assert.Equal(8m, quant.QuantityOnHand);
        Assert.Equal(4m, quant.QuantityAvailable);
        quant.SetReserved(20m);
        Assert.Equal(0m, quant.QuantityAvailable);
    }
}
