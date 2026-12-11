// <copyright file="StockSerialNumberRegisterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Domain.Inventory;

public sealed class StockSerialNumberRegisterTests
{
    [Fact]
    public void Setters_StoreTheirValues()
    {
        var serial = new StockSerialNumber(Guid.CreateVersion7(), "SN-1");
        var warehouse = Guid.CreateVersion7();
        var lot = Guid.CreateVersion7();
        var bin = Guid.CreateVersion7();
        var customer = Guid.CreateVersion7();
        var note = Guid.CreateVersion7();
        var invoice = Guid.CreateVersion7();

        serial.LocateIn(warehouse);
        serial.SetLot(lot);
        serial.SetBin(bin);
        serial.SetWarrantyMonths(36);
        serial.SetWarrantyTerms("Return to base");
        serial.SetCustomer(customer);
        serial.SetPurchase(new DateOnly(2026, 3, 1), 99.5m, "CHF");
        serial.SetDocuments(note, invoice);
        serial.SetNotes("Fragile");

        Assert.Equal((warehouse, lot, bin, 36), (serial.CurrentWarehouseId, serial.LotId, serial.CurrentWarehouseBinId, serial.WarrantyMonths));
        Assert.Equal(("Return to base", customer, new DateOnly(2026, 3, 1), 99.5m, "CHF"), (serial.WarrantyTerms, serial.ContactId, serial.PurchaseDate, serial.PurchaseValue, serial.PurchaseCurrency));
        Assert.Equal((note, invoice, "Fragile"), (serial.SalesDeliveryNoteId, serial.InvoiceId, serial.Notes));
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("released", false)]
    [InlineData("quarantine", true)]
    [InlineData("blocked", true)]
    public void IsRestricted_FollowsTheComplianceStatus(string? status, bool restricted)
    {
        var serial = new StockSerialNumber(Guid.CreateVersion7(), "SN-2");

        serial.SetCompliance(status);

        Assert.Equal(restricted, serial.IsRestricted);
    }

    [Fact]
    public void Statuses_ListTheLifecycleAndComplianceValues()
    {
        Assert.Contains(StockSerialNumber.Reserved, StockSerialNumber.Statuses);
        Assert.Contains(StockSerialNumber.Installed, StockSerialNumber.Statuses);
        Assert.Contains(StockSerialNumber.Scrapped, StockSerialNumber.Statuses);
        Assert.Contains(StockSerialNumber.InRepair, StockSerialNumber.Statuses);
        Assert.Equal([StockLot.ComplianceReleased, StockLot.ComplianceQuarantine, StockLot.ComplianceBlocked], StockSerialNumber.ComplianceStatuses);
    }
}
