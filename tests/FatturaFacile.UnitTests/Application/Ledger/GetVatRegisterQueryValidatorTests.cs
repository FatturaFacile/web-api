// <copyright file="GetVatRegisterQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.TaxSettlements;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetVatRegisterQueryValidatorTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("json")]
    [InlineData("csv")]
    public async Task Validate_AcceptsAPeriodAndAKnownFormat(string? format) =>
        Assert.Empty(await ErrorsAsync(new GetVatRegisterQuery("sales", new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), format)));

    [Fact]
    public async Task Validate_AcceptsASingleDay() =>
        Assert.Empty(await ErrorsAsync(new GetVatRegisterQuery("sales", new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 1), null)));

    [Fact]
    public async Task Validate_RequiresBothDays() =>
        Assert.Equal(["from", "to"], (await ErrorsAsync(new GetVatRegisterQuery("sales", null, null, null))).Order(StringComparer.Ordinal));

    [Fact]
    public async Task Validate_TheLastDayIsNotBeforeTheFirst() =>
        Assert.Equal(["to"], await ErrorsAsync(new GetVatRegisterQuery("sales", new DateOnly(2026, 3, 2), new DateOnly(2026, 3, 1), null)));

    [Fact]
    public async Task Validate_RefusesAnUnknownFormat() =>
        Assert.Equal(["format"], await ErrorsAsync(new GetVatRegisterQuery("sales", new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), "xml")));

    private static async Task<IReadOnlyList<string>> ErrorsAsync(GetVatRegisterQuery query)
    {
        var result = await new GetVatRegisterQueryValidator().ValidateAsync(query);
        return [.. result.Errors.Select(e => e.PropertyName).Distinct(StringComparer.Ordinal)];
    }
}
