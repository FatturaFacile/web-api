// <copyright file="GetUs1099SummaryQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Us1099;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetUs1099SummaryQueryValidatorTests
{
    [Theory]
    [InlineData(2000)]
    [InlineData(2026)]
    [InlineData(2100)]
    public void Validate_AcceptsAYearInRange(int year) =>
        Assert.True(new GetUs1099SummaryQueryValidator().Validate(new GetUs1099SummaryQuery(year)).IsValid);

    [Fact]
    public void Validate_RequiresTheYear()
    {
        var result = new GetUs1099SummaryQueryValidator().Validate(new GetUs1099SummaryQuery());

        var error = Assert.Single(result.Errors);
        Assert.Equal(("year", "The year field is required."), (error.PropertyName, error.ErrorMessage));
    }

    [Theory]
    [InlineData(1999)]
    [InlineData(2101)]
    public void Validate_RejectsAYearOutOfRange(int year)
    {
        var result = new GetUs1099SummaryQueryValidator().Validate(new GetUs1099SummaryQuery(year));

        Assert.Equal("year", Assert.Single(result.Errors).PropertyName);
    }
}
