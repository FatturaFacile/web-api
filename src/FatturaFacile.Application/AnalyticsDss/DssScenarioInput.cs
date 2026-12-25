// <copyright file="DssScenarioInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The sliders of the what-if simulator; percentages are whole numbers.</summary>
public sealed record DssScenarioInput
{
    /// <summary>Gets the price change.</summary>
    public decimal? PricePct { get; init; }

    /// <summary>Gets the cost of goods change.</summary>
    public decimal? CogsPct { get; init; }

    /// <summary>Gets the operating expense change.</summary>
    public decimal? OpexPct { get; init; }

    /// <summary>Gets the change of days sales outstanding.</summary>
    public decimal? DsoDaysDelta { get; init; }

    /// <summary>Gets the currency shift.</summary>
    public decimal? FxShiftPct { get; init; }

    /// <summary>Gets the change of full time equivalents.</summary>
    public decimal? FteDelta { get; init; }
}
