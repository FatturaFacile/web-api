// <copyright file="ExportDatevQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.CountryReturns;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ExportDatevQueryValidatorTests
{
    private static readonly DateOnly March = new(2026, 3, 1);
    private static readonly DateOnly EndOfMarch = new(2026, 3, 31);

    [Theory]
    [InlineData(null, null, null)]
    [InlineData(1, 1, 4)]
    [InlineData(9_999_999, 99_999, 8)]
    public async Task Validate_AcceptsThePeriodAndTheOptionalNumbers(int? consultant, int? client, int? length) =>
        Assert.Empty(await ErrorsAsync(new ExportDatevQuery(March, EndOfMarch, consultant, client, length)));

    [Fact]
    public async Task Validate_RequiresBothDays() =>
        Assert.Equal(["from", "to"], (await ErrorsAsync(new ExportDatevQuery(null, null, null, null, null))).Order(StringComparer.Ordinal));

    [Fact]
    public async Task Validate_TheLastDayIsNotBeforeTheFirst() =>
        Assert.Equal(["to"], await ErrorsAsync(new ExportDatevQuery(EndOfMarch, March, null, null, null)));

    [Theory]
    [InlineData(0, "consultant_number")]
    [InlineData(10_000_000, "consultant_number")]
    public async Task Validate_TheConsultantNumberIsFromOneTo9999999(int number, string field) =>
        Assert.Equal([field], await ErrorsAsync(new ExportDatevQuery(March, EndOfMarch, number, null, null)));

    [Theory]
    [InlineData(0, "client_number")]
    [InlineData(100_000, "client_number")]
    public async Task Validate_TheClientNumberIsFromOneTo99999(int number, string field) =>
        Assert.Equal([field], await ErrorsAsync(new ExportDatevQuery(March, EndOfMarch, null, number, null)));

    [Theory]
    [InlineData(3, "account_length")]
    [InlineData(9, "account_length")]
    public async Task Validate_TheAccountLengthIsFromFourToEight(int number, string field) =>
        Assert.Equal([field], await ErrorsAsync(new ExportDatevQuery(March, EndOfMarch, null, null, number)));

    private static async Task<IReadOnlyList<string>> ErrorsAsync(ExportDatevQuery query)
    {
        var result = await new ExportDatevQueryValidator().ValidateAsync(query);
        return [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal)];
    }
}
