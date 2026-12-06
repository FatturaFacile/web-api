// <copyright file="SaveProductBrandCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Catalog.Brands;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.Brands;

public sealed class SaveProductBrandCommandValidatorTests
{
    private static readonly Guid Tenant = Guid.NewGuid();
    private readonly InMemoryRepository<ProductBrand> _brands = new();
    private readonly Mock<ITenantProvider> _tenants = new();

    public SaveProductBrandCommandValidatorTests()
    {
        _tenants.SetupGet(t => t.TenantId).Returns(Tenant);
    }

    [Fact]
    public async Task Create_ValidName_Passes() =>
        Assert.True((await Validate(new SaveProductBrandCommand { Name = Set<string?>("Acme") })).IsValid);

    [Theory]
    [InlineData(false, null)]
    [InlineData(true, null)]
    [InlineData(true, "  ")]
    public async Task Create_NameIsRequired(bool supplied, string? name)
    {
        var command = new SaveProductBrandCommand { Name = supplied ? Set(name) : default };

        Assert.Equal(["name"], ErrorFields(await Validate(command)));
    }

    [Fact]
    public async Task Name_LengthIsLimited()
    {
        Assert.True((await Validate(new SaveProductBrandCommand { Name = Set<string?>(new string('n', 100)) })).IsValid);
        Assert.Equal(["name"], ErrorFields(await Validate(new SaveProductBrandCommand { Name = Set<string?>(new string('n', 101)) })));
    }

    [Fact]
    public async Task Name_MustBeUniquePerTenant()
    {
        var existing = new ProductBrand("Acme");
        existing.AssignTenant(Tenant);
        _brands.Items.Add(existing);

        Assert.Equal(["name"], ErrorFields(await Validate(new SaveProductBrandCommand { Name = Set<string?>("Acme") })));
        Assert.True((await Validate(new SaveProductBrandCommand(existing.Id) { Name = Set<string?>("Acme") })).IsValid);
    }

    [Fact]
    public async Task Name_OfAnotherTenant_IsAvailable()
    {
        var other = new ProductBrand("Acme");
        other.AssignTenant(Guid.NewGuid());
        _brands.Items.Add(other);

        Assert.True((await Validate(new SaveProductBrandCommand { Name = Set<string?>("Acme") })).IsValid);
    }

    [Fact]
    public async Task Update_WithoutName_Passes() =>
        Assert.True((await Validate(new SaveProductBrandCommand(Guid.NewGuid()))).IsValid);

    [Fact]
    public async Task Update_SuppliedBlankName_Fails() =>
        Assert.Equal(["name"], ErrorFields(await Validate(new SaveProductBrandCommand(Guid.NewGuid()) { Name = Set<string?>(null) })));

    private static Optional<T> Set<T>(T value) => new(value);

    private static string[] ErrorFields(FluentValidation.Results.ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private Task<FluentValidation.Results.ValidationResult> Validate(SaveProductBrandCommand command) =>
        new SaveProductBrandCommandValidator(_brands, _tenants.Object).ValidateAsync(command);
}
