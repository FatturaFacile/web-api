// <copyright file="DeleteCatalogItemCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.Common;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.Common;

public sealed class DeleteCatalogItemCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly ProductBrand _brand = new("Acme");

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler(new InMemoryRepository<ProductBrand>()).Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_ExistingItem_RemovesItAndSaves()
    {
        var repository = new InMemoryRepository<ProductBrand>(_brand);

        var result = await CreateHandler(repository).Handle(new DeleteCatalogItemCommand<ProductBrand>(_brand.Id), CancellationToken.None);

        Assert.True(result);
        Assert.Empty(repository.Items);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_MissingItem_ThrowsNotFoundWithoutSaving()
    {
        var id = Guid.NewGuid();

        var exception = await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            CreateHandler(new InMemoryRepository<ProductBrand>(_brand)).Handle(new DeleteCatalogItemCommand<ProductBrand>(id), CancellationToken.None));

        Assert.Equal(nameof(ProductBrand), exception.EntityName);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    private DeleteCatalogItemCommandHandler<ProductBrand> CreateHandler(InMemoryRepository<ProductBrand> repository) =>
        new(repository, _unitOfWork.Object);
}
