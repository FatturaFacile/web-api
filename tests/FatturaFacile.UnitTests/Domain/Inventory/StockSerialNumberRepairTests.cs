// <copyright file="StockSerialNumberRepairTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Domain.Inventory;

public sealed class StockSerialNumberRepairTests
{
    [Fact]
    public void RecordSale_StoresTheCustomerAndThePurchase()
    {
        var serial = new StockSerialNumber(Guid.CreateVersion7(), "SN-1");
        var customer = Guid.CreateVersion7();

        serial.RecordSale(customer, new DateOnly(2026, 1, 5), 99.9m, "CHF", "Two years");

        Assert.Equal((customer, new DateOnly(2026, 1, 5), 99.9m, "CHF", "Two years"), (serial.ContactId, serial.PurchaseDate, serial.PurchaseValue, serial.PurchaseCurrency, serial.WarrantyTerms));
    }

    [Fact]
    public void SetStatus_ChangesTheStatusOnly_AndNeedsOne()
    {
        var serial = new StockSerialNumber(Guid.CreateVersion7(), "SN-1");
        var bin = Guid.CreateVersion7();
        serial.Place(StockSerialNumber.InStock, bin, null);

        serial.SetStatus(StockSerialNumber.InRepair);

        Assert.Equal((StockSerialNumber.InRepair, bin), (serial.Status, serial.CurrentWarehouseBinId));
        Assert.Throws<ArgumentException>(() => serial.SetStatus(" "));
    }
}
