// <copyright file="ListCatalogItemsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.Brands;
using FatturaFacile.Application.Catalog.Common;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.Common;

public sealed class ListCatalogItemsQueryHandlerTests
{
    private readonly FakeQueryExecutor _executor = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_ReturnsTheMappedRowsInTheRequestedOrder()
    {
        var result = await CreateHandler().Handle(
            new ListCatalogItemsQuery<ProductBrand, ProductBrandDto>(b => b.Name),
            CancellationToken.None);

        Assert.Equal(["Alpha", "Beta", "Zeta"], result.Select(b => b.Name));
        Assert.Equal(1, _executor.ListCalls);
    }

    [Fact]
    public async Task Handle_NoRows_ReturnsAnEmptyList()
    {
        var handler = new ListCatalogItemsQueryHandler<ProductBrand, ProductBrandDto>(new InMemoryRepository<ProductBrand>(), _executor, TestMapper.Create());

        var result = await handler.Handle(new ListCatalogItemsQuery<ProductBrand, ProductBrandDto>(b => b.Name), CancellationToken.None);

        Assert.Empty(result);
    }

    private ListCatalogItemsQueryHandler<ProductBrand, ProductBrandDto> CreateHandler() =>
        new(new InMemoryRepository<ProductBrand>(new ProductBrand("Zeta"), new ProductBrand("Alpha"), new ProductBrand("Beta")), _executor, TestMapper.Create());
}
