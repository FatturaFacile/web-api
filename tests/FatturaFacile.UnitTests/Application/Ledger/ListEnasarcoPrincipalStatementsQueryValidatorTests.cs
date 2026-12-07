// <copyright file="ListEnasarcoPrincipalStatementsQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Enasarco;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ListEnasarcoPrincipalStatementsQueryValidatorTests
{
    [Fact]
    public async Task Validate_AcceptsAYearAndAQuarter()
    {
        var result = await new ListEnasarcoPrincipalStatementsQueryValidator().ValidateAsync(new ListEnasarcoPrincipalStatementsQuery(2026, 4));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validate_RequiresTheYearAndTheQuarter()
    {
        var result = await new ListEnasarcoPrincipalStatementsQueryValidator().ValidateAsync(new ListEnasarcoPrincipalStatementsQuery(null, null));

        Assert.Equal(["quarter", "year"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    [Theory]
    [InlineData(1999, 1)]
    [InlineData(2101, 5)]
    [InlineData(2026, 0)]
    public async Task Validate_RejectsValuesOutOfRange(int year, int quarter)
    {
        var result = await new ListEnasarcoPrincipalStatementsQueryValidator().ValidateAsync(new ListEnasarcoPrincipalStatementsQuery(year, quarter));

        Assert.False(result.IsValid);
    }
}
