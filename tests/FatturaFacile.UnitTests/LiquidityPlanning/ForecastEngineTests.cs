// <copyright file="ForecastEngineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Application.LiquidityPlanning.Forecast;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.LiquidityPlanning;

namespace FatturaFacile.UnitTests.LiquidityPlanning;

/// <summary>The occurrences of the manual items, the projection and the scenario engine of the liquidity planning.</summary>
public sealed class ForecastEngineTests
{
    private static readonly DateOnly Start = new(2027, 1, 10);

    [Fact]
    public void ManualItem_Once_IsInsideTheWindowOrNot()
    {
        var item = new ForecastManualItem { Frequency = "once", FirstDate = new DateOnly(2027, 2, 1) };

        Assert.Equal([new DateOnly(2027, 2, 1)], item.OccurrencesBetween(Start, new DateOnly(2027, 3, 1)));
        Assert.Empty(item.OccurrencesBetween(new DateOnly(2027, 2, 2), new DateOnly(2027, 3, 1)));
        Assert.Empty(item.OccurrencesBetween(Start, new DateOnly(2027, 1, 31)));
    }

    [Theory]
    [InlineData("weekly", 13, "2027-01-17")]
    [InlineData("monthly", 4, "2027-02-10")]
    [InlineData("quarterly", 2, "2027-04-10")]
    [InlineData("yearly", 1, "2028-01-10")]
    [InlineData("unknown", 4, "2027-02-10")]
    public void ManualItem_Repeats_WithItsFrequency(string frequency, int expected, string second)
    {
        var item = new ForecastManualItem { Frequency = frequency, FirstDate = Start };

        var dates = item.OccurrencesBetween(Start, new DateOnly(2027, 4, 10));

        Assert.Equal(expected, dates.Count);
        Assert.Equal(Start, dates[0]);
        Assert.Contains(DateOnly.ParseExact(second, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), item.OccurrencesBetween(Start, new DateOnly(2028, 12, 31)));
    }

    [Fact]
    public void ManualItem_StopsAtItsEndDate_AndSkipsTheDaysBeforeTheWindow()
    {
        var item = new ForecastManualItem { Frequency = "monthly", FirstDate = new DateOnly(2026, 11, 20), EndDate = new DateOnly(2027, 3, 20) };

        var dates = item.OccurrencesBetween(Start, new DateOnly(2027, 12, 31));

        Assert.Equal([new DateOnly(2027, 1, 20), new DateOnly(2027, 2, 20), new DateOnly(2027, 3, 20)], dates);
    }

    [Fact]
    public void FlowContext_PicksTheStart_ForOverdueDays_AndReadsTheTermDays()
    {
        var context = new FlowContext("CHF", Start, Start.AddDays(180), new LiquiditySettings());

        Assert.Equal(Start, context.OnOrAfterStart(date: null));
        Assert.Equal(Start, context.OnOrAfterStart(new DateOnly(2026, 12, 1)));
        Assert.Equal(new DateOnly(2027, 2, 1), context.OnOrAfterStart(new DateOnly(2027, 2, 1)));
        Assert.Equal(30, FlowContext.TermDays(terms: null));
        Assert.Equal(30, FlowContext.TermDays("immediate"));
        Assert.Equal(60, FlowContext.TermDays("60 gg"));
        Assert.Equal(45, FlowContext.TermDays("net 45"));
        Assert.Equal(300, FlowContext.TermDays("3000"));
    }

    [Fact]
    public void Flow_KnowsItsKind()
    {
        Assert.True(Flow("receivable", ForecastFlow.Inflow).IsCustomerInflow);
        Assert.False(Flow("payable", ForecastFlow.Inflow).IsCustomerInflow);
        Assert.True(Flow("payable", ForecastFlow.Outflow).IsSupplierOutflow);
        Assert.False(Flow("payable", ForecastFlow.Inflow).IsSupplierOutflow);
        Assert.True(Flow("capex", ForecastFlow.Outflow).IsCapex);
        Assert.True(Flow("debt_interest", ForecastFlow.Outflow).IsDebtService);
        Assert.False(Flow("debt_interest", ForecastFlow.Inflow).IsDebtService);
        Assert.True(ForecastFlow.Financing(Start, 5m).IsFinancing);
        Assert.False(Flow("other", ForecastFlow.Inflow).IsFinancing);
        Assert.Equal(7.35m, Flow("other", ForecastFlow.Inflow).WithAmount(7.349m).Amount);
    }

    [Fact]
    public void Projection_BuildsTheDailyWeeklyAndHorizonFigures()
    {
        List<ForecastFlow> flows =
        [
            new(Start.AddDays(-5), ForecastFlow.Inflow, ForecastFlow.Certain, "receivable", "INV-1", 100m),
            new(Start.AddDays(2), ForecastFlow.Outflow, ForecastFlow.Probable, "payable", "BILL-1", 40m),
            new(Start.AddDays(2), ForecastFlow.Inflow, ForecastFlow.Estimated, "other", "x", 10m),
            new(Start.AddDays(40), ForecastFlow.Outflow, ForecastFlow.Certain, "payable", "BILL-2", 500m),
            new(Start.AddDays(400), ForecastFlow.Inflow, ForecastFlow.Certain, "receivable", "far", 999m),
        ];

        var projection = ProjectionBuilder.Build(1000m, flows, Start);

        Assert.Equal(181, projection.Days.Count);
        Assert.Equal(181, projection.Dto.Daily.Count);
        Assert.Equal(26, projection.Dto.Weekly.Count);
        var first = projection.Dto.Daily[0];
        Assert.Equal(("2027-01-10", "100.00", "0.00", "100.00", "1100.00"), (first.Date, first.Inflows, first.Outflows, first.Net, first.Closing));
        Assert.Equal("100.00", first.Tiers["certain"].Inflows);
        var third = projection.Dto.Daily[2];
        Assert.Equal(("10.00", "40.00", "-30.00", "1070.00"), (third.Inflows, third.Outflows, third.Net, third.Closing));
        Assert.Equal("40.00", third.Tiers["probable"].Outflows);
        Assert.Equal("10.00", third.Tiers["estimated"].Inflows);
        Assert.Null(projection.Dto.NegativeBalance);
        Assert.Equal(4, projection.Horizons.Count);
        var thirty = projection.Horizons[0];
        Assert.Equal((30, "2027-02-09", "110.00", "40.00", "70.00", "1070.00", "1000.00", "2027-01-10"), (thirty.Days, thirty.Until, thirty.Inflows, thirty.Outflows, thirty.Net, thirty.ClosingBalance, thirty.MinBalance, thirty.MinDate));
        Assert.Equal("570.00", projection.Horizons[1].ClosingBalance);
        Assert.Equal("570.00", projection.Horizons[3].ClosingBalance);
        var week = projection.Dto.Weekly[0];
        Assert.Equal(("2027-01-10", "2027-01-16"), (week.Date, week.WeekEnd));
        Assert.Equal("1070.00", week.Closing);
        Assert.Equal(("2027-07-04", "2027-07-09"), (projection.Dto.Weekly[^1].Date, projection.Dto.Weekly[^1].WeekEnd));
    }

    [Fact]
    public void Projection_FindsTheFirstNegativeDay_AndTheLowestBalance()
    {
        List<ForecastFlow> flows =
        [
            new(Start.AddDays(3), ForecastFlow.Outflow, ForecastFlow.Certain, "payable", "A", 150m),
            new(Start.AddDays(10), ForecastFlow.Outflow, ForecastFlow.Certain, "payable", "B", 100m),
            new(Start.AddDays(20), ForecastFlow.Inflow, ForecastFlow.Certain, "receivable", "C", 500m),
        ];

        var projection = ProjectionBuilder.Build(100m, flows, Start);

        var negative = projection.Dto.NegativeBalance!;
        Assert.Equal(("2027-01-13", "-150.00", "2027-01-20"), (negative.FirstDate, negative.MinBalance, negative.MinDate));
        Assert.Equal("2027-01-20", projection.Horizons[0].MinDate);
        Assert.Equal("-150.00", projection.Horizons[0].MinBalance);
    }

    [Fact]
    public void Scenario_WithNeutralLevers_ReturnsTheBaseline()
    {
        List<ForecastFlow> flows = [Flow("receivable", ForecastFlow.Inflow)];

        Assert.Same(flows, ScenarioApplier.Apply(flows, new Levers(), Start));
    }

    [Fact]
    public void Scenario_DelaysAShareOfTheCollections_AndScalesTheInflows()
    {
        List<ForecastFlow> flows = [new(Start.AddDays(5), ForecastFlow.Inflow, ForecastFlow.Certain, "receivable", "INV", 1000m)];

        var delayed = ScenarioApplier.Apply(flows, new Levers { CollectionDelayDays = 30, CollectionDelaySharePercent = 20 }, Start);
        var all = ScenarioApplier.Apply(flows, new Levers { CollectionDelayDays = 10, CollectionDelaySharePercent = 100, InflowChangePercent = -50m }, Start);
        var noShare = ScenarioApplier.Apply(flows, new Levers { CollectionDelayDays = 10, CollectionDelaySharePercent = 0, InflowChangePercent = 10m }, Start);

        Assert.Equal([(Start.AddDays(35), 200m), (Start.AddDays(5), 800m)], delayed.Select(f => (f.Date, f.Amount)));
        Assert.Equal([(Start.AddDays(15), 500m)], all.Select(f => (f.Date, f.Amount)));
        Assert.Equal([(Start.AddDays(5), 1100m)], noShare.Select(f => (f.Date, f.Amount)));
    }

    [Fact]
    public void Scenario_ChangesTheOutflows_ByKind()
    {
        List<ForecastFlow> flows =
        [
            new(Start.AddDays(3), ForecastFlow.Outflow, ForecastFlow.Certain, "payable", "BILL", 100m),
            new(Start.AddDays(3), ForecastFlow.Outflow, ForecastFlow.Estimated, "payroll", "Payroll", 100m),
            new(Start.AddDays(3), ForecastFlow.Outflow, ForecastFlow.Certain, "debt_principal", "Loan", 100m),
            new(Start.AddDays(3), ForecastFlow.Inflow, ForecastFlow.Probable, "other", "Grant", 100m),
            new(Start.AddDays(60), ForecastFlow.Outflow, ForecastFlow.Estimated, "capex", "Capex", 100m),
            new(Start.AddDays(5), ForecastFlow.Outflow, ForecastFlow.Estimated, "capex", "Capex soon", 100m),
        ];

        var result = ScenarioApplier.Apply(flows, new Levers { OutflowChangePercent = 10m, RawMaterialIncreasePercent = 15m, CapexAccelerationDays = 30, CapexChangePercent = -50m }, Start);

        Assert.Equal(126.5m, result[0].Amount);
        Assert.Equal(110m, result[1].Amount);
        Assert.Equal(100m, result[2].Amount);
        Assert.Equal(100m, result[3].Amount);
        Assert.Equal((Start.AddDays(30), 50m), (result[4].Date, result[4].Amount));
        Assert.Equal((Start, 50m), (result[5].Date, result[5].Amount));
    }

    [Fact]
    public void Scenario_AddsTheAdditionalFinancing_OnItsDate_OrOnTheFirstDay()
    {
        List<ForecastFlow> flows = [Flow("receivable", ForecastFlow.Inflow)];

        var dated = ScenarioApplier.Apply(flows, new Levers { AdditionalFinancingAmount = 5000m, AdditionalFinancingDate = Start.AddDays(20) }, Start);
        var past = ScenarioApplier.Apply(flows, new Levers { AdditionalFinancingAmount = 5000m, AdditionalFinancingDate = Start.AddDays(-20) }, Start);
        var undated = ScenarioApplier.Apply(flows, new Levers { AdditionalFinancingAmount = 5000m }, Start);

        Assert.Equal((Start.AddDays(20), 5000m, true), (dated[1].Date, dated[1].Amount, dated[1].IsFinancing));
        Assert.Equal(Start, past[1].Date);
        Assert.Equal(Start, undated[1].Date);
    }

    [Fact]
    public void LeversInput_IsEmpty_UntilAFieldIsSent()
    {
        Assert.True(new LeversInput().IsEmpty);
        Assert.False(new LeversInput { CapexChangePercent = new Optional<decimal?>(1m) }.IsEmpty);
    }

    private static ForecastFlow Flow(string category, string direction) => new(Start.AddDays(1), direction, ForecastFlow.Certain, category, "label", 10m);
}
