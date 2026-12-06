// <copyright file="ListPriceListsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.PriceLists;

public sealed class ListPriceListsQueryHandlerTests
{
    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler(new InMemoryRepository<PriceList>()).Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_OrdersByPriorityDescendingThenByName()
    {
        var low = new PriceList("Alpha", "EUR");
        var highB = new PriceList("Bravo", "EUR");
        highB.SetPriority(10);
        var highA = new PriceList("Aardvark", "EUR");
        highA.SetPriority(10);

        var result = await CreateHandler(new InMemoryRepository<PriceList>(low, highB, highA)).Handle(new ListPriceListsQuery(), CancellationToken.None);

        Assert.Equal(["Aardvark", "Bravo", "Alpha"], result.Select(l => l.Name));
        Assert.All(result, l => Assert.Null(l.Items));
    }

    [Fact]
    public async Task Handle_NoLists_ReturnsAnEmptyList()
    {
        var result = await CreateHandler(new InMemoryRepository<PriceList>()).Handle(new ListPriceListsQuery(), CancellationToken.None);

        Assert.Empty(result);
    }

    private static ListPriceListsQueryHandler CreateHandler(InMemoryRepository<PriceList> lists) =>
        new(lists, new FakeQueryExecutor(), TestMapper.Create());
}
