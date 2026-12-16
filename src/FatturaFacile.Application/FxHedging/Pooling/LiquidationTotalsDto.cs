// <copyright file="LiquidationTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>The totals of a liquidation.</summary>
public sealed record LiquidationTotalsDto
{
    /// <summary>Gets the interest the pool owes.</summary>
    public decimal CreditInterest { get; init; }

    /// <summary>Gets the interest the participants owe.</summary>
    public decimal DebitInterest { get; init; }

    /// <summary>Gets the credit interest less the debit interest.</summary>
    public decimal NetInterest { get; init; }
}
