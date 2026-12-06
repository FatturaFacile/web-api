// <copyright file="SaveProductCategoryCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Catalog.Categories;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.Categories;

public sealed class SaveProductCategoryCommandValidatorTests
{
    private static readonly Guid Tenant = Guid.NewGuid();
    private readonly InMemoryRepository<ProductCategory> _categories = new();
    private readonly Mock<ITenantProvider> _tenants = new();

    public SaveProductCategoryCommandValidatorTests()
    {
        _tenants.SetupGet(t => t.TenantId).Returns(Tenant);
    }

    [Fact]
    public async Task Create_ValidName_Passes() =>
        Assert.True((await Validate(new SaveProductCategoryCommand { Name = Set<string?>("Tools") })).IsValid);

    [Theory]
    [InlineData(false, null)]
    [InlineData(true, null)]
    [InlineData(true, " ")]
    public async Task Create_NameIsRequired(bool supplied, string? name)
    {
        var command = new SaveProductCategoryCommand { Name = supplied ? Set(name) : default };

        Assert.Equal(["name"], ErrorFields(await Validate(command)));
    }

    [Fact]
    public async Task Name_LengthIsLimited() =>
        Assert.Equal(["name"], ErrorFields(await Validate(new SaveProductCategoryCommand { Name = Set<string?>(new string('n', 101)) })));

    [Fact]
    public async Task Name_MustBeUniquePerTenant()
    {
        var existing = new ProductCategory("Tools");
        existing.AssignTenant(Tenant);
        _categories.Items.Add(existing);

        Assert.Equal(["name"], ErrorFields(await Validate(new SaveProductCategoryCommand { Name = Set<string?>("Tools") })));
        Assert.True((await Validate(new SaveProductCategoryCommand(existing.Id) { Name = Set<string?>("Tools") })).IsValid);
    }

    [Fact]
    public async Task Update_WithoutFields_Passes() =>
        Assert.True((await Validate(new SaveProductCategoryCommand(Guid.NewGuid()))).IsValid);

    [Fact]
    public async Task Parent_MustExist()
    {
        var parent = new ProductCategory("Parent");
        _categories.Items.Add(parent);
        var valid = new SaveProductCategoryCommand { Name = Set<string?>("Child"), ParentId = Set<Guid?>(parent.Id) };

        Assert.True((await Validate(valid)).IsValid);
        Assert.Equal(["parent_id"], ErrorFields(await Validate(valid with { ParentId = Set<Guid?>(Guid.NewGuid()) })));
    }

    [Fact]
    public async Task Parent_CannotBeTheCategoryItself()
    {
        var category = new ProductCategory("Tools");
        _categories.Items.Add(category);

        var result = await Validate(new SaveProductCategoryCommand(category.Id) { ParentId = Set<Guid?>(category.Id) });

        Assert.Equal(["parent_id"], ErrorFields(result));
    }

    [Fact]
    public async Task Parent_ExplicitNull_IsAccepted() =>
        Assert.True((await Validate(new SaveProductCategoryCommand(Guid.NewGuid()) { ParentId = Set<Guid?>(null) })).IsValid);

    private static Optional<T> Set<T>(T value) => new(value);

    private static string[] ErrorFields(FluentValidation.Results.ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private Task<FluentValidation.Results.ValidationResult> Validate(SaveProductCategoryCommand command) =>
        new SaveProductCategoryCommandValidator(_categories, _tenants.Object).ValidateAsync(command);
}
