// <copyright file="SalesReturnItemTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class SalesReturnItemTests
{
    [Fact]
    public void New_StartsResellableForRestock()
    {
        var salesReturn = Guid.NewGuid();

        var item = new SalesReturnItem(salesReturn, " Widget ", 2m);

        Assert.Equal((salesReturn, "Widget", 2m, 0m), (item.SalesReturnId, item.Description, item.Quantity, item.QuantityReceived));
        Assert.Equal((SalesReturnConditions.Resellable, true), (item.Condition, item.Restock));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void New_RequiresAPositiveQuantity(int quantity) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new SalesReturnItem(Guid.NewGuid(), "Widget", quantity));

    [Fact]
    public void New_RequiresADescription() =>
        Assert.Throws<ArgumentException>(() => new SalesReturnItem(Guid.NewGuid(), " ", 1m));

    [Fact]
    public void AssignTenant_SetSourcesAndSetPricing_StoreTheirValues()
    {
        var tenant = Guid.NewGuid();
        var (noteItem, invoiceItem, orderItem, product) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var item = new SalesReturnItem(Guid.NewGuid(), "Widget", 1m);

        item.AssignTenant(tenant);
        item.SetSources(noteItem, invoiceItem, orderItem, product);
        item.SetPricing(10m, 22m, 5m);

        Assert.Equal(tenant, item.TenantId);
        Assert.Equal((noteItem, invoiceItem, orderItem, product), (item.DeliveryNoteItemId, item.InvoiceItemId, item.SalesOrderItemId, item.ProductId));
        Assert.Equal((10m, 22m, 5m), (item.UnitPrice, item.TaxRate, item.DiscountPercentage));
    }

    [Fact]
    public void SetHandling_ChangesTheConditionAndTheRestockFlag()
    {
        var item = new SalesReturnItem(Guid.NewGuid(), "Widget", 1m);

        item.SetHandling(SalesReturnConditions.Damaged, restock: false);

        Assert.Equal((SalesReturnConditions.Damaged, false), (item.Condition, item.Restock));
    }

    [Fact]
    public void SetHandling_KeepsWhatIsNotGiven()
    {
        var item = new SalesReturnItem(Guid.NewGuid(), "Widget", 1m);
        item.SetHandling(SalesReturnConditions.Damaged, restock: false);

        item.SetHandling(condition: null, restock: null);

        Assert.Equal((SalesReturnConditions.Damaged, false), (item.Condition, item.Restock));
    }

    [Fact]
    public void SetHandling_RejectsAnUnknownCondition() =>
        Assert.Throws<ArgumentException>(() => new SalesReturnItem(Guid.NewGuid(), "Widget", 1m).SetHandling("lost", restock: null));

    [Fact]
    public void Receive_StoresTheReceivedQuantity()
    {
        var item = new SalesReturnItem(Guid.NewGuid(), "Widget", 3m);

        item.Receive(2m);

        Assert.Equal(2m, item.QuantityReceived);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(4)]
    public void Receive_RejectsAQuantityOutOfRange(int received) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new SalesReturnItem(Guid.NewGuid(), "Widget", 3m).Receive(received));
}
