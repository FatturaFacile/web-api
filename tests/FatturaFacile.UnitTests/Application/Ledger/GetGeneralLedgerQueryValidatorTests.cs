// <copyright file="GetGeneralLedgerQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.GeneralLedgerBook;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetGeneralLedgerQueryValidatorTests
{
    private static readonly DateOnly March = new(2026, 3, 1);
    private static readonly DateOnly EndOfMarch = new(2026, 3, 31);

    [Fact]
    public async Task Validate_AcceptsThePeriodAndEveryOptionalFilter() =>
        Assert.Empty(await ErrorsAsync(new GetGeneralLedgerQuery(March, EndOfMarch, "1100.A-2", "invoices", "european", 2, 500)));

    [Fact]
    public async Task Validate_AcceptsOnlyThePeriod() =>
        Assert.Empty(await ErrorsAsync(new GetGeneralLedgerQuery(March, March, null, null, null, null, null)));

    [Fact]
    public async Task Validate_RequiresBothDays() =>
        Assert.Equal(["from_date", "to_date"], (await ErrorsAsync(new GetGeneralLedgerQuery(null, null, null, null, null, null, null))).Order(StringComparer.Ordinal));

    [Fact]
    public async Task Validate_TheLastDayIsNotBeforeTheFirst() =>
        Assert.Equal(["to_date"], await ErrorsAsync(new GetGeneralLedgerQuery(EndOfMarch, March, null, null, null, null, null)));

    [Theory]
    [InlineData("bad code")]
    [InlineData("")]
    [InlineData("123456789012345678901")]
    public async Task Validate_RefusesAnAccountCodeOfTheWrongFormat(string code) =>
        Assert.Equal(["account_code"], await ErrorsAsync(new GetGeneralLedgerQuery(March, EndOfMarch, code, null, null, null, null)));

    [Fact]
    public async Task Validate_RefusesAnUnknownSourceAndDateFormat()
    {
        Assert.Equal(["source"], await ErrorsAsync(new GetGeneralLedgerQuery(March, EndOfMarch, null, "cash", null, null, null)));
        Assert.Equal(["date_format"], await ErrorsAsync(new GetGeneralLedgerQuery(March, EndOfMarch, null, null, "us", null, null)));
    }

    [Theory]
    [InlineData(0, null, "page")]
    [InlineData(null, 0, "per_page")]
    [InlineData(null, 501, "per_page")]
    public async Task Validate_RefusesAPageOrASizeOutOfRange(int? page, int? perPage, string field) =>
        Assert.Equal([field], await ErrorsAsync(new GetGeneralLedgerQuery(March, EndOfMarch, null, null, null, page, perPage)));

    private static async Task<IReadOnlyList<string>> ErrorsAsync(GetGeneralLedgerQuery query)
    {
        var result = await new GetGeneralLedgerQueryValidator().ValidateAsync(query);
        return [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal)];
    }
}
