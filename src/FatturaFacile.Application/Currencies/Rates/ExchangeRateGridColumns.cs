// <copyright file="ExchangeRateGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Settings;

namespace FatturaFacile.Application.Currencies.Rates;

/// <summary>The grid columns of the rates.</summary>
public static class ExchangeRateGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<ExchangeRate> Map { get; } = new GridColumnMap<ExchangeRate>()
        .Add("id", r => r.Id)
        .Add("base", r => r.Source)
        .Add("quote", r => r.Target)
        .Add("rate", r => r.Rate)
        .Add("rate_type", r => r.RateType)
        .Add("source", r => r.RateSource)
        .Add("valid_on", r => r.EffectiveDate)
        .Add("version", r => r.Version);
}
