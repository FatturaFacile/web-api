// <copyright file="GetDimensionReportQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class GetDimensionReportQueryValidatorTests
{
    private readonly GetDimensionReportQueryValidator _validator = new();

    [Theory]
    [InlineData("cost_center")]
    [InlineData("profit_center")]
    [InlineData("project")]
    public void Validate_AcceptsEachDimension(string dimension) =>
        Assert.True(_validator.Validate(Valid() with { Dimension = dimension }).IsValid);

    [Fact]
    public void Validate_RequiresEveryField()
    {
        var errors = _validator.Validate(new GetDimensionReportQuery()).Errors;

        Assert.Equal(["dimension", "from", "to"], errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Contains(errors, e => string.Equals(e.ErrorMessage, "The dimension field is required.", StringComparison.Ordinal));
    }

    [Fact]
    public void Validate_TheDimensionMustBeOneOfTheThree()
    {
        var error = Assert.Single(_validator.Validate(Valid() with { Dimension = "department" }).Errors);

        Assert.Equal(("dimension", "The selected dimension is invalid."), (error.PropertyName, error.ErrorMessage));
    }

    [Fact]
    public void Validate_TheEndMustNotPrecedeTheStart()
    {
        var error = Assert.Single(_validator.Validate(Valid() with { To = new DateOnly(2025, 1, 1) }).Errors);

        Assert.Equal(("to", "The to field must be a date after or equal to from."), (error.PropertyName, error.ErrorMessage));
    }

    private static GetDimensionReportQuery Valid() => new() { Dimension = "project", From = new DateOnly(2026, 1, 1), To = new DateOnly(2026, 12, 31) };
}
