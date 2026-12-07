// <copyright file="GetModelo390QueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.CountryReturns;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetModelo390QueryValidatorTests
{
    [Theory]
    [InlineData(2000)]
    [InlineData(2026)]
    [InlineData(2100)]
    public async Task Validate_AcceptsAYearFrom2000To2100(int year) =>
        Assert.Empty(await ErrorsAsync(new GetModelo390Query(year)));

    [Theory]
    [InlineData(null)]
    [InlineData(1999)]
    [InlineData(2101)]
    public async Task Validate_RefusesAMissingOrOutOfRangeYear(int? year) =>
        Assert.Equal(["year"], await ErrorsAsync(new GetModelo390Query(year)));

    private static async Task<IReadOnlyList<string>> ErrorsAsync(GetModelo390Query query)
    {
        var result = await new GetModelo390QueryValidator().ValidateAsync(query);
        return [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal)];
    }
}
