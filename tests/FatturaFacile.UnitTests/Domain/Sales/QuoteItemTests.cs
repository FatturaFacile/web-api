// <copyright file="QuoteItemTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class QuoteItemTests
{
    [Fact]
    public void Constructor_SetsTheValuesAndTheDefaults()
    {
        var quote = Guid.NewGuid();

        var item = new QuoteItem(quote, "  Widget ", 2m, 10.5m, 22m);

        Assert.Equal(quote, item.QuoteId);
        Assert.Equal("Widget", item.Description);
        Assert.Equal(2m, item.Quantity);
        Assert.Equal(10.5m, item.UnitPrice);
        Assert.Equal(22m, item.TaxRate);
        Assert.Equal(0m, item.DiscountPercentage);
        Assert.Equal(0m, item.LineTotal);
        Assert.Equal(QuoteItem.DefaultUom, item.Uom);
        Assert.True(item.IsSelected);
        Assert.False(item.IsOptional);
        Assert.True(item.IsBillable);
        Assert.Null(item.TenantId);
        Assert.Null(item.ProductId);
        Assert.Null(item.ConfigurationSnapshot);
    }

    [Fact]
    public void Constructor_InvalidValues_Throw()
    {
        var quote = Guid.NewGuid();

        Assert.Throws<ArgumentException>(() => new QuoteItem(quote, " ", 1m, 1m, 1m));
        Assert.Throws<ArgumentOutOfRangeException>(() => new QuoteItem(quote, new string('x', QuoteItem.DescriptionMaxLength + 1), 1m, 1m, 1m));
        Assert.Throws<ArgumentOutOfRangeException>(() => new QuoteItem(quote, "x", 0m, 1m, 1m));
        Assert.Throws<ArgumentOutOfRangeException>(() => new QuoteItem(quote, "x", 1m, -0.01m, 1m));
        Assert.Throws<ArgumentOutOfRangeException>(() => new QuoteItem(quote, "x", 1m, 1m, -1m));
        Assert.Throws<ArgumentOutOfRangeException>(() => new QuoteItem(quote, "x", 1m, 1m, 100.01m));
    }

    [Fact]
    public void Constructor_AcceptsTheBoundaries()
    {
        var free = new QuoteItem(Guid.NewGuid(), "x", 0.0001m, 0m, 0m);
        var full = new QuoteItem(Guid.NewGuid(), "x", 1m, 1m, 100m);

        Assert.Equal(0m, free.UnitPrice);
        Assert.Equal(100m, full.TaxRate);
    }

    [Fact]
    public void Setters_StoreTheLineAttributes()
    {
        var item = new QuoteItem(Guid.NewGuid(), "x", 1m, 1m, 1m);
        var product = Guid.NewGuid();
        var tenant = Guid.NewGuid();

        item.AssignTenant(tenant);
        item.SetPosition(3);
        item.SetProduct(product);
        item.SetAmounts(10m, 9m);
        item.SetCosts(4m, 2m);
        item.SetConfigurationSnapshot("{}");
        item.SetOptional(isOptional: true, isSelected: false);
        item.SetUom(" kg ");

        Assert.Equal(tenant, item.TenantId);
        Assert.Equal(3, item.Position);
        Assert.Equal(product, item.ProductId);
        Assert.Equal((10m, 9m), (item.DiscountPercentage, item.LineTotal));
        Assert.Equal((4m, 2m), (item.CostPrice, item.LaborCost));
        Assert.Equal("{}", item.ConfigurationSnapshot);
        Assert.True(item.IsOptional);
        Assert.False(item.IsSelected);
        Assert.False(item.IsBillable);
        Assert.Equal("kg", item.Uom);
    }

    [Fact]
    public void IsBillable_IsTrueForMandatoryAndSelectedOptionalLines()
    {
        var item = new QuoteItem(Guid.NewGuid(), "x", 1m, 1m, 1m);

        item.SetOptional(isOptional: true, isSelected: true);
        var selected = item.IsBillable;
        item.SetOptional(isOptional: false, isSelected: false);
        var mandatory = item.IsBillable;

        Assert.True(selected);
        Assert.True(mandatory);
    }

    [Fact]
    public void SetUom_BlankRestoresTheDefaultAndLongIsRejected()
    {
        var item = new QuoteItem(Guid.NewGuid(), "x", 1m, 1m, 1m);
        item.SetUom("kg");

        item.SetUom(" ");

        Assert.Equal(QuoteItem.DefaultUom, item.Uom);
        Assert.Throws<ArgumentOutOfRangeException>(() => item.SetUom(new string('u', QuoteItem.UomMaxLength + 1)));
    }

    [Fact]
    public void InvalidAmounts_Throw()
    {
        var item = new QuoteItem(Guid.NewGuid(), "x", 1m, 1m, 1m);

        Assert.Throws<ArgumentOutOfRangeException>(() => item.SetAmounts(-1m, 0m));
        Assert.Throws<ArgumentOutOfRangeException>(() => item.SetAmounts(100.5m, 0m));
        Assert.Throws<ArgumentOutOfRangeException>(() => item.SetCosts(-1m, 0m));
        Assert.Throws<ArgumentOutOfRangeException>(() => item.SetCosts(0m, -1m));
        Assert.Throws<ArgumentOutOfRangeException>(() => item.SetPosition(-1));
    }
}
