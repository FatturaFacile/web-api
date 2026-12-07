// <copyright file="PreviewVatPeriodSettlementQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.VatPeriods;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class PreviewVatPeriodSettlementQueryValidatorTests
{
    [Theory]
    [InlineData("monthly", 2026, 1)]
    [InlineData("quarterly", 2000, 12)]
    [InlineData("semiannual", 2100, 2)]
    public async Task Validate_AcceptsAKnownPeriodType(string type, int year, int period) =>
        Assert.Empty(await ErrorsAsync(new PreviewVatPeriodSettlementQuery { PeriodType = type, Year = year, Period = period }));

    [Fact]
    public async Task Validate_RequiresEveryField() =>
        Assert.Equal(["period", "period_type", "year"], (await ErrorsAsync(new PreviewVatPeriodSettlementQuery())).Order(StringComparer.Ordinal));

    [Fact]
    public async Task Validate_RefusesAnUnknownPeriodType() =>
        Assert.Equal(["period_type"], await ErrorsAsync(new PreviewVatPeriodSettlementQuery { PeriodType = "weekly", Year = 2026, Period = 1 }));

    [Theory]
    [InlineData(1999, 3, "year")]
    [InlineData(2101, 3, "year")]
    [InlineData(2026, 0, "period")]
    [InlineData(2026, 13, "period")]
    public async Task Validate_RefusesNumbersOutsideTheirRange(int year, int period, string field) =>
        Assert.Equal([field], await ErrorsAsync(new PreviewVatPeriodSettlementQuery { PeriodType = "monthly", Year = year, Period = period }));

    private static async Task<IReadOnlyList<string>> ErrorsAsync(PreviewVatPeriodSettlementQuery query)
    {
        var result = await new PreviewVatPeriodSettlementQueryValidator().ValidateAsync(query);
        return [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal)];
    }
}
