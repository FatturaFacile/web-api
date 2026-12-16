// <copyright file="MarketRateGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.Application.FxHedging.MarketRates;

/// <summary>The columns of the list of market rates.</summary>
public static class MarketRateGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<FxMarketRate> Map { get; } = new GridColumnMap<FxMarketRate>()
        .Add("id", r => r.Id)
        .Add("rate_date", r => r.RateDate)
        .Add("base_currency", r => r.BaseCurrency)
        .Add("quote_currency", r => r.QuoteCurrency)
        .Add("tenor_days", r => r.TenorDays)
        .Add("rate", r => r.Rate)
        .Add("swap_points", r => r.SwapPoints)
        .Add("source", r => r.Source)
        .Add("is_manual", r => r.IsManual);
}
