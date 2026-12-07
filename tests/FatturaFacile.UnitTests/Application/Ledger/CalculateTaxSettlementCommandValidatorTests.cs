// <copyright file="CalculateTaxSettlementCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class CalculateTaxSettlementCommandValidatorTests
{
    [Fact]
    public async Task Validate_AcceptsAFiscalPeriod() =>
        Assert.Empty(await ErrorsAsync(new CalculateTaxSettlementCommand { FiscalPeriodId = Guid.NewGuid() }));

    [Fact]
    public async Task Validate_AcceptsAYearAndAPeriodNumber() =>
        Assert.Empty(await ErrorsAsync(new CalculateTaxSettlementCommand { Year = 2026, Period = 12, PeriodType = "monthly" }));

    [Theory]
    [InlineData("quarterly", 4)]
    [InlineData("semiannual", 2)]
    public async Task Validate_AcceptsTheLastNumberOfThePeriodType(string type, int period) =>
        Assert.Empty(await ErrorsAsync(new CalculateTaxSettlementCommand { Year = 2026, Period = period, PeriodType = type }));

    [Fact]
    public async Task Validate_AFiscalPeriodDoesNotNeedYearAndNumber() =>
        Assert.Empty(await ErrorsAsync(new CalculateTaxSettlementCommand { FiscalPeriodId = Guid.NewGuid(), PeriodType = "quarterly", Period = 9 }));

    [Fact]
    public async Task Validate_RequiresAPeriodOfSomeKind() =>
        Assert.Equal(["fiscal_period_id", "period", "year"], (await ErrorsAsync(new CalculateTaxSettlementCommand())).Order(StringComparer.Ordinal));

    [Fact]
    public async Task Validate_RequiresTheYearWithThePeriodAndTheOtherWayRound()
    {
        Assert.Equal(["period"], await ErrorsAsync(new CalculateTaxSettlementCommand { Year = 2026 }));
        Assert.Equal(["year"], await ErrorsAsync(new CalculateTaxSettlementCommand { Period = 3 }));
    }

    [Theory]
    [InlineData(1999, 3, "year")]
    [InlineData(2101, 3, "year")]
    [InlineData(2026, 0, "period")]
    [InlineData(2026, 13, "period")]
    public async Task Validate_RefusesNumbersOutsideTheirRange(int year, int period, string field) =>
        Assert.Equal([field], await ErrorsAsync(new CalculateTaxSettlementCommand { Year = year, Period = period }));

    [Fact]
    public async Task Validate_RefusesAnUnknownPeriodType() =>
        Assert.Equal(["period_type"], await ErrorsAsync(new CalculateTaxSettlementCommand { Year = 2026, Period = 1, PeriodType = "weekly" }));

    [Theory]
    [InlineData("quarterly", 5)]
    [InlineData("semiannual", 3)]
    public async Task Validate_RefusesANumberThePeriodTypeDoesNotHave(string type, int period) =>
        Assert.Equal(["period"], await ErrorsAsync(new CalculateTaxSettlementCommand { Year = 2026, Period = period, PeriodType = type }));

    [Fact]
    public async Task Validate_ChecksTheNumberAgainstMonthlyWhenThereIsNoPeriodType() =>
        Assert.Empty(await ErrorsAsync(new CalculateTaxSettlementCommand { Year = 2026, Period = 9 }));

    private static async Task<IReadOnlyList<string>> ErrorsAsync(CalculateTaxSettlementCommand command)
    {
        var result = await new CalculateTaxSettlementCommandValidator().ValidateAsync(command);
        return [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal)];
    }
}
