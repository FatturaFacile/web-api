// <copyright file="ExportGeneralLedgerQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.GeneralLedgerBook;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ExportGeneralLedgerQueryValidatorTests
{
    private static readonly DateOnly March = new(2026, 3, 1);
    private static readonly DateOnly EndOfMarch = new(2026, 3, 31);

    [Theory]
    [InlineData(null)]
    [InlineData("csv")]
    [InlineData("json")]
    public async Task Validate_AcceptsAKnownFormat(string? format) =>
        Assert.Empty(await ErrorsAsync(new ExportGeneralLedgerQuery(March, EndOfMarch, "1100", "payments", "iso", format)));

    [Fact]
    public async Task Validate_RefusesAnUnknownFormat() =>
        Assert.Equal(["format"], await ErrorsAsync(new ExportGeneralLedgerQuery(March, EndOfMarch, null, null, null, "xml")));

    [Fact]
    public async Task Validate_AppliesTheSharedFilterRules()
    {
        Assert.Equal(["from_date", "to_date"], (await ErrorsAsync(new ExportGeneralLedgerQuery(null, null, null, null, null, null))).Order(StringComparer.Ordinal));
        Assert.Equal(["to_date"], await ErrorsAsync(new ExportGeneralLedgerQuery(EndOfMarch, March, null, null, null, null)));
        Assert.Equal(["account_code"], await ErrorsAsync(new ExportGeneralLedgerQuery(March, EndOfMarch, "no way", null, null, null)));
    }

    private static async Task<IReadOnlyList<string>> ErrorsAsync(ExportGeneralLedgerQuery query)
    {
        var result = await new ExportGeneralLedgerQueryValidator().ValidateAsync(query);
        return [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal)];
    }
}
