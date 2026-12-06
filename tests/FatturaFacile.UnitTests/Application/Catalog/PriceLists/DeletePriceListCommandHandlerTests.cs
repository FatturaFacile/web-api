// <copyright file="DeletePriceListCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.PriceLists;

public sealed class DeletePriceListCommandHandlerTests
{
    private readonly PriceList _list = new("Retail", "EUR");
    private readonly PriceList _other = new("Wholesale", "EUR");
    private readonly InMemoryRepository<PriceList> _lists;
    private readonly InMemoryRepository<PriceListItem> _items;
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    public DeletePriceListCommandHandlerTests()
    {
        _lists = new InMemoryRepository<PriceList>(_list, _other);
        _items = new InMemoryRepository<PriceListItem>(
            new PriceListItem(_list.Id, null, Guid.NewGuid(), 1m),
            new PriceListItem(_list.Id, null, Guid.NewGuid(), 2m),
            new PriceListItem(_other.Id, null, Guid.NewGuid(), 3m));
    }

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_ExistingList_RemovesTheListAndItsItemsOnly()
    {
        var result = await CreateHandler().Handle(new DeletePriceListCommand(_list.Id), CancellationToken.None);

        Assert.True(result);
        Assert.Equal([_other], _lists.Items);
        Assert.Equal(_other.Id, Assert.Single(_items.Items).PriceListId);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_UnknownList_ThrowsNotFoundWithoutSaving()
    {
        var id = Guid.NewGuid();

        var exception = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new DeletePriceListCommand(id), CancellationToken.None));

        Assert.Equal(id, exception.Key);
        Assert.Equal(3, _items.Items.Count);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    private DeletePriceListCommandHandler CreateHandler() => new(_lists, _items, _unitOfWork.Object);
}
