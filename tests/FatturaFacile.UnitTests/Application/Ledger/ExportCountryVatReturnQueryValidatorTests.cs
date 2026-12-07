// <copyright file="ExportCountryVatReturnQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.CountryReturns;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ExportCountryVatReturnQueryValidatorTests
{
    [Fact]
    public async Task Validate_AcceptsAPeriod() =>
        Assert.Empty(await ErrorsAsync(new ExportCountryVatReturnQuery("ca3", new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), 5m)));

    [Fact]
    public async Task Validate_RefusesAMissingDayAnAnInvertedPeriodAndANegativeCredit()
    {
        Assert.Equal(["from"], await ErrorsAsync(new ExportCountryVatReturnQuery("ca3", null, new DateOnly(2026, 3, 31), null)));
        Assert.Equal(["to"], await ErrorsAsync(new ExportCountryVatReturnQuery("ca3", new DateOnly(2026, 3, 31), new DateOnly(2026, 3, 1), null)));
        Assert.Equal(["credit"], await ErrorsAsync(new ExportCountryVatReturnQuery("ca3", new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), -5m)));
    }

    private static async Task<IReadOnlyList<string>> ErrorsAsync(ExportCountryVatReturnQuery query)
    {
        var result = await new ExportCountryVatReturnQueryValidator().ValidateAsync(query);
        return [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal)];
    }
}
