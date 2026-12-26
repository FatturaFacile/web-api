// <copyright file="LiquidityProjectorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Forecasting;

namespace FatturaFacile.UnitTests.Forecasting;

/// <summary>The daily cash buckets.</summary>
public sealed class LiquidityProjectorTests
{
    private static readonly DateOnly Today = new(2026, 3, 1);

    [Fact]
    public void Project_SeparatesTheBandsByTheCollectionDates()
    {
        var days = LiquidityProjector.Project(Input());

        Assert.Equal(10, days.Count);
        Assert.Equal(new BandDto(-100m, -100m, -100m), days[0].Balance);
        Assert.Equal(new BandDto(0m, 0m, 1000m), days[1].Inflows with { P10 = 0m, P50 = 0m });
        Assert.Equal(new BandDto(-50m, -50m, 950m), days[2].Balance);
        Assert.Equal(new BandDto(-50m, 950m, 950m), days[3].Balance);
        Assert.Equal(30m, days[6].StatutoryTotal);
        Assert.Equal(new BandDto(-100m, 900m, 900m), days[9].Balance);
        Assert.Equal(new CashTroughDto("2026-03-02", -100m), CashTroughDto.Of(days));
    }

    [Fact]
    public void Project_AppliesTheOverrides()
    {
        var days = LiquidityProjector.Project(Input(new WhatIfDto
        {
            GlobalCustomerDelayShiftDays = 2,
            RevenueGrowthPercentage = 10m,
            SupplierPaymentExtensionDays = 8,
            InterestRateDelta = 25m,
        }));

        Assert.Equal(0m, days[0].Outflows.P50);
        Assert.Equal(200m, days[2].Outflows.P50);
        Assert.Equal(55m, days[2].Inflows.P50);
        Assert.Equal(1100m, days[5].Inflows.P50);
        Assert.Equal(new BandDto(0.03m, 0.03m, 0m), days[3].FinancingCost with { P90 = 0m });
    }

    [Fact]
    public void Project_RejectsAnEmptyHorizon()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => LiquidityProjector.Project(new ProjectionInput { Today = Today }));
        Assert.Null(CashTroughDto.Of([]));
    }

    private static ProjectionInput Input(WhatIfDto? whatIf = null) => new()
    {
        Today = Today,
        HorizonDays = 10,
        StartingCash = 100m,
        Receivables = [new ProjectionReceivable(1000m, Today.AddDays(2), Today.AddDays(4), Today.AddDays(30))],
        Payables = [new ProjectionPayment(200m, Today.AddDays(-5))],
        Recurring = [new ProjectionPayment(50m, Today.AddDays(3), IsInflow: true), new ProjectionPayment(20m, Today.AddDays(6))],
        Statutory = [new StatutoryEventDto { Date = "2026-03-08", Code = "F24", Amount = 30m }],
        WhatIf = whatIf ?? new WhatIfDto(),
    };
}
