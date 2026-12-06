// <copyright file="GoodsReceiptTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.Domain.Purchases;

public sealed class GoodsReceiptTests
{
    [Fact]
    public void New_TrimsTheNumber()
    {
        var supplier = Guid.NewGuid();

        var receipt = new GoodsReceipt(supplier, " GR-2026-0001 ", new DateOnly(2026, 3, 1));

        Assert.Equal((supplier, "GR-2026-0001", new DateOnly(2026, 3, 1)), (receipt.SupplierId, receipt.ReceiptNumber, receipt.Date));
        Assert.Null(receipt.PurchaseOrderId);
        Assert.Null(receipt.Notes);
        Assert.Null(receipt.TenantId);
    }

    [Fact]
    public void New_RequiresANumber() =>
        Assert.Throws<ArgumentException>(() => new GoodsReceipt(Guid.NewGuid(), " ", new DateOnly(2026, 3, 1)));

    [Fact]
    public void Setters_ChangeTheFields()
    {
        var receipt = new GoodsReceipt(Guid.NewGuid(), "GR-1", new DateOnly(2026, 3, 1));
        var order = Guid.NewGuid();
        var tenant = Guid.NewGuid();

        receipt.SetPurchaseOrder(order);
        receipt.SetNotes(" note ");
        receipt.AssignTenant(tenant);

        Assert.Equal((order, "note", tenant), (receipt.PurchaseOrderId, receipt.Notes, receipt.TenantId));
        receipt.SetNotes(null);
        Assert.Null(receipt.Notes);
    }
}
