// <copyright file="ReportPresetsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics;
using FatturaFacile.Domain.Analytics;

namespace FatturaFacile.UnitTests.Analytics;

public sealed class ReportPresetsTests
{
    [Theory]
    [InlineData("month_to_date", "2026-05-01", "2026-05-20")]
    [InlineData("last_month", "2026-04-01", "2026-04-30")]
    [InlineData("quarter_to_date", "2026-04-01", "2026-05-20")]
    [InlineData("year_to_date", "2026-01-01", "2026-05-20")]
    [InlineData("last_30_days", "2026-04-21", "2026-05-20")]
    [InlineData("custom", "2026-02-01", "2026-02-10")]
    public void Period_ResolvesThePreset(string preset, string from, string to)
    {
        var definition = new ReportDefinition
        {
            PeriodPreset = preset,
            FromDate = new DateOnly(2026, 2, 1),
            ToDate = new DateOnly(2026, 2, 10),
            Compare = "none",
        };

        var period = ReportPresets.Period(definition, new DateOnly(2026, 5, 20));

        Assert.Equal(ReportPeriod.Parse(from), period.From);
        Assert.Equal(ReportPeriod.Parse(to), period.To);
    }
}
