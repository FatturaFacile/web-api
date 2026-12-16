// <copyright file="CashPoolTreeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>The hierarchy of a pool: the holding master account at the root and the participants with their balances and badges.</summary>
public sealed record CashPoolTreeDto
{
    /// <summary>Gets the terms of the pool.</summary>
    public TreePoolDto Pool { get; init; } = new();

    /// <summary>Gets the day of the balances.</summary>
    public DateOnly AsOf { get; init; }

    /// <summary>Gets the root of the tree.</summary>
    public TreeRootDto Root { get; init; } = new();

    /// <summary>Gets the totals.</summary>
    public TreeTotalsDto Totals { get; init; } = new();
}
