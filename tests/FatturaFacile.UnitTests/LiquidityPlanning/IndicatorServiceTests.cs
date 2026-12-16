// <copyright file="IndicatorServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Forecast;
using FatturaFacile.Domain.LiquidityPlanning;

namespace FatturaFacile.UnitTests.LiquidityPlanning;

/// <summary>The crisis indicators of the liquidity planning: DSCR, capital, PFN and liquidity.</summary>
public sealed class IndicatorServiceTests
{
    private static readonly DateOnly Start = new(2027, 1, 1);

    [Theory]
    [InlineData(380, "0.95", "critical")]
    [InlineData(400, "1.00", "warning")]
    [InlineData(440, "1.10", "warning")]
    [InlineData(480, "1.20", "healthy")]
    [InlineData(800, "2.00", "healthy")]
    public void Dscr_ComparesTheOperatingFlowWithTheDebtService(int inflow, string expected, string status)
    {
        List<ForecastFlow> flows =
        [
            new(Start.AddDays(5), ForecastFlow.Inflow, ForecastFlow.Certain, "receivable", "INV", inflow),
            new(Start.AddDays(19), ForecastFlow.Outflow, ForecastFlow.Certain, "debt_principal", "LOAN-1", 300m),
            new(Start.AddDays(19), ForecastFlow.Outflow, ForecastFlow.Certain, "debt_interest", "LOAN-1", 100m),
            new(Start.AddDays(20), ForecastFlow.Outflow, ForecastFlow.Estimated, "capex", "Capex", 5000m),
            ForecastFlow.Financing(Start.AddDays(21), 9000m),
        ];

        var indicators = Compute(flows, new LiquiditySettings());

        var dscr = indicators.Dscr;
        Assert.Equal((expected, status, inflow.ToString(System.Globalization.CultureInfo.InvariantCulture) + ".00", "400.00", "300.00", "100.00"), (dscr.Value, dscr.Status, dscr.OperatingCashFlow, dscr.DebtService.Total, dscr.DebtService.Principal, dscr.DebtService.Interest));
        Assert.Equal(("1.00", "1.20", 180), (dscr.Thresholds.Critical, dscr.Thresholds.Warning, dscr.HorizonDays));
    }

    [Fact]
    public void Dscr_ListsTheOperatingMonthsAndTheDebtComponents_InOrder()
    {
        List<ForecastFlow> flows =
        [
            new(new DateOnly(2027, 2, 3), ForecastFlow.Outflow, ForecastFlow.Certain, "debt_interest", "LOAN-1", 10m),
            new(new DateOnly(2027, 1, 9), ForecastFlow.Inflow, ForecastFlow.Certain, "receivable", "A", 100m),
            new(new DateOnly(2027, 1, 20), ForecastFlow.Inflow, ForecastFlow.Certain, "receivable", "B", 50m),
            new(new DateOnly(2027, 1, 21), ForecastFlow.Outflow, ForecastFlow.Probable, "payable", "C", 30m),
            new(Start.AddDays(400), ForecastFlow.Outflow, ForecastFlow.Probable, "payable", "late", 30m),
        ];

        var lines = Compute(flows, new LiquiditySettings()).Dscr.Lines;

        Assert.Equal(
            [("2027-01-01", "operating_inflow", "150.00"), ("2027-01-01", "operating_outflow", "30.00"), ("2027-02-03", "interest", "10.00")],
            lines.Select(l => (l.Date, l.Kind, l.Amount)));
        Assert.Equal("lpApi.category.receivable", lines[0].LabelKey);
        Assert.Null(lines[0].Label);
        Assert.Equal(("LOAN-1", "debt_interest"), (lines[2].Label, lines[2].Category));
    }

    [Fact]
    public void Dscr_DoesNotApply_WithoutDebtService()
    {
        var dscr = Compute([new(Start, ForecastFlow.Inflow, ForecastFlow.Certain, "receivable", "A", 10m)], new LiquiditySettings()).Dscr;

        Assert.Equal((null, "not_applicable", "10.00"), (dscr.Value, dscr.Status, dscr.OperatingCashFlow));
    }

    [Theory]
    [InlineData("CH", -1, "over_indebted")]
    [InlineData("CH", 40_000, "half_capital_lost")]
    [InlineData("CH", 80_000, "watch")]
    [InlineData("CH", 100_000, "ok")]
    [InlineData("IT", 5000, "below_legal_minimum")]
    [InlineData("IT", 40_000, "half_capital_lost")]
    [InlineData("IT", 60_000, "watch")]
    [InlineData("IT", 90_000, "ok")]
    public void Capital_IsJudgedByTheRegimeOfTheJurisdiction(string jurisdiction, int equity, string status)
    {
        var settings = new LiquiditySettings { Jurisdiction = jurisdiction, ShareCapital = 100_000m, LegalMinimumCapital = 10_000m, NetEquityOverride = equity };

        var capital = Compute([], settings).Capital;

        Assert.Equal((status, "override", true, "50000.00", "100000.00"), (capital.Status, capital.Source, capital.Configured, capital.HalfCapital, capital.ShareCapital));
        Assert.Equal(string.Equals(jurisdiction, "CH", StringComparison.Ordinal) ? "CH_CO_725" : "IT_CC_2446_2447", capital.Regime);
    }

    [Fact]
    public void Capital_ReportsTheCoverageOfTheShareCapital()
    {
        var capital = Compute([], new LiquiditySettings { ShareCapital = 100_000m, NetEquityOverride = 90_000m }).Capital;

        Assert.Equal("90.00", capital.CoveragePercent);
    }

    [Fact]
    public void Capital_ReadsTheLedger_AndIsNotMonitored_WithoutAShareCapital()
    {
        var capital = Compute([], new LiquiditySettings(), new LedgerPosition(1234.5m, 0m, 0m)).Capital;

        Assert.Equal((false, "ok", "ledger", "1234.50", null, null, null), (capital.Configured, capital.Status, capital.Source, capital.NetEquity, capital.ShareCapital, capital.HalfCapital, capital.CoveragePercent));
        Assert.False(Compute([], new LiquiditySettings { ShareCapital = 0m }).Capital.Configured);
    }

    [Theory]
    [InlineData(100, "4.00", "breach")]
    [InlineData(130, "3.08", "watch")]
    [InlineData(200, "2.00", "ok")]
    public void Pfn_ComparesTheLeverageWithTheMaximum(int ebitda, string ratio, string status)
    {
        var pfn = Compute([], new LiquiditySettings(), new LedgerPosition(0m, 500m, ebitda), opening: 100m).Pfn;

        Assert.Equal(("400.00", ratio, status, "500.00", "100.00", "3.50"), (pfn.Pfn, pfn.PfnEbitda, pfn.Status, pfn.FinancialDebt, pfn.Cash, pfn.MaxRatio));
    }

    [Fact]
    public void Pfn_WithoutAPositiveEbitda_IsJudgedByTheNetPosition()
    {
        var breach = Compute([], new LiquiditySettings(), new LedgerPosition(0m, 500m, 0m), opening: 100m).Pfn;
        var negative = Compute([], new LiquiditySettings(), new LedgerPosition(0m, 500m, -10m), opening: 900m).Pfn;
        var onlyDebt = Compute([], new LiquiditySettings(), new LedgerPosition(0m, 500m, 0m), opening: 900m).Pfn;
        var nothing = Compute([], new LiquiditySettings(), new LedgerPosition(0m, 0m, 0m)).Pfn;

        Assert.Equal((null, "breach"), (breach.PfnEbitda, breach.Status));
        Assert.Equal("ok", negative.Status);
        Assert.Equal("ok", onlyDebt.Status);
        Assert.Equal("not_applicable", nothing.Status);
    }

    [Fact]
    public void Pfn_UsesTheEbitdaOverride_AndTheScenarioDelta()
    {
        var settings = new LiquiditySettings { EbitdaOverride = 100m };

        var pfn = Compute([], settings, new LedgerPosition(0m, 500m, 9999m), opening: 100m, ebitdaDelta: 100m).Pfn;

        Assert.Equal(("200.00", "2.00", "ok"), (pfn.Ebitda, pfn.PfnEbitda, pfn.Status));
    }

    [Fact]
    public void Liquidity_ReportsTheRunway_TheLowestBalance_AndTheStatus()
    {
        List<ForecastFlow> drain = [new(Start.AddDays(12), ForecastFlow.Outflow, ForecastFlow.Certain, "payable", "A", 300m)];
        List<ForecastFlow> dip = [new(Start.AddDays(12), ForecastFlow.Outflow, ForecastFlow.Certain, "payable", "A", 80m)];

        var negative = Compute(drain, new LiquiditySettings(), opening: 100m).Liquidity;
        var watch = Compute(dip, new LiquiditySettings { MinimumLiquidity = 50m }, opening: 100m).Liquidity;
        var ok = Compute(dip, new LiquiditySettings(), opening: 100m).Liquidity;

        Assert.Equal(("negative", 12, "2027-01-13", "-200.00"), (negative.Status, negative.RunwayDays, negative.FirstNegativeDate, negative.LowestBalance));
        Assert.Equal(("watch", null, null, "20.00", "50.00"), (watch.Status, watch.RunwayDays, watch.FirstNegativeDate, watch.LowestBalance, watch.MinimumBalance));
        Assert.Equal("ok", ok.Status);
    }

    [Fact]
    public void AnnualDelta_ScalesTheChangeOfTheOperatingFlowToAYear()
    {
        List<ForecastFlow> baseline = [new(Start, ForecastFlow.Inflow, ForecastFlow.Certain, "receivable", "A", 1000m)];
        List<ForecastFlow> scenario = [new(Start, ForecastFlow.Inflow, ForecastFlow.Certain, "receivable", "A", 500m), ForecastFlow.Financing(Start, 700m)];

        Assert.Equal(-500m * 365 / 180, IndicatorService.AnnualDelta(baseline, scenario, 180));
    }

    private static IndicatorsDto Compute(IReadOnlyList<ForecastFlow> flows, LiquiditySettings settings, LedgerPosition? position = null, decimal opening = 0m, decimal ebitdaDelta = 0m)
    {
        var projection = ProjectionBuilder.Build(opening, flows, Start);
        return IndicatorService.Compute(flows, projection, new IndicatorContext(opening, Start, 180, settings, position ?? new LedgerPosition(0m, 0m, 0m)), ebitdaDelta);
    }
}
