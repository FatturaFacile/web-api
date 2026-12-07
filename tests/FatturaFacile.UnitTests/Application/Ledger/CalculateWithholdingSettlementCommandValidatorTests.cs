// <copyright file="CalculateWithholdingSettlementCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Withholding;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CalculateWithholdingSettlementCommandValidatorTests
{
    [Fact]
    public async Task Validate_AcceptsAYearAndAMonth()
    {
        var result = await Validate(2026, 3);

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_RequiresTheYearAndTheMonth()
    {
        var result = await Validate(null, null);

        Assert.Equal(["month", "year"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    [Theory]
    [InlineData(1999, 3, "year")]
    [InlineData(2101, 3, "year")]
    [InlineData(2026, 0, "month")]
    [InlineData(2026, 13, "month")]
    public async Task Validate_RejectsAValueOutsideTheRange(int year, int month, string field)
    {
        var result = await Validate(year, month);

        Assert.Equal([field], result.Errors.Select(e => e.PropertyName));
    }

    private static Task<FluentValidation.Results.ValidationResult> Validate(int? year, int? month) =>
        new CalculateWithholdingSettlementCommandValidator().ValidateAsync(new CalculateWithholdingSettlementCommand { Year = year, Month = month });
}
