// <copyright file="TakeOverPhaseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>Creates the phase of an operation, or hands it over to another operator.</summary>
public sealed record TakeOverPhaseCommand : IMesCommand
{
    /// <summary>Gets the operation.</summary>
    public Optional<Guid?> ProductionOrderOperationId { get; init; }

    /// <summary>Gets the operator.</summary>
    public Optional<Guid?> OperatorId { get; init; }

    /// <summary>Gets the machine.</summary>
    public Optional<Guid?> MachineId { get; init; }

    /// <inheritdoc/>
    public Optional<string?> IdempotencyKey { get; init; }

    /// <inheritdoc/>
    public Optional<int?> ExpectedVersion { get; init; }

    /// <inheritdoc/>
    public Optional<DateTime?> OccurredAt { get; init; }
}
