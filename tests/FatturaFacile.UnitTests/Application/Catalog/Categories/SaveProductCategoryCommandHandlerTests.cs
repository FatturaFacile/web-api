// <copyright file="SaveProductCategoryCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.Categories;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.Categories;

public sealed class SaveProductCategoryCommandHandlerTests
{
    private readonly InMemoryRepository<ProductCategory> _categories = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_WithoutId_CreatesTheCategoryUnderTheParent()
    {
        var parent = Guid.NewGuid();

        var dto = await CreateHandler().Handle(
            new SaveProductCategoryCommand { Name = new Optional<string?>("Tools"), ParentId = new Optional<Guid?>(parent) },
            CancellationToken.None);

        var stored = Assert.Single(_categories.Added);
        Assert.Equal("Tools", stored.Name);
        Assert.Equal(parent, stored.ParentId);
        Assert.Equal(parent, dto.ParentId);
        Assert.Equal("Tools", dto.Name);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithoutIdAndParent_CreatesARootCategory()
    {
        var dto = await CreateHandler().Handle(new SaveProductCategoryCommand { Name = new Optional<string?>("Tools") }, CancellationToken.None);

        Assert.Null(dto.ParentId);
    }

    [Fact]
    public async Task Handle_WithId_RenamesAndMovesTheCategory()
    {
        var category = new ProductCategory("Old");
        category.MoveUnder(Guid.NewGuid());
        var handler = CreateHandler(category);

        var dto = await handler.Handle(
            new SaveProductCategoryCommand(category.Id) { Name = new Optional<string?>("New"), ParentId = new Optional<Guid?>(null) },
            CancellationToken.None);

        Assert.Equal("New", dto.Name);
        Assert.Null(dto.ParentId);
        Assert.Empty(_categories.Added);
    }

    [Fact]
    public async Task Handle_WithIdAndNoFields_KeepsTheCategoryUnchanged()
    {
        var parent = Guid.NewGuid();
        var category = new ProductCategory("Old");
        category.MoveUnder(parent);

        var dto = await CreateHandler(category).Handle(new SaveProductCategoryCommand(category.Id), CancellationToken.None);

        Assert.Equal("Old", dto.Name);
        Assert.Equal(parent, dto.ParentId);
    }

    [Fact]
    public async Task Handle_UnknownId_ThrowsNotFound()
    {
        var id = Guid.NewGuid();

        var exception = await Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new SaveProductCategoryCommand(id), CancellationToken.None));

        Assert.Equal(id, exception.Key);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_SelfParent_ThrowsBusinessRule()
    {
        var category = new ProductCategory("Tools");
        var handler = CreateHandler(category);

        var exception = await Assert.ThrowsAsync<BusinessRuleViolationException>(() =>
            handler.Handle(new SaveProductCategoryCommand(category.Id) { ParentId = new Optional<Guid?>(category.Id) }, CancellationToken.None));

        Assert.Equal(ProductCategory.SelfParentCode, exception.Code);
    }

    private SaveProductCategoryCommandHandler CreateHandler(params ProductCategory[] existing)
    {
        foreach (var category in existing)
        {
            _categories.Items.Add(category);
        }

        return new SaveProductCategoryCommandHandler(_categories, _unitOfWork.Object, TestMapper.Create());
    }
}
