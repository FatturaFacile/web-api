// <copyright file="RunSweepCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>Executes, or simulates, the daily sweep of a pool with the accrual of the intercompany interest.</summary>
public sealed record RunSweepCommand : ICommand<SweepResultDto>
{
    /// <summary>Gets the pool.</summary>
    public Guid PoolId { get; init; }

    /// <summary>Gets the day of the sweep; today when it is left out.</summary>
    public Optional<DateOnly?> SweepDate { get; init; }

    /// <summary>Gets a value indicating whether the sweep is only simulated: nothing moves and nothing is written.</summary>
    public Optional<bool?> Simulate { get; init; }
}
