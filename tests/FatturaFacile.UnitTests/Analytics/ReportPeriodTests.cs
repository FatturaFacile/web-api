// <copyright file="ReportPeriodTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.UnitTests.Analytics;

public sealed class ReportPeriodTests
{
    private static readonly DateOnly Today = new(2026, 3, 15);

    [Fact]
    public void Resolve_WithoutDates_CoversTheMonthUpToToday()
    {
        var period = ReportPeriod.Resolve(null, null, null, Today);

        Assert.Equal(new DateOnly(2026, 3, 1), period.From);
        Assert.Equal(Today, period.To);
        Assert.Null(period.Comparison());
    }

    [Fact]
    public void Resolve_WithOnlyFrom_EndsWithItsMonth() =>
        Assert.Equal(new DateOnly(2026, 2, 28), ReportPeriod.Resolve("2026-02-10", null, null, Today).To);

    [Fact]
    public void Comparison_CoversThePreviousPeriodOrYear()
    {
        var previous = ReportPeriod.Resolve("2026-03-01", "2026-03-10", "previous_period", Today).Comparison()!;
        var year = ReportPeriod.Resolve("2026-03-01", "2026-03-10", "previous_year", Today).Comparison()!;

        Assert.Equal((new DateOnly(2026, 2, 19), new DateOnly(2026, 2, 28)), (previous.From, previous.To));
        Assert.Equal((new DateOnly(2025, 3, 1), new DateOnly(2025, 3, 10)), (year.From, year.To));
    }

    [Theory]
    [InlineData("2026-03-02", "2026-03-01")]
    [InlineData("2024-01-01", "2026-03-01")]
    public void Resolve_InvertedOrTooLong_IsRefused(string from, string to) =>
        _ = Assert.Throws<RequestValidationException>(() => ReportPeriod.Resolve(from, to, null, Today));
}
