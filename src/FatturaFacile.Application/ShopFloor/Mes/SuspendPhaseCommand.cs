// <copyright file="SuspendPhaseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>Suspends a phase.</summary>
public sealed record SuspendPhaseCommand : IMesCommand
{
    /// <summary>Gets the phase.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the suspension reason.</summary>
    public Optional<string?> Reason { get; init; }

    /// <inheritdoc/>
    public Optional<string?> IdempotencyKey { get; init; }

    /// <inheritdoc/>
    public Optional<int?> ExpectedVersion { get; init; }

    /// <inheritdoc/>
    public Optional<DateTime?> OccurredAt { get; init; }
}
