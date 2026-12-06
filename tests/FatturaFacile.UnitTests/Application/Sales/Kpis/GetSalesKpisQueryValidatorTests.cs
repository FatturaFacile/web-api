// <copyright file="GetSalesKpisQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Kpis;

namespace FatturaFacile.UnitTests.Application.Sales.Kpis;

public sealed class GetSalesKpisQueryValidatorTests
{
    private static readonly DateOnly Day = new(2026, 6, 1);
    private readonly GetSalesKpisQueryValidator _validator = new();

    [Fact]
    public void Validate_AcceptsAPeriod()
    {
        Assert.True(_validator.Validate(Query(Day, Day)).IsValid);
        Assert.True(_validator.Validate(Query(Day, Day.AddDays(1))).IsValid);
    }

    [Fact]
    public void Validate_RequiresBothDates()
    {
        var result = _validator.Validate(new GetSalesKpisQuery());

        Assert.Equal(["from", "to"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void Validate_RefusesAnEndBeforeTheStart()
    {
        var error = Assert.Single(_validator.Validate(Query(Day, Day.AddDays(-1))).Errors);

        Assert.Equal("to", error.PropertyName);
    }

    [Fact]
    public void Validate_RefusesAnEndWithoutAStart()
    {
        var result = _validator.Validate(new GetSalesKpisQuery { To = new Optional<DateOnly?>(Day) });

        Assert.Equal(["from", "to"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    private static GetSalesKpisQuery Query(DateOnly from, DateOnly to) =>
        new() { From = new Optional<DateOnly?>(from), To = new Optional<DateOnly?>(to) };
}
