// <copyright file="SalesOrderItemTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class SalesOrderItemTests
{
    [Fact]
    public void New_StoresTheValuesAndTheDefaults()
    {
        var order = Guid.NewGuid();

        var item = new SalesOrderItem(order, " Widget ", 2m, 10m, 22m);

        Assert.Equal((order, "Widget", 2m, 10m, 22m), (item.SalesOrderId, item.Description, item.Quantity, item.UnitPrice, item.TaxRate));
        Assert.Equal((0, 0m, 0m, "EA", 0m), (item.Position, item.DiscountPercentage, item.LineTotal, item.Uom, item.CostPrice));
        Assert.Equal((0m, 0m, 0m), (item.QuantityDelivered, item.QuantityReserved, item.QuantityInvoiced));
        Assert.Null(item.Notes);
        Assert.Null(item.ProductId);
    }

    [Fact]
    public void New_RejectsABlankDescription() =>
        Assert.Throws<ArgumentException>(() => new SalesOrderItem(Guid.NewGuid(), " ", 1m, 1m, 0m));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void New_RequiresAPositiveQuantity(int quantity) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new SalesOrderItem(Guid.NewGuid(), "x", quantity, 1m, 0m));

    [Fact]
    public void New_RejectsANegativePrice() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new SalesOrderItem(Guid.NewGuid(), "x", 1m, -1m, 0m));

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void New_RequiresATaxRateBetweenZeroAndOneHundred(int rate) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new SalesOrderItem(Guid.NewGuid(), "x", 1m, 1m, rate));

    [Fact]
    public void Setters_ChangeTheLine()
    {
        var item = NewItem();
        var product = Guid.NewGuid();
        var tenant = Guid.NewGuid();

        item.SetPosition(3);
        item.SetProduct(product);
        item.AssignTenant(tenant);
        item.SetAmounts(10m, 18m);
        item.SetCostPrice(4m);
        item.SetUom(" KG ");
        item.SetNotes(" fragile ");

        Assert.Equal((3, product, tenant), (item.Position, item.ProductId, item.TenantId));
        Assert.Equal((10m, 18m, 4m, "KG", "fragile"), (item.DiscountPercentage, item.LineTotal, item.CostPrice, item.Uom, item.Notes));
    }

    [Fact]
    public void SetUom_WithoutAValueRestoresTheDefault()
    {
        var item = NewItem();
        item.SetUom("KG");

        item.SetUom(null);

        Assert.Equal(SalesOrderItem.DefaultUom, item.Uom);
    }

    [Fact]
    public void SetPosition_RejectsANegativePosition() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => NewItem().SetPosition(-1));

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void SetAmounts_RequiresADiscountBetweenZeroAndOneHundred(int discount) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => NewItem().SetAmounts(discount, 0m));

    [Fact]
    public void SetCostPrice_RejectsANegativeCost() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => NewItem().SetCostPrice(-1m));

    [Theory]
    [InlineData(0, 0, 0, false, false, 10)]
    [InlineData(2, 0, 0, true, true, 8)]
    [InlineData(0, 0, 1, true, true, 10)]
    [InlineData(0, 3, 0, false, true, 10)]
    public void Fulfillment_DrivesTheMovementAndLockFlags(int delivered, int reserved, int invoiced, bool movements, bool locked, decimal open)
    {
        var item = NewItem();

        item.SetFulfillment(delivered, reserved, invoiced);

        Assert.Equal((movements, locked, open), (item.HasMovements, item.IsLocked, item.OpenQuantity));
    }

    [Theory]
    [InlineData(-1, 0, 0)]
    [InlineData(0, -1, 0)]
    [InlineData(0, 0, -1)]
    public void SetFulfillment_RejectsNegativeQuantities(int delivered, int reserved, int invoiced) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => NewItem().SetFulfillment(delivered, reserved, invoiced));

    private static SalesOrderItem NewItem() => new(Guid.NewGuid(), "Widget", 10m, 5m, 22m);
}
