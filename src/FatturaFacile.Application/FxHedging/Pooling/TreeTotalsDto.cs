// <copyright file="TreeTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>The totals of the tree of a pool.</summary>
public sealed record TreeTotalsDto
{
    /// <summary>Gets the sum of the balances of the participants.</summary>
    public decimal ParticipantsBalance { get; init; }

    /// <summary>Gets the balance of the whole pool, the master account included.</summary>
    public decimal PoolBalance { get; init; }

    /// <summary>Gets the number of participants with a rate outside the safe harbour.</summary>
    public int SafeHarbourBreaches { get; init; }
}
