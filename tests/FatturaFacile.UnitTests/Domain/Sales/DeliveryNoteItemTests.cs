// <copyright file="DeliveryNoteItemTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class DeliveryNoteItemTests
{
    [Fact]
    public void New_StoresTheLineWithTheDefaults()
    {
        var note = Guid.NewGuid();

        var item = new DeliveryNoteItem(note, " Widget ", 2m, 10m, 22m);

        Assert.Equal((note, "Widget", 2m, 10m, 22m), (item.DeliveryNoteId, item.Description, item.Quantity, item.UnitPrice, item.TaxRate));
        Assert.Equal(0, item.Position);
        Assert.Equal(0m, item.InvoicedQuantity);
        Assert.Null(item.Uom);
        Assert.Null(item.SalesOrderItemId);
        Assert.Null(item.ProductId);
        Assert.Null(item.TenantId);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void New_RequiresADescription(string description) =>
        Assert.Throws<ArgumentException>(() => new DeliveryNoteItem(Guid.NewGuid(), description, 1m, 1m, 0m));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void New_RequiresAPositiveQuantity(int quantity) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new DeliveryNoteItem(Guid.NewGuid(), "x", quantity, 1m, 0m));

    [Fact]
    public void New_RejectsANegativePrice() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new DeliveryNoteItem(Guid.NewGuid(), "x", 1m, -1m, 0m));

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void New_RequiresATaxRateBetween0And100(int rate) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new DeliveryNoteItem(Guid.NewGuid(), "x", 1m, 1m, rate));

    [Fact]
    public void Setters_ChangeTheFields()
    {
        var item = NewItem();
        var tenant = Guid.NewGuid();
        var orderItem = Guid.NewGuid();
        var product = Guid.NewGuid();

        item.AssignTenant(tenant);
        item.SetPosition(4);
        item.SetReferences(orderItem, product);
        item.SetUom(" PCE ");

        Assert.Equal((tenant, 4, orderItem, product, "PCE"), (item.TenantId, item.Position, item.SalesOrderItemId, item.ProductId, item.Uom));
        item.SetUom(" ");
        Assert.Null(item.Uom);
    }

    [Fact]
    public void SetPosition_RejectsANegativePosition() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => NewItem().SetPosition(-1));

    [Fact]
    public void SetUom_RejectsAValueThatIsTooLong() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => NewItem().SetUom(new string('u', DeliveryNoteItem.UomMaxLength + 1)));

    private static DeliveryNoteItem NewItem() => new(Guid.NewGuid(), "Widget", 1m, 5m, 22m);
}
