// <copyright file="InventoryTraceabilityErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class InventoryTraceabilityErrorsTests
{
    [Fact]
    public void Errors_CarryTheirCodesFieldsAndParameters()
    {
        var outside = InventoryErrors.TransferBinsOutside();
        var lot = InventoryErrors.RestrictedLot("LOT-1", "blocked");
        var serial = InventoryErrors.RestrictedSerial("SN-1", "scrapped");
        var recall = InventoryErrors.LotRecallNotAllowed();
        var pdf = InventoryErrors.PdfNotAvailable();
        var stock = InventoryErrors.NotEnoughStock("BIN-1", 2m, 1m, "quantity");

        Assert.Equal(InventoryErrors.TransferBinsOutsideWarehouse, outside.Code);
        Assert.Equal("destination_bin_id", outside.Field);
        Assert.Equal(InventoryErrors.LotRestricted, lot.Code);
        Assert.Equal("Lot LOT-1 is blocked and cannot be used for internal_transfer.", lot.Message);
        Assert.Equal("LOT-1", lot.Parameters["lot"]);
        Assert.Equal(InventoryErrors.SerialRestricted, serial.Code);
        Assert.Equal("scrapped", serial.Parameters["status"]);
        Assert.Equal(InventoryErrors.LotRecallDenied, recall.Code);
        Assert.Equal(InventoryErrors.PdfUnavailable, pdf.Code);
        Assert.Equal("format", pdf.Field);
        Assert.Equal("quantity", stock.Field);
    }
}
