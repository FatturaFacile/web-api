// <copyright file="ExportSiiQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.CountryReturns;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ExportSiiQueryValidatorTests
{
    [Fact]
    public async Task Validate_AcceptsAPeriod() =>
        Assert.Empty(await ErrorsAsync(new ExportSiiQuery("issued", new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31))));

    [Fact]
    public async Task Validate_RequiresBothDays() =>
        Assert.Equal(["from", "to"], (await ErrorsAsync(new ExportSiiQuery("issued", null, null))).Order(StringComparer.Ordinal));

    [Fact]
    public async Task Validate_TheLastDayIsNotBeforeTheFirst() =>
        Assert.Equal(["to"], await ErrorsAsync(new ExportSiiQuery("issued", new DateOnly(2026, 3, 31), new DateOnly(2026, 3, 1))));

    private static async Task<IReadOnlyList<string>> ErrorsAsync(ExportSiiQuery query)
    {
        var result = await new ExportSiiQueryValidator().ValidateAsync(query);
        return [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal)];
    }
}
