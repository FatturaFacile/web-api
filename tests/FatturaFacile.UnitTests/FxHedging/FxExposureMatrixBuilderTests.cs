// <copyright file="FxExposureMatrixBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Exposure;

namespace FatturaFacile.UnitTests.FxHedging;

/// <summary>The net currency exposure matrix: the buckets by month, the hedge ratio and the status of every currency.</summary>
public sealed class FxExposureMatrixBuilderTests
{
    private static readonly DateOnly AsOf = new(2030, 1, 15);
    private static readonly ExposurePolicyDto Policy = new() { MinRatio = 60m, MaxRatio = 100m };

    [Fact]
    public void Matrix_BucketsTheItemsByMonth_AndClampsTheDatesToTheHorizon()
    {
        var matrix = Build(
            [
                new FxExposureItem("USD", new DateOnly(2030, 1, 5), FxExposureKinds.Bank, 500m),
                new FxExposureItem("usd", new DateOnly(2030, 1, 20), FxExposureKinds.Receivable, 1_000m),
                new FxExposureItem("USD", new DateOnly(2030, 2, 10), FxExposureKinds.Payable, 200m),
                new FxExposureItem("USD", new DateOnly(2030, 3, 1), FxExposureKinds.SalesOrder, 50m),
                new FxExposureItem("USD", new DateOnly(2031, 6, 1), FxExposureKinds.PurchaseOrder, 10m),
                new FxExposureItem("NOK", new DateOnly(2029, 12, 1), FxExposureKinds.Bank, 10m),
            ],
            [new FxHedgePosition("USD", new DateOnly(2030, 1, 25), -900m), new FxHedgePosition("USD", new DateOnly(2030, 2, 25), 120m)]);

        Assert.Equal<IEnumerable<string>>(["2030-01", "2030-02", "2030-03"], matrix.Months);
        Assert.Equal<IEnumerable<string>>(["AUD", "CHF", "EUR", "GBP", "JPY", "NOK", "USD"], matrix.Currencies.Keys);
        var usd = matrix.Currencies["USD"];
        Assert.False(usd.IsReporting);
        Assert.Equal((500m, 1_000m, 1_500m, -900m, 600m), (usd.Rows[0].BankBalance, usd.Rows[0].Receivables, usd.Rows[0].NetExposure, usd.Rows[0].ForwardCoverage, usd.Rows[0].UncoveredExposure));
        Assert.Equal((60m, FxExposureStatuses.WithinPolicy), (usd.Rows[0].HedgeRatio, usd.Rows[0].Status));
        Assert.Equal((-200m, 120m, 60m, FxExposureStatuses.WithinPolicy), (usd.Rows[1].NetExposure, usd.Rows[1].ForwardCoverage, usd.Rows[1].HedgeRatio, usd.Rows[1].Status));
        Assert.Equal((40m, 0m, 0m, FxExposureStatuses.UnderHedged), (usd.Rows[2].NetExposure, usd.Rows[2].ForwardCoverage, usd.Rows[2].HedgeRatio, usd.Rows[2].Status));
        Assert.Equal("total", usd.Totals.Month);
        Assert.Equal((1_340m, -780m, 560m, 58.21m), (usd.Totals.NetExposure, usd.Totals.ForwardCoverage, usd.Totals.UncoveredExposure, usd.Totals.HedgeRatio));
        Assert.Equal((210m, 1_050m), (usd.Totals.Payables + usd.Totals.PurchaseOrders, usd.Totals.Receivables + usd.Totals.SalesOrders));
        Assert.Equal(10m, matrix.Currencies["NOK"].Rows[0].BankBalance);
    }

    [Fact]
    public void Matrix_GivesEveryCurrencyItsStatus()
    {
        var matrix = Build(
            [
                new FxExposureItem("EUR", new DateOnly(2030, 1, 5), FxExposureKinds.Bank, 1_000m),
                new FxExposureItem("GBP", new DateOnly(2030, 3, 1), FxExposureKinds.SalesOrder, 1_000m),
                new FxExposureItem("CHF", new DateOnly(2030, 3, 1), FxExposureKinds.PurchaseOrder, 1_000m),
                new FxExposureItem("JPY", new DateOnly(2030, 1, 5), FxExposureKinds.Receivable, 100m),
                new FxExposureItem("JPY", new DateOnly(2030, 1, 6), FxExposureKinds.Payable, 100m),
            ],
            [
                new FxHedgePosition("GBP", new DateOnly(2030, 3, 2), -100m),
                new FxHedgePosition("CHF", new DateOnly(2030, 3, 2), 1_100m),
                new FxHedgePosition("JPY", new DateOnly(2030, 1, 7), -50m),
            ]);

        var euro = matrix.Currencies["EUR"];
        Assert.True(euro.IsReporting);
        Assert.Equal(FxExposureStatuses.Reporting, euro.Totals.Status);
        Assert.Null(euro.Totals.HedgeRatio);
        Assert.Equal((10m, FxExposureStatuses.UnderHedged), (matrix.Currencies["GBP"].Totals.HedgeRatio, matrix.Currencies["GBP"].Totals.Status));
        Assert.Equal((110m, FxExposureStatuses.OverHedged), (matrix.Currencies["CHF"].Totals.HedgeRatio, matrix.Currencies["CHF"].Totals.Status));
        Assert.Equal((FxExposureStatuses.OverHedged, 0m), (matrix.Currencies["JPY"].Rows[0].Status, matrix.Currencies["JPY"].Rows[0].NetExposure));
        Assert.Equal(FxExposureStatuses.NoExposure, matrix.Currencies["AUD"].Totals.Status);
        Assert.Null(matrix.Currencies["AUD"].Totals.HedgeRatio);
        Assert.Equal(FxExposureStatuses.NoExposure, matrix.Currencies["AUD"].Rows[1].Status);
    }

    [Fact]
    public void Matrix_RefusesMissingArguments()
    {
        _ = Assert.Throws<ArgumentNullException>(() => FxExposureMatrixBuilder.Build([], [], AsOf, 1, "EUR", [], null!));
        _ = Assert.Throws<ArgumentNullException>(() => FxExposureMatrixBuilder.Build(null!, [], AsOf, 1, "EUR", [], Policy));
        _ = Assert.Throws<ArgumentNullException>(() => FxExposureMatrixBuilder.Build([], null!, AsOf, 1, "EUR", [], Policy));
        _ = Assert.Throws<ArgumentNullException>(() => FxExposureMatrixBuilder.Build([], [], AsOf, 1, null!, [], Policy));
        _ = Assert.Throws<ArgumentNullException>(() => FxExposureMatrixBuilder.Build([], [], AsOf, 1, "EUR", null!, Policy));
    }

    private static FxExposureMatrix Build(IReadOnlyList<FxExposureItem> items, IReadOnlyList<FxHedgePosition> hedges) =>
        FxExposureMatrixBuilder.Build(items, hedges, AsOf, 2, "EUR", ["aud", "CHF", "EUR", "GBP", "JPY"], Policy);
}
