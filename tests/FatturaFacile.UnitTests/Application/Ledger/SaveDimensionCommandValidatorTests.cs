// <copyright file="SaveDimensionCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Dimensions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SaveDimensionCommandValidatorTests
{
    private readonly LedgerHarness _harness = new();

    private SaveDimensionCommandValidator Validator => new(_harness.CostCenters, _harness.ProfitCenters);

    [Theory]
    [InlineData(DimensionKind.CostCenter)]
    [InlineData(DimensionKind.ProfitCenter)]
    public async Task Create_AcceptsACodeAndAName(DimensionKind kind)
    {
        var result = await Validator.ValidateAsync(Command(kind, "CC-1", "Marketing"));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Create_RequiresTheCodeAndTheName()
    {
        var result = await Validator.ValidateAsync(new SaveDimensionCommand(DimensionKind.CostCenter));

        Assert.Equal(["code", "name"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The code field is required.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The name field is required.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Create_RejectsATooLongCodeAndName()
    {
        var result = await Validator.ValidateAsync(Command(DimensionKind.CostCenter, new string('c', 51), new string('n', 256)));

        Assert.Equal(["code", "name"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The code field must not be greater than 50 characters.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The name field must not be greater than 255 characters.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Create_RejectsACodeTakenByACenterOfTheSameKind()
    {
        _harness.CostCenters.Items.Add(new CostCenter("CC-1", "Marketing"));

        var taken = await Validator.ValidateAsync(Command(DimensionKind.CostCenter, " CC-1 ", "Other"));
        var otherKind = await Validator.ValidateAsync(Command(DimensionKind.ProfitCenter, "CC-1", "Other"));

        Assert.Equal("The code has already been taken.", Assert.Single(taken.Errors).ErrorMessage);
        Assert.True(otherKind.IsValid);
    }

    [Fact]
    public async Task Create_RejectsAProfitCenterCodeTakenByAProfitCenter()
    {
        _harness.ProfitCenters.Items.Add(new ProfitCenter("PC-1", "Retail"));

        var result = await Validator.ValidateAsync(Command(DimensionKind.ProfitCenter, "PC-1", "Other"));

        Assert.Equal("code", Assert.Single(result.Errors).PropertyName);
    }

    [Fact]
    public async Task Update_IgnoresTheCenterItself()
    {
        var center = new CostCenter("CC-1", "Marketing");
        _harness.CostCenters.Items.Add(center);

        var result = await Validator.ValidateAsync(new SaveDimensionCommand(DimensionKind.CostCenter, center.Id) { Code = new Optional<string?>("CC-1") });

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Update_ChecksOnlyTheFieldsThatAreSent()
    {
        var nothing = await Validator.ValidateAsync(new SaveDimensionCommand(DimensionKind.CostCenter, Guid.NewGuid()));
        var blank = await Validator.ValidateAsync(new SaveDimensionCommand(DimensionKind.CostCenter, Guid.NewGuid()) { Name = new Optional<string?>(" ") });
        var nullCode = await Validator.ValidateAsync(new SaveDimensionCommand(DimensionKind.CostCenter, Guid.NewGuid()) { Code = new Optional<string?>(null) });

        Assert.True(nothing.IsValid);
        Assert.Equal("name", Assert.Single(blank.Errors).PropertyName);
        Assert.Equal("code", Assert.Single(nullCode.Errors).PropertyName);
    }

    [Fact]
    public async Task IsActive_MustBeABooleanWhenSent()
    {
        var valid = await Validator.ValidateAsync(Command(DimensionKind.CostCenter, "CC-1", "Marketing") with { IsActive = new Optional<bool?>(false) });
        var invalid = await Validator.ValidateAsync(Command(DimensionKind.CostCenter, "CC-1", "Marketing") with { IsActive = new Optional<bool?>(null) });

        Assert.True(valid.IsValid);
        var error = Assert.Single(invalid.Errors);
        Assert.Equal(("is_active", "The is active field must be true or false."), (error.PropertyName, error.ErrorMessage));
    }

    private static SaveDimensionCommand Command(DimensionKind kind, string code, string name) =>
        new(kind) { Code = new Optional<string?>(code), Name = new Optional<string?>(name) };
}
