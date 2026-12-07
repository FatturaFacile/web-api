// <copyright file="AddGoodwillImpairmentCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Consolidation;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class AddGoodwillImpairmentCommandValidatorTests
{
    [Fact]
    public async Task Validate_AcceptsACompleteCommandAndTheLimits()
    {
        var validator = new AddGoodwillImpairmentCommandValidator();

        Assert.Empty(Properties(await validator.ValidateAsync(Valid())));
        Assert.Empty(Properties(await validator.ValidateAsync(Valid() with { FiscalYear = 1900, Amount = 0.0001m })));
        Assert.Empty(Properties(await validator.ValidateAsync(Valid() with { FiscalYear = 2200 })));
    }

    [Fact]
    public async Task Validate_RequiresTheYearAndTheAmount()
    {
        var result = await new AddGoodwillImpairmentCommandValidator().ValidateAsync(new AddGoodwillImpairmentCommand(Guid.NewGuid()));

        Assert.Equal(["amount", "fiscal_year"], Properties(result));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The fiscal year field is required.", StringComparison.Ordinal));
        Assert.Contains(result.Errors, e => string.Equals(e.ErrorMessage, "The amount field is required.", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Validate_TheYearIsBetween1900And2200()
    {
        var validator = new AddGoodwillImpairmentCommandValidator();

        var low = await validator.ValidateAsync(Valid() with { FiscalYear = 1899 });
        var high = await validator.ValidateAsync(Valid() with { FiscalYear = 2201 });

        Assert.Equal(["fiscal_year"], Properties(low));
        Assert.Equal(["fiscal_year"], Properties(high));
        Assert.Equal("The fiscal year field must be between 1900 and 2200.", low.Errors[0].ErrorMessage);
    }

    [Fact]
    public async Task Validate_TheAmountIsAboveZeroWithAtMostFourDecimals()
    {
        var validator = new AddGoodwillImpairmentCommandValidator();

        var zero = await validator.ValidateAsync(Valid() with { Amount = 0m });
        var negative = await validator.ValidateAsync(Valid() with { Amount = -1m });
        var decimals = await validator.ValidateAsync(Valid() with { Amount = 1.00001m });

        Assert.Equal("The amount field must be greater than 0.", zero.Errors[0].ErrorMessage);
        Assert.Equal(["amount"], Properties(negative));
        Assert.Equal("The amount field must have 0-4 decimal places.", decimals.Errors[0].ErrorMessage);
    }

    private static List<string> Properties(ValidationResult result) =>
        [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];

    private static AddGoodwillImpairmentCommand Valid() => new(Guid.NewGuid()) { FiscalYear = 2026, Amount = 10m };
}
