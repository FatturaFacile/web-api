// <copyright file="GetCatalogItemQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.Brands;
using FatturaFacile.Application.Catalog.Common;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.Common;

public sealed class GetCatalogItemQueryHandlerTests
{
    private readonly ProductBrand _brand = new("Acme");

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_ExistingItem_ReturnsTheMappedDto()
    {
        var dto = await CreateHandler().Handle(new GetCatalogItemQuery<ProductBrand, ProductBrandDto>(_brand.Id), CancellationToken.None);

        Assert.Equal(_brand.Id, dto.Id);
        Assert.Equal("Acme", dto.Name);
    }

    [Fact]
    public async Task Handle_MissingItem_ThrowsNotFound()
    {
        var id = Guid.NewGuid();

        var exception = await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            CreateHandler().Handle(new GetCatalogItemQuery<ProductBrand, ProductBrandDto>(id), CancellationToken.None));

        Assert.Equal(nameof(ProductBrand), exception.EntityName);
        Assert.Equal(id, exception.Key);
    }

    private GetCatalogItemQueryHandler<ProductBrand, ProductBrandDto> CreateHandler() =>
        new(new InMemoryRepository<ProductBrand>(_brand), TestMapper.Create());
}
