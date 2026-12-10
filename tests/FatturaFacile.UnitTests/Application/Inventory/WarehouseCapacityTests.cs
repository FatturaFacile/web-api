// <copyright file="WarehouseCapacityTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Bins;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class WarehouseCapacityTests
{
    [Fact]
    public void Fits_ComparesQuantityWeightAndVolumeWithTheLimits()
    {
        var bin = new WarehouseBin(Guid.CreateVersion7(), "B", "BIN");
        bin.SetCapacity(100m, 50m, 1m, null);
        var item = new StockItem(Guid.CreateVersion7(), "S", "Item");
        item.SetCostAndSize(1m, 1m, 2m, 0.01m);
        var occupancy = new BinOccupancyDto("60.0000", "20.0000", "0.5000", 1);

        Assert.True(WarehouseCapacityService.Fits(bin, item, 15m, occupancy));
        Assert.False(WarehouseCapacityService.Fits(bin, item, 41m, occupancy));
        Assert.False(WarehouseCapacityService.Fits(bin, item, 16m, occupancy));
        Assert.False(WarehouseCapacityService.Fits(bin, item, 51m, new BinOccupancyDto("0.0000", "0.0000", "0.5000", 0)));
    }

    [Fact]
    public void Fits_IgnoresLimitsThatAreNotSetAndSizesThatAreUnknown()
    {
        var unlimited = new WarehouseBin(Guid.CreateVersion7(), "B", "BIN");
        var limited = new WarehouseBin(Guid.CreateVersion7(), "B2", "BIN2");
        limited.SetCapacity(null, 1m, 1m, null);
        var unsized = new StockItem(Guid.CreateVersion7(), "S", "Item");
        var occupancy = new BinOccupancyDto("1000.0000", "1000.0000", "1000.0000", 9);

        Assert.True(WarehouseCapacityService.Fits(unlimited, unsized, 9999m, occupancy));
        Assert.True(WarehouseCapacityService.Fits(limited, unsized, 9999m, occupancy));
    }

    [Fact]
    public void Fits_RequiresItsArguments()
    {
        var bin = new WarehouseBin(Guid.CreateVersion7(), "B", "BIN");
        var item = new StockItem(Guid.CreateVersion7(), "S", "Item");
        var occupancy = new BinOccupancyDto("0", "0", "0", 0);

        Assert.Throws<ArgumentNullException>(() => WarehouseCapacityService.Fits(null!, item, 1m, occupancy));
        Assert.Throws<ArgumentNullException>(() => WarehouseCapacityService.Fits(bin, null!, 1m, occupancy));
        Assert.Throws<ArgumentNullException>(() => WarehouseCapacityService.Fits(bin, item, 1m, null!));
    }

    [Fact]
    public void Errors_CarryTheirCodesAndParameters()
    {
        var manager = InventoryErrors.NotManager();
        var decision = InventoryErrors.AdjustmentDecisionNotAllowed();
        var stock = InventoryErrors.NotEnoughStock("BIN-1", 12.5m, 3m);
        var outside = InventoryErrors.BinOutsideWarehouse();
        var shares = InventoryErrors.AbcSharesInvalid();

        Assert.Equal(InventoryErrors.ManagerRequired, manager.Code);
        Assert.Equal(InventoryErrors.AdjustmentDecisionDenied, decision.Code);
        Assert.Equal(InventoryErrors.InsufficientStock, stock.Code);
        Assert.Equal("lines", stock.Field);
        Assert.Equal("BIN-1", stock.Parameters["bin"]);
        Assert.Equal("12.5000", stock.Parameters["required"]);
        Assert.Equal("3.0000", stock.Parameters["available"]);
        Assert.Contains("BIN-1", stock.Message, StringComparison.Ordinal);
        Assert.Equal(InventoryErrors.BinsOutsideWarehouse, outside.Code);
        Assert.Equal(InventoryErrors.InvalidAbcShares, shares.Code);
        Assert.Equal("a_share", shares.Field);
    }

    [Fact]
    public void Options_DefaultTheApprovalThresholdTo500()
    {
        Assert.Equal(500m, new InventoryOptions().AdjustmentApprovalThreshold);
        Assert.Equal("Inventory", InventoryOptions.SectionName);
    }
}
