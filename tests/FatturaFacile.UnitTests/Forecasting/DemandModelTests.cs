// <copyright file="DemandModelTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Forecasting;

namespace FatturaFacile.UnitTests.Forecasting;

/// <summary>The demand model, its accuracy and the request rules.</summary>
public sealed class DemandModelTests
{
    [Fact]
    public void Forecast_OfAShortSeries_UsesTheMean()
    {
        var result = HoltWinters.Forecast([1d, 2d, 3d], 12, 2);

        Assert.Equal(HoltWinters.Mean, result.Model);
        Assert.Equal([2d, 2d], result.Predictions);
        Assert.Equal(1d, result.ResidualStdDev, 6);
        Assert.Equal(1d, result.SeasonalityIndex);
    }

    [Fact]
    public void Forecast_OfASingleObservation_HasNoDeviation() =>
        Assert.Equal(0d, HoltWinters.Forecast([5d], 12, 1).ResidualStdDev);

    [Fact]
    public void Forecast_OfAFlatSeries_KeepsTheMeanModel()
    {
        var result = HoltWinters.Forecast([.. Enumerable.Repeat(10d, 24)], 12, 1);

        Assert.Equal((HoltWinters.Mean, 10d), (result.Model, result.Predictions[0]));
    }

    [Fact]
    public void Forecast_OfASeasonalSeries_FollowsTheSeason()
    {
        var series = Enumerable.Range(0, 36).Select(i => i % 12 == 0 ? 100d : 10d).ToList();

        var result = HoltWinters.Forecast(series, 12, 2);

        Assert.Equal(HoltWinters.Seasonal, result.Model);
        Assert.Equal(100d, result.Predictions[0], 6);
        Assert.Equal(10d, result.Predictions[1], 6);
    }

    [Fact]
    public void Accuracy_SkipsThePeriodsWithoutSalesInTheMape()
    {
        var metrics = AccuracyMetrics.From([(10m, 8m), (0m, 5m)]);

        Assert.Equal((20m, 70m, 2), (metrics.Mape, metrics.Wape, metrics.SampleSize));
        Assert.Equal(new AccuracyMetrics(), AccuracyMetrics.From([]));
    }

    [Fact]
    public void Validators_CheckTheLimits()
    {
        Assert.False(new TrainPaymentModelsCommandValidator().Validate(new TrainPaymentModelsCommand(6, 61)).IsValid);
        Assert.True(new TrainPaymentModelsCommandValidator().Validate(new TrainPaymentModelsCommand(null, null)).IsValid);
        Assert.False(new SimulateLiquidityCommandValidator().Validate(new SimulateLiquidityCommand(null, null, null)).IsValid);
        Assert.False(new SimulateLiquidityCommandValidator().Validate(new SimulateLiquidityCommand(91, null, new WhatIfDto { InterestRateDelta = 26m })).IsValid);
        Assert.False(new GetConfidenceBandsQueryValidator().Validate(new GetConfidenceBandsQuery(null, 5)).IsValid);
        Assert.False(new GenerateDemandForecastCommandValidator().Validate(new GenerateDemandForecastCommand(null, null, 13, 1m)).IsValid);
        Assert.False(new ListDemandForecastsQueryValidator().Validate(new ListDemandForecastsQuery(null, null, new string('a', 101))).IsValid);
        Assert.False(new GetForecastAccuracyQueryValidator().Validate(new GetForecastAccuracyQuery(null, null, new string('a', 101))).IsValid);
        Assert.False(new ApplyReorderRulesCommandValidator().Validate(new ApplyReorderRulesCommand([null], null)).IsValid);
        Assert.False(new ApplyReorderRulesCommandValidator().Validate(new ApplyReorderRulesCommand([.. Enumerable.Repeat<Guid?>(Guid.Empty, 201)], null)).IsValid);
        Assert.True(new ApplyReorderRulesCommandValidator().Validate(new ApplyReorderRulesCommand(null, [Guid.Empty])).IsValid);
    }
}
