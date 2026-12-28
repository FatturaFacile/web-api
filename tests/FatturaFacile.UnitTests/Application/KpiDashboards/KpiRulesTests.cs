// <copyright file="KpiRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.KpiDashboards;
using FatturaFacile.Domain.KpiDashboards;
using FatturaFacile.Domain.Settings;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application.KpiDashboards;

/// <summary>Access, conversion, thresholds, refresh and mapping rules.</summary>
public sealed class KpiRulesTests
{
    /// <summary>Roles and grants open cockpits.</summary>
    [Fact]
    public void Access_Cockpits()
    {
        var owner = new KpiAccess("owner", []);
        var accountant = new KpiAccess("accountant", []);
        var granted = new KpiAccess("member", ["kpi.cockpit.hr"]);

        Assert.All(KpiVocabulary.Roles, role => Assert.True(owner.CanOpen(role)));
        Assert.True(accountant.CanOpen("cfo"));
        Assert.False(accountant.CanOpen("ceo"));
        Assert.True(accountant.CanOpen("custom"));
        Assert.True(granted.CanOpen("hr"));
        Assert.False(granted.SeesCompensation);
        Assert.True(new KpiAccess("member", ["kpi.*"]).CanOpen("sales"));
        Assert.False(new KpiAccess("owner", ["deny:kpi_dashboards"]).CanOpen("ceo"));
        Assert.False(new KpiAccess(string.Empty, []).CanOpen("custom"));
        Assert.True(new KpiAccess("member", ["kpi.hr.compensation"]).SeesCompensation);
    }

    /// <summary>Entity and cost center grants narrow the filter, except for the owner.</summary>
    [Fact]
    public void Access_Restrict()
    {
        var company = Guid.NewGuid();
        var other = Guid.NewGuid();
        var filter = new KpiFilter { From = new(2026, 1, 1), To = new(2026, 1, 31) };
        var narrowed = new KpiAccess("accountant", ["kpi.entity:" + company, "kpi.cost_center:nonsense"]);

        Assert.Equal([company], narrowed.Restrict(filter, companyScope: null).CompanyIds);
        Assert.Equal([company], narrowed.Restrict(filter with { CompanyIds = [company, other] }, companyScope: null).CompanyIds);
        Assert.Equal([Guid.Empty], narrowed.Restrict(filter with { CompanyIds = [other] }, companyScope: null).CompanyIds);
        Assert.Equal([Guid.Empty], narrowed.Restrict(filter, companyScope: null).CostCenterIds);
        Assert.Equal([other], new KpiAccess("admin", []).Restrict(filter, [other]).CompanyIds);
        Assert.Empty(new KpiAccess("owner", ["kpi.entity:" + company]).Restrict(filter, companyScope: null).CompanyIds);
    }

    /// <summary>Flows use the average rate of the period, positions the closing rate.</summary>
    [Fact]
    public void Fx_AverageAndClosing()
    {
        static ExchangeRate Rate(int month, decimal value) => new("CHF", "EUR", new DateOnly(2026, month, 1), value);
        var fx = new KpiFx("CHF", [Rate(1, 1.0m), Rate(2, 1.2m)]);
        var from = new DateOnly(2026, 1, 1);
        var to = new DateOnly(2026, 2, 28);

        Assert.Equal(1m, fx.Rate("CHF", from, to, closing: true).Rate);
        Assert.False(fx.Rate("USD", from, to, closing: false).Available);
        Assert.Equal(100m, fx.ToAccounting(string.Empty, 100m, to));
        Assert.Equal("average", fx.Rate("EUR", from, to, closing: false).Kind);
    }

    /// <summary>The critical boundary is checked first.</summary>
    /// <param name="comparison">The operator.</param>
    /// <param name="value">The value.</param>
    /// <param name="expected">The expected severity.</param>
    [Theory]
    [InlineData("<", 2, "critical")]
    [InlineData("<", 4, "warning")]
    [InlineData("<=", 3, "critical")]
    [InlineData("<", 9, null)]
    [InlineData(">", 9, "warning")]
    [InlineData(">=", 3, "warning")]
    public void Severity(string comparison, int value, string? expected)
    {
        var lower = comparison[0] == '<';
        var rule = new KpiThresholdRule { Operator = comparison, WarningValue = lower ? 5m : 3m, CriticalValue = lower ? 3m : 10m };

        Assert.Equal(expected, KpiAlertEvaluator.Severity(rule, value)?.Severity);
    }

    /// <summary>Days past due pick the bucket.</summary>
    /// <param name="days">The days past due.</param>
    /// <param name="expected">The bucket.</param>
    [Theory]
    [InlineData(-1, "current")]
    [InlineData(30, "1_30")]
    [InlineData(31, "31_60")]
    [InlineData(90, "61_90")]
    [InlineData(91, "over_90")]
    public void Bucket(int days, string expected)
    {
        var at = new DateOnly(2026, 6, 30);

        Assert.Equal(expected, FinanceKpiWidgetCalculator.Bucket(at.AddDays(-days), at));
    }

    /// <summary>Refreshes close together are folded into one.</summary>
    [Fact]
    public void Cubes_Debounce()
    {
        var state = new KpiCubeState();
        var tenant = Guid.NewGuid();
        var now = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        Assert.Equal((true, 1L), state.Refresh(tenant, now));
        Assert.Equal((false, 1L), state.Refresh(tenant, now.AddSeconds(1)));
        Assert.Equal((true, 2L), state.Refresh(tenant, now.AddSeconds(10)));
    }

    /// <summary>The catalog holds every indicator once and the profile is complete.</summary>
    [Fact]
    public void CatalogAndMapping()
    {
        var configuration = new MapperConfiguration(c => c.AddProfile<KpiMappingProfile>(), NullLoggerFactory.Instance);
        configuration.AssertConfigurationIsValid();
        var entries = configuration.CreateMapper().Map<List<KpiCatalogEntryDto>>(KpiCatalogue.All);

        Assert.Equal(24, entries.Select(e => e.KpiCode).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal("KPI_DASHBOARDS.KPI_DSO_DESC", entries.Single(e => string.Equals(e.KpiCode, "dso", StringComparison.Ordinal)).DescriptionKey);
        Assert.Equal("fatturafacile://kpi/cfo/dso?drill=1", KpiMappingProfile.DeepLink("dso"));
        Assert.Equal(KpiCodes.HeadcountFte, KpiCatalogue.OfRole("hr")[0].Code);
    }
}
