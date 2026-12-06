// <copyright file="PriceListProjectionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.PriceLists;

public sealed class PriceListProjectionTests
{
    [Fact]
    public void Assemble_OrdersTheItemsByProductThenByMinimumQuantity()
    {
        var list = new PriceList("Retail", "EUR");
        var (productA, productB) = OrderedProducts();
        var bulk = new PriceListItem(list.Id, null, productA, 8m);
        bulk.SetQuantityRange(10m, null);
        var single = new PriceListItem(list.Id, null, productA, 10m);
        var other = new PriceListItem(list.Id, null, productB, 5m);

        var dto = PriceListProjection.Assemble(TestMapper.Create(), list, [other, bulk, single]);

        Assert.Equal("Retail", dto.Name);
        Assert.NotNull(dto.Items);
        Assert.Equal([10m, 8m, 5m], dto.Items.Select(i => i.Price));
    }

    [Fact]
    public void Assemble_NoItems_ReturnsAnEmptyItemList()
    {
        var dto = PriceListProjection.Assemble(TestMapper.Create(), new PriceList("Retail", "EUR"), []);

        Assert.NotNull(dto.Items);
        Assert.Empty(dto.Items);
    }

    [Fact]
    public void Assemble_NullArguments_Throw()
    {
        var mapper = TestMapper.Create();
        var list = new PriceList("Retail", "EUR");

        Assert.Throws<ArgumentNullException>(() => PriceListProjection.Assemble(null!, list, []));
        Assert.Throws<ArgumentNullException>(() => PriceListProjection.Assemble(mapper, null!, []));
        Assert.Throws<ArgumentNullException>(() => PriceListProjection.Assemble(mapper, list, null!));
    }

    private static (Guid First, Guid Second) OrderedProducts()
    {
        var first = Guid.NewGuid();
        var second = Guid.NewGuid();
        return first.CompareTo(second) < 0 ? (first, second) : (second, first);
    }
}
