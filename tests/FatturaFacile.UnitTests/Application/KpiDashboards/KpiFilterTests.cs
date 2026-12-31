// <copyright file="KpiFilterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.KpiDashboards;

namespace FatturaFacile.UnitTests.Application.KpiDashboards;

/// <summary>The filter bar: periods, comparisons and validation.</summary>
public sealed class KpiFilterTests
{
    private static readonly DateOnly Today = new(2026, 5, 20);

    /// <summary>Every preset resolves against today.</summary>
    /// <param name="preset">The preset.</param>
    /// <param name="from">The expected first day.</param>
    [Theory]
    [InlineData("mtd", "2026-05-01")]
    [InlineData("qtd", "2026-04-01")]
    [InlineData("ytd", "2026-01-01")]
    [InlineData("last_12m", "2025-05-21")]
    [InlineData(null, "2026-01-01")]
    public void Resolve_Preset(string? preset, string from)
    {
        var filter = KpiFilter.Resolve(new KpiFilterInput { Preset = preset }, Today, "GBP");

        Assert.Equal(from, filter.From.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture));
        Assert.Equal(Today, filter.To);
        Assert.Equal("CHF", filter.Currency);
        Assert.Equal("yoy", filter.Comparison);
        Assert.False(filter.Eliminate);
    }

    /// <summary>Custom dates, currency, toggle and identifiers are read.</summary>
    [Fact]
    public void Resolve_Custom()
    {
        var company = Guid.NewGuid();
        var filter = KpiFilter.Resolve(
            new KpiFilterInput { From = "2026-01-01", To = "2026-03-31", CompanyIds = [company.ToString(), company.ToString()], Eliminations = "1" },
            Today,
            "EUR");

        Assert.Equal(new DateOnly(2026, 3, 31), filter.To);
        Assert.Equal(90, filter.Days);
        Assert.Equal("EUR", filter.Currency);
        Assert.True(filter.Eliminate);
        Assert.Equal([company], filter.CompanyIds);
        Assert.True(filter.IncludesCompany(company));
        Assert.False(filter.IncludesCompany(companyId: null));
        Assert.True(filter.IncludesCostCenter(costCenterId: null));
    }

    /// <summary>Each comparison has its prior period, the budget none.</summary>
    /// <param name="comparison">The comparison.</param>
    /// <param name="from">The expected first day.</param>
    /// <param name="to">The expected last day.</param>
    [Theory]
    [InlineData("yoy", "2025-03-01", "2025-03-31")]
    [InlineData("mom", "2026-02-01", "2026-02-28")]
    [InlineData("ytd", "2025-01-01", "2025-03-31")]
    [InlineData("budget", null, null)]
    public void Prior(string comparison, string? from, string? to)
    {
        var prior = new KpiFilter { From = new(2026, 3, 1), To = new(2026, 3, 31), Comparison = comparison }.Prior();

        Assert.Equal(from, prior?.From.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture));
        Assert.Equal(to, prior?.To.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture));
    }

    /// <summary>Wrong values are refused.</summary>
    [Fact]
    public void Validator_Refuses()
    {
        var validator = new KpiFilterInputValidator();

        var bad = validator.Validate(new KpiFilterInput
        {
            Preset = "week",
            Comparison = "qoq",
            Currency = "USD",
            Eliminations = "yes",
            From = "1/1/2026",
            CompanyIds = ["x"],
            CostCenterIds = ["y"],
        });
        var reversed = validator.Validate(new KpiFilterInput { From = "2026-02-01", To = "2026-01-01" });
        var missing = validator.Validate(new KpiFilterInput { Preset = "custom" });

        Assert.Equal(7, bad.Errors.Count);
        Assert.False(reversed.IsValid);
        Assert.Equal(2, missing.Errors.Count);
        Assert.True(validator.Validate(new KpiFilterInput()).IsValid);
    }
}
