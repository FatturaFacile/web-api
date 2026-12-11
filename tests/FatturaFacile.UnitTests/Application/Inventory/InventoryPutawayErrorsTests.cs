// <copyright file="InventoryPutawayErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class InventoryPutawayErrorsTests
{
    [Fact]
    public void PortalAndReservationErrors_CarryTheirCodesMessagesAndParameters()
    {
        var decided = InventoryErrors.PortalRequestAlreadyDecided();
        var uncovered = InventoryErrors.ReservationNotCovered("SKU-1", 600m, 500m);

        Assert.Equal(InventoryErrors.PortalRequestDecided, decided.Code);
        Assert.Equal("This request was already decided.", decided.Message);
        Assert.Equal(InventoryErrors.ReservationShort, uncovered.Code);
        Assert.Equal("Insufficient available stock of [SKU-1]. Required: 600.0000, Available: 500.0000.", uncovered.Message);
        Assert.Equal("SKU-1", uncovered.Parameters["sku"]);
        Assert.Equal("600.0000", uncovered.Parameters["required"]);
        Assert.Equal("500.0000", uncovered.Parameters["available"]);
    }

    [Fact]
    public void PutawayErrors_CarryTheirCodesMessagesAndParameters()
    {
        var unlocated = InventoryErrors.PutawayFromUnlocatedBin();
        var quarantine = InventoryErrors.PutawayOfQuarantine();
        var noBin = InventoryErrors.PutawayWithoutBin("Main", 10m, "SKU-1");
        var otherWarehouse = InventoryErrors.PutawayToOtherWarehouse();
        var refused = InventoryErrors.PutawayBinNotStorable("BIN-1");
        var full = InventoryErrors.PutawayBinFull("BIN-1", 2.5m, "SKU-1");

        Assert.Equal(InventoryErrors.PutawaySourceUnlocated, unlocated.Code);
        Assert.Equal(InventoryErrors.PutawayQuarantine, quarantine.Code);
        Assert.Equal(InventoryErrors.PutawayNoBin, noBin.Code);
        Assert.Equal("No bin of warehouse [Main] can take 10.0000 units of [SKU-1].", noBin.Message);
        Assert.Equal("Main", noBin.Parameters["warehouse"]);
        Assert.Equal("10.0000", noBin.Parameters["quantity"]);
        Assert.Equal(InventoryErrors.PutawayOtherWarehouse, otherWarehouse.Code);
        Assert.Equal(InventoryErrors.PutawayBinRefused, refused.Code);
        Assert.Equal("BIN-1", refused.Parameters["bin"]);
        Assert.Equal(InventoryErrors.PutawayNoCapacity, full.Code);
        Assert.Equal("Bin [BIN-1] lacks the capacity for 2.5000 more units of [SKU-1].", full.Message);
        Assert.Equal("SKU-1", full.Parameters["sku"]);
    }
}
