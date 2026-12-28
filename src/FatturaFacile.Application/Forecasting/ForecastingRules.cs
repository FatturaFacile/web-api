// <copyright file="ForecastingRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>The limits and defaults of the forecasting endpoints.</summary>
public static class ForecastingRules
{
    /// <summary>The 13 week horizon in days.</summary>
    public const int ShortHorizonDays = 91;

    /// <summary>The 12 month horizon in days.</summary>
    public const int LongHorizonDays = 365;

    /// <summary>The default half-life of the payment delay weights.</summary>
    public const int DefaultHalfLifeDays = 90;

    /// <summary>The default history a payment model is trained on.</summary>
    public const int DefaultLookbackMonths = 24;

    /// <summary>The history of sales a demand forecast is fitted on.</summary>
    public const int DemandHistoryMonths = 24;

    /// <summary>The months of sales shown next to a forecast.</summary>
    public const int ChartHistoryMonths = 12;

    /// <summary>The most records one apply request names.</summary>
    public const int MaxApplyIds = 200;
}
