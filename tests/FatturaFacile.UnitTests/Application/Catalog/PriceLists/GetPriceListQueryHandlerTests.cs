// <copyright file="GetPriceListQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.PriceLists;

public sealed class GetPriceListQueryHandlerTests
{
    private readonly PriceList _list = new("Retail", "EUR");
    private readonly InMemoryRepository<PriceList> _lists;
    private readonly InMemoryRepository<PriceListItem> _items;

    public GetPriceListQueryHandlerTests()
    {
        _lists = new InMemoryRepository<PriceList>(_list);
        _items = new InMemoryRepository<PriceListItem>(
            new PriceListItem(_list.Id, null, Guid.NewGuid(), 1m),
            new PriceListItem(Guid.NewGuid(), null, Guid.NewGuid(), 2m));
    }

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_ExistingList_ReturnsTheListWithItsItems()
    {
        var dto = await CreateHandler().Handle(new GetPriceListQuery(_list.Id), CancellationToken.None);

        Assert.Equal(_list.Id, dto.Id);
        Assert.Equal("Retail", dto.Name);
        Assert.Equal(1m, Assert.Single(dto.Items!).Price);
    }

    [Fact]
    public async Task Handle_UnknownList_ThrowsNotFound()
    {
        var id = Guid.NewGuid();

        var exception = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new GetPriceListQuery(id), CancellationToken.None));

        Assert.Equal(id, exception.Key);
    }

    private GetPriceListQueryHandler CreateHandler() => new(_lists, _items, TestMapper.Create());
}
