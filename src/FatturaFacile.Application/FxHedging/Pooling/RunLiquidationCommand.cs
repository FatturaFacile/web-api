// <copyright file="RunLiquidationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>Liquidates, or simulates, the intercompany interest of a quarter: the credit and debit notes and the ledger entry.</summary>
public sealed record RunLiquidationCommand : ICommand<LiquidationResultDto>
{
    /// <summary>Gets the pool.</summary>
    public Guid PoolId { get; init; }

    /// <summary>Gets the year, 2000 to 2100.</summary>
    public Optional<int?> Year { get; init; }

    /// <summary>Gets the quarter, 1 to 4.</summary>
    public Optional<int?> Quarter { get; init; }

    /// <summary>Gets a value indicating whether the liquidation is only simulated: nothing is written.</summary>
    public Optional<bool?> Simulate { get; init; }

    /// <summary>Gets a value indicating whether a breach of the safe harbour refuses the liquidation; the enforcement of the pool decides when it is left out.</summary>
    public Optional<bool?> BlockOnBreach { get; init; }
}
