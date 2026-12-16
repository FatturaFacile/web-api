// <copyright file="SafeHarbourRateFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.SafeHarbour;

/// <summary>The filters of the list of safe harbour rates.</summary>
public sealed record SafeHarbourRateFilters
{
    /// <summary>Gets the fiscal year.</summary>
    public string? FiscalYear { get; init; }

    /// <summary>Gets the currency.</summary>
    public string? Currency { get; init; }
}
