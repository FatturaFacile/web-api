// <copyright file="LockVatPeriodSettlementCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.VatPeriods;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class LockVatPeriodSettlementCommandValidatorTests
{
    [Fact]
    public async Task Validate_AcceptsAKnownPeriod() =>
        Assert.Empty(await ErrorsAsync(new LockVatPeriodSettlementCommand { PeriodType = "quarterly", Year = 2026, Period = 4 }));

    [Fact]
    public async Task Validate_RequiresEveryField() =>
        Assert.Equal(["period", "period_type", "year"], (await ErrorsAsync(new LockVatPeriodSettlementCommand())).Order(StringComparer.Ordinal));

    [Fact]
    public async Task Validate_RefusesAnUnknownPeriodTypeAndNumbersOutsideTheirRange() =>
        Assert.Equal(["period", "period_type", "year"], (await ErrorsAsync(new LockVatPeriodSettlementCommand { PeriodType = "x", Year = 1999, Period = 13 })).Order(StringComparer.Ordinal));

    private static async Task<IReadOnlyList<string>> ErrorsAsync(LockVatPeriodSettlementCommand command)
    {
        var result = await new LockVatPeriodSettlementCommandValidator().ValidateAsync(command);
        return [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal)];
    }
}
