// <copyright file="InventoryReservationSerialErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class InventoryReservationSerialErrorsTests
{
    [Fact]
    public void ReservationErrors_CarryTheirCodeAndField()
    {
        var expiry = InventoryReservationErrors.ExpiryInPast();

        Assert.Equal((InventoryReservationErrors.ExpiryNotInFuture, "expires_at"), (expiry.Code, expiry.Field));
        Assert.Equal("The expires at field must be a date after now.", expiry.Message);
    }

    [Fact]
    public void SerialErrors_CarryTheirCodesAndFields()
    {
        var taken = InventorySerialErrors.SerialTaken();
        var denied = InventorySerialErrors.BlockNotAllowed();
        var warranty = InventorySerialErrors.WarrantyBeforeStart();

        Assert.Equal((InventorySerialErrors.SerialNumberInUse, "serial_number"), (taken.Code, taken.Field));
        Assert.Equal(InventorySerialErrors.SerialBlockDenied, denied.Code);
        Assert.Equal((InventorySerialErrors.WarrantyEndsBeforeStart, "warranty_end_date"), (warranty.Code, warranty.Field));
        Assert.Equal("inventory.serials.block", InventorySerialErrors.BlockPermission);
    }
}
