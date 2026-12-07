// <copyright file="GetEnasarcoSummaryQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Enasarco;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetEnasarcoSummaryQueryValidatorTests
{
    [Theory]
    [InlineData(2026, null)]
    [InlineData(2026, 3)]
    public async Task Validate_AcceptsAYearWithAnOptionalQuarter(int year, int? quarter)
    {
        var result = await new GetEnasarcoSummaryQueryValidator().ValidateAsync(new GetEnasarcoSummaryQuery(year, quarter));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_RequiresTheYear()
    {
        var result = await new GetEnasarcoSummaryQueryValidator().ValidateAsync(new GetEnasarcoSummaryQuery(null, null));

        Assert.Equal(["year"], result.Errors.Select(e => e.PropertyName));
    }

    [Theory]
    [InlineData(1999, null)]
    [InlineData(2101, null)]
    [InlineData(2026, 0)]
    [InlineData(2026, 5)]
    public async Task Validate_RejectsValuesOutOfRange(int year, int? quarter)
    {
        var result = await new GetEnasarcoSummaryQueryValidator().ValidateAsync(new GetEnasarcoSummaryQuery(year, quarter));

        Assert.False(result.IsValid);
    }
}
