// <copyright file="SaveProductBrandCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.Brands;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.Brands;

public sealed class SaveProductBrandCommandHandlerTests
{
    private readonly InMemoryRepository<ProductBrand> _brands = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_WithoutId_CreatesTheBrand()
    {
        var dto = await CreateHandler().Handle(new SaveProductBrandCommand { Name = new Optional<string?>(" Acme ") }, CancellationToken.None);

        var stored = Assert.Single(_brands.Added);
        Assert.Equal("Acme", stored.Name);
        Assert.Equal(stored.Id, dto.Id);
        Assert.Equal("Acme", dto.Name);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithId_RenamesTheBrand()
    {
        var brand = new ProductBrand("Old");
        var handler = CreateHandler(brand);

        var dto = await handler.Handle(new SaveProductBrandCommand(brand.Id) { Name = new Optional<string?>("New") }, CancellationToken.None);

        Assert.Equal("New", brand.Name);
        Assert.Equal("New", dto.Name);
        Assert.Empty(_brands.Added);
    }

    [Fact]
    public async Task Handle_WithIdAndNoName_KeepsTheBrandUnchanged()
    {
        var brand = new ProductBrand("Old");

        var dto = await CreateHandler(brand).Handle(new SaveProductBrandCommand(brand.Id), CancellationToken.None);

        Assert.Equal("Old", dto.Name);
    }

    [Fact]
    public async Task Handle_UnknownId_ThrowsNotFoundWithoutSaving()
    {
        var id = Guid.NewGuid();

        var exception = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new SaveProductBrandCommand(id), CancellationToken.None));

        Assert.Equal(id, exception.Key);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    private SaveProductBrandCommandHandler CreateHandler(params ProductBrand[] existing)
    {
        foreach (var brand in existing)
        {
            _brands.Items.Add(brand);
        }

        return new SaveProductBrandCommandHandler(_brands, _unitOfWork.Object, TestMapper.Create());
    }
}
