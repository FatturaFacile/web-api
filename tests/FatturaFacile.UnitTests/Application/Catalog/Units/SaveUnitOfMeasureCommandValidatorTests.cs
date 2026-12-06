// <copyright file="SaveUnitOfMeasureCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Catalog.Units;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Catalog.Units;

public sealed class SaveUnitOfMeasureCommandValidatorTests
{
    private static readonly Guid Tenant = Guid.NewGuid();
    private readonly InMemoryRepository<UnitOfMeasure> _units = new();
    private readonly Mock<ITenantProvider> _tenants = new();

    public SaveUnitOfMeasureCommandValidatorTests()
    {
        _tenants.SetupGet(t => t.TenantId).Returns(Tenant);
    }

    [Fact]
    public async Task Create_ValidPayload_Passes() =>
        Assert.True((await Validate(Valid())).IsValid);

    [Theory]
    [InlineData(false, null)]
    [InlineData(true, null)]
    [InlineData(true, " ")]
    public async Task Create_CodeAndNameAreRequired(bool supplied, string? value)
    {
        var command = new SaveUnitOfMeasureCommand { Code = supplied ? Set(value) : default, Name = supplied ? Set(value) : default };

        Assert.Equal(["code", "name"], ErrorFields(await Validate(command)));
    }

    [Fact]
    public async Task Lengths_AreLimited()
    {
        var command = Valid() with { Code = Set<string?>(new string('c', 11)), Name = Set<string?>(new string('n', 51)) };

        Assert.Equal(["code", "name"], ErrorFields(await Validate(command)));
        Assert.True((await Validate(Valid() with { Code = Set<string?>(new string('c', 10)), Name = Set<string?>(new string('n', 50)) })).IsValid);
    }

    [Fact]
    public async Task Code_MustBeUniquePerTenant()
    {
        var existing = new UnitOfMeasure("kg", "Kilogram");
        existing.AssignTenant(Tenant);
        _units.Items.Add(existing);

        Assert.Equal(["code"], ErrorFields(await Validate(Valid())));
        Assert.True((await Validate(new SaveUnitOfMeasureCommand(existing.Id) { Code = Set<string?>("kg") })).IsValid);
    }

    [Fact]
    public async Task Update_WithoutFields_Passes() =>
        Assert.True((await Validate(new SaveUnitOfMeasureCommand(Guid.NewGuid()))).IsValid);

    [Fact]
    public async Task Update_SuppliedBlankFields_Fail() =>
        Assert.Equal(
            ["code", "name"],
            ErrorFields(await Validate(new SaveUnitOfMeasureCommand(Guid.NewGuid()) { Code = Set<string?>(null), Name = Set<string?>(null) })));

    private static SaveUnitOfMeasureCommand Valid() =>
        new() { Code = Set<string?>("kg"), Name = Set<string?>("Kilogram") };

    private static Optional<T> Set<T>(T value) => new(value);

    private static string[] ErrorFields(FluentValidation.Results.ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private Task<FluentValidation.Results.ValidationResult> Validate(SaveUnitOfMeasureCommand command) =>
        new SaveUnitOfMeasureCommandValidator(_units, _tenants.Object).ValidateAsync(command);
}
