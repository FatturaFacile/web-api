// <copyright file="AnalyticsValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics;

namespace FatturaFacile.UnitTests.Analytics;

public sealed class AnalyticsValidatorTests
{
    [Fact]
    public void KpiReport_RefusesUnknownValues()
    {
        var result = new KpiReportQueryValidator().Validate(new KpiReportQuery("1/2/2026", null, "other", "cache", ["nope"]));

        Assert.Equal(4, result.Errors.Count);
    }

    [Fact]
    public void DueCalendar_RefusesAnInvertedRangeAndBadFlags()
    {
        var result = new DueCalendarQueryValidator().Validate(new DueCalendarQuery("2026-02-01", "2026-01-01", "both", null, "yes"));

        Assert.Equal(3, result.Errors.Count);
    }

    [Fact]
    public void Snapshots_RefuseAnIndicatorThatIsNotStored() =>
        Assert.False(new ListKpiSnapshotsQueryValidator().Validate(new ListKpiSnapshotsQuery("hr-headcount", null, null)).IsValid);

    [Theory]
    [InlineData("1999", false)]
    [InlineData("2026", true)]
    [InlineData(null, true)]
    public void Year_IsBounded(string? year, bool valid)
    {
        Assert.Equal(valid, new RevenueComparisonQueryValidator().Validate(new RevenueComparisonQuery(year)).IsValid);
        Assert.Equal(valid, new BreakdownQueryValidator().Validate(new BreakdownQuery("product", year)).IsValid);
    }

    [Fact]
    public void SavedReport_CustomPresetRequiresDates()
    {
        var command = new SaveReportDefinitionCommand(null, "Name", null, ["sales"], "custom", null, null, null, null);

        var result = new SaveReportDefinitionCommandValidator().Validate(command);

        Assert.Equal(["FromDate", "ToDate"], result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public void ExportDetail_RefusesABadDate() =>
        Assert.False(new ExportKpiDetailQueryValidator().Validate(new ExportKpiDetailQuery("sales", "x", null)).IsValid);
}
