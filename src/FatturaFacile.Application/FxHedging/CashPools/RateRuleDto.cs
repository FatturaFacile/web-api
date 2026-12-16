// <copyright file="RateRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>The rule of an intercompany interest rate.</summary>
public sealed record RateRuleDto
{
    /// <summary>Gets the name of the reference rate.</summary>
    public string ReferenceRate { get; init; } = string.Empty;

    /// <summary>Gets the reference rate, in percent.</summary>
    public decimal ReferenceRatePercent { get; init; }

    /// <summary>Gets the spread, in basis points.</summary>
    public int SpreadBps { get; init; }

    /// <summary>Gets the lowest rate, in percent.</summary>
    public decimal? FloorPercent { get; init; }
}
