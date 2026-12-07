// <copyright file="GetCountryVatReturnQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.CountryReturns;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetCountryVatReturnQueryValidatorTests
{
    private static readonly DateOnly March = new(2026, 3, 1);
    private static readonly DateOnly EndOfMarch = new(2026, 3, 31);

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    [InlineData(250)]
    public async Task Validate_AcceptsAPeriodAndAnOptionalCredit(int? credit) =>
        Assert.Empty(await ErrorsAsync(new GetCountryVatReturnQuery("ustva", March, EndOfMarch, credit)));

    [Fact]
    public async Task Validate_AcceptsASingleDay() =>
        Assert.Empty(await ErrorsAsync(new GetCountryVatReturnQuery("ca3", March, March, null)));

    [Fact]
    public async Task Validate_RequiresBothDays() =>
        Assert.Equal(["from", "to"], (await ErrorsAsync(new GetCountryVatReturnQuery("ustva", null, null, null))).Order(StringComparer.Ordinal));

    [Fact]
    public async Task Validate_TheLastDayIsNotBeforeTheFirst() =>
        Assert.Equal(["to"], await ErrorsAsync(new GetCountryVatReturnQuery("ustva", EndOfMarch, March, null)));

    [Fact]
    public async Task Validate_TheCreditIsNotNegative() =>
        Assert.Equal(["credit"], await ErrorsAsync(new GetCountryVatReturnQuery("ustva", March, EndOfMarch, -1m)));

    private static async Task<IReadOnlyList<string>> ErrorsAsync(GetCountryVatReturnQuery query)
    {
        var result = await new GetCountryVatReturnQueryValidator().ValidateAsync(query);
        return [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal)];
    }
}
