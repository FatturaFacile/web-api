// <copyright file="SafeHarbourSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.SafeHarbour;

namespace FatturaFacile.Application.FxHedging.Compliance;

/// <summary>The safe harbour findings and rates of the year of a disclosure report.</summary>
public sealed record SafeHarbourSummaryDto
{
    /// <summary>Gets the number of breaches of the year.</summary>
    public int Breaches { get; init; }

    /// <summary>Gets the number of checks that found no rate of the year.</summary>
    public int MissingRates { get; init; }

    /// <summary>Gets the number of blocked operations.</summary>
    public int Blocked { get; init; }

    /// <summary>Gets the withholding tax at risk.</summary>
    public decimal WithholdingTaxAtRisk { get; init; }

    /// <summary>Gets the rates of the year.</summary>
    public IReadOnlyList<SafeHarbourRateDto> Rates { get; init; } = [];
}
