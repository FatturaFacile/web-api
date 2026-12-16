// <copyright file="SettlementFiguresDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Settlement;

/// <summary>The figures of a settlement.</summary>
public sealed record SettlementFiguresDto
{
    /// <summary>Gets the spot rate of the settlement.</summary>
    public decimal SettlementSpotRate { get; init; }

    /// <summary>Gets the locked-in rate of the contract.</summary>
    public decimal LockedRate { get; init; }

    /// <summary>Gets the amount settled.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets the notional settled, in the buy currency.</summary>
    public decimal SettledNotional { get; init; }

    /// <summary>Gets the value at the locked-in rate, in the reporting currency.</summary>
    public decimal HedgedValueReporting { get; init; }

    /// <summary>Gets the value at the spot rate, in the reporting currency.</summary>
    public decimal UnhedgedValueReporting { get; init; }

    /// <summary>Gets the realised result, in the reporting currency.</summary>
    public decimal RealizedResultReporting { get; init; }

    /// <summary>Gets the currency the result was computed in before the conversion.</summary>
    public string ResultCurrency { get; init; } = string.Empty;
}
