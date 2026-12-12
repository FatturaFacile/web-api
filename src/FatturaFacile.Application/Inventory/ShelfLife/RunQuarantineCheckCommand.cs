// <copyright file="RunQuarantineCheckCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Runs the expired-lot quarantine sweep for the active tenant by hand (the legacy "ShelfLifeController::runQuarantineCheck"); only a
/// warehouse manager (owner or admin) may.
/// </summary>
public sealed record RunQuarantineCheckCommand : ICommand<QuarantineSweepDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the day to treat as today; today when it is not sent.
    /// </summary>
    public Optional<DateOnly?> AsOfDate { get; init; }
}
