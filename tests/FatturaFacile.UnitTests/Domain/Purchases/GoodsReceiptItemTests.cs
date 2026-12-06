// <copyright file="GoodsReceiptItemTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.Domain.Purchases;

public sealed class GoodsReceiptItemTests
{
    [Fact]
    public void New_TrimsTheDescription()
    {
        var receipt = Guid.NewGuid();

        var item = new GoodsReceiptItem(receipt, " Paper ", 4m, 1.5m);

        Assert.Equal((receipt, "Paper", 4m, 1.5m), (item.GoodsReceiptId, item.Description, item.Quantity, item.UnitCost));
        Assert.Null(item.PurchaseOrderItemId);
        Assert.Null(item.ProductId);
        Assert.Null(item.TenantId);
    }

    [Fact]
    public void New_RequiresADescription() =>
        Assert.Throws<ArgumentException>(() => new GoodsReceiptItem(Guid.NewGuid(), string.Empty, 1m, 0m));

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public void New_RequiresAPositiveQuantity(int quantity) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new GoodsReceiptItem(Guid.NewGuid(), "x", quantity, 0m));

    [Fact]
    public void New_RejectsANegativeUnitCost() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new GoodsReceiptItem(Guid.NewGuid(), "x", 1m, -1m));

    [Fact]
    public void Setters_ChangeTheFields()
    {
        var item = new GoodsReceiptItem(Guid.NewGuid(), "x", 1m, 0m);
        var orderItem = Guid.NewGuid();
        var product = Guid.NewGuid();
        var tenant = Guid.NewGuid();

        item.SetSource(orderItem, product);
        item.AssignTenant(tenant);

        Assert.Equal((orderItem, product, tenant), (item.PurchaseOrderItemId, item.ProductId, item.TenantId));
    }
}
