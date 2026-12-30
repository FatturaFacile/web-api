// <copyright file="FxQueryValuesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Common;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.FxHedging;

/// <summary>The reading of the dates, the numbers and the periods sent in a query string.</summary>
public sealed class FxQueryValuesTests
{
    [Theory]
    [InlineData("2030-01-31", 2030, 1, 31)]
    [InlineData("2030-02-01", 2030, 2, 1)]
    public void Day_ReadsADate(string raw, int year, int month, int day) =>
        Assert.Equal(new DateOnly(year, month, day), FxQueryValues.Day(raw));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("tomorrow")]
    [InlineData("2030-02-31")]
    public void Day_IsNull_WhenTheValueIsMissingOrNotADate(string? raw) => Assert.Null(FxQueryValues.Day(raw));

    [Theory]
    [InlineData("5", 5.0)]
    [InlineData("-12.5", -12.5)]
    [InlineData("1e2", 100.0)]
    public void Number_ReadsADecimal_WithADotAsSeparator(string raw, double expected) =>
        Assert.Equal(Math.Round((decimal)expected, 8, MidpointRounding.ToEven), FxQueryValues.Number(raw));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("many")]
    public void Number_IsNull_WhenTheValueIsMissingOrNotANumber(string? raw) => Assert.Null(FxQueryValues.Number(raw));

    [Theory]
    [InlineData("6", 6)]
    [InlineData(null, 12)]
    [InlineData("", 12)]
    [InlineData("six", 12)]
    [InlineData("1.5", 12)]
    public void Horizon_IsTheNumberOfMonths_OrTheDefault(string? raw, int expected) => Assert.Equal(expected, FxQueryValues.Horizon(raw));

    [Theory]
    [InlineData(null, null)]
    [InlineData("", "")]
    [InlineData("2030-01-01", "1")]
    [InlineData("2030-01-01", "36")]
    [InlineData(null, "12")]
    public void CheckPeriod_AcceptsAMissingOrValidPeriod(string? asOf, string? horizon)
    {
        var failures = new List<ValidationFailure>();

        FxQueryValues.CheckPeriod(failures, asOf, horizon);

        Assert.Empty(failures);
    }

    [Theory]
    [InlineData("soon", null, "as_of", "The as of field must be a valid date.")]
    [InlineData(null, "x", "horizon_months", "The horizon months field must be an integer.")]
    [InlineData(null, "0", "horizon_months", "The horizon months field must be at least 1.")]
    [InlineData(null, "37", "horizon_months", "The horizon months field must not be greater than 36.")]
    public void CheckPeriod_ReportsTheFieldThatIsWrong(string? asOf, string? horizon, string field, string message)
    {
        var failures = new List<ValidationFailure>();

        FxQueryValues.CheckPeriod(failures, asOf, horizon);

        var failure = Assert.Single(failures);
        Assert.Equal((field, message), (failure.PropertyName, failure.ErrorMessage));
    }

    [Fact]
    public void CheckPeriod_ReportsBothFields_AndRefusesMissingFailures()
    {
        var failures = new List<ValidationFailure>();

        FxQueryValues.CheckPeriod(failures, "never", "0");

        Assert.Equal<IEnumerable<string>>(["as_of", "horizon_months"], failures.Select(f => f.PropertyName));
        _ = Assert.Throws<ArgumentNullException>(() => FxQueryValues.CheckPeriod(null!, null, null));
    }
}
