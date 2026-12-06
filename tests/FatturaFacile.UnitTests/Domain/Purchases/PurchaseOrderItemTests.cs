// <copyright file="PurchaseOrderItemTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.Domain.Purchases;

public sealed class PurchaseOrderItemTests
{
    [Fact]
    public void New_TrimsTheDescriptionAndStartsUnreceived()
    {
        var order = Guid.NewGuid();

        var item = new PurchaseOrderItem(order, " Paper ", 10m, 2.5m, 22m);

        Assert.Equal((order, "Paper", 10m, 2.5m, 22m), (item.PurchaseOrderId, item.Description, item.Quantity, item.UnitPrice, item.TaxRate));
        Assert.Equal((0, 0m, 0m, 10m), (item.Position, item.LineTotal, item.QuantityReceived, item.OpenQuantity));
        Assert.Null(item.ProductId);
        Assert.Null(item.TenantId);
    }

    [Fact]
    public void New_RequiresADescription() =>
        Assert.Throws<ArgumentException>(() => new PurchaseOrderItem(Guid.NewGuid(), " ", 1m, 1m, 0m));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void New_RequiresAPositiveQuantity(int quantity) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new PurchaseOrderItem(Guid.NewGuid(), "x", quantity, 1m, 0m));

    [Fact]
    public void New_RejectsANegativeUnitPrice() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new PurchaseOrderItem(Guid.NewGuid(), "x", 1m, -0.01m, 0m));

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void New_RequiresATaxRateBetweenZeroAndOneHundred(int rate) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new PurchaseOrderItem(Guid.NewGuid(), "x", 1m, 1m, rate));

    [Theory]
    [InlineData(0)]
    [InlineData(100)]
    public void New_AcceptsTheBoundaryTaxRates(int rate) =>
        Assert.Equal(rate, new PurchaseOrderItem(Guid.NewGuid(), "x", 1m, 1m, rate).TaxRate);

    [Fact]
    public void Setters_ChangeTheFields()
    {
        var item = new PurchaseOrderItem(Guid.NewGuid(), "x", 1m, 1m, 0m);
        var product = Guid.NewGuid();
        var tenant = Guid.NewGuid();

        item.SetPosition(3);
        item.SetProduct(product);
        item.SetLineTotal(12.5m);
        item.AssignTenant(tenant);

        Assert.Equal((3, product, 12.5m, tenant), (item.Position, item.ProductId, item.LineTotal, item.TenantId));
        Assert.Throws<ArgumentOutOfRangeException>(() => item.SetPosition(-1));
    }

    [Fact]
    public void Receive_AccumulatesAndReducesTheOpenQuantity()
    {
        var item = new PurchaseOrderItem(Guid.NewGuid(), "x", 5m, 1m, 0m);

        item.Receive(2m);
        item.Receive(3m);

        Assert.Equal((5m, 0m), (item.QuantityReceived, item.OpenQuantity));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(6)]
    public void Receive_RejectsAQuantityOutsideTheOpenRange(int quantity) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new PurchaseOrderItem(Guid.NewGuid(), "x", 5m, 1m, 0m).Receive(quantity));
}
