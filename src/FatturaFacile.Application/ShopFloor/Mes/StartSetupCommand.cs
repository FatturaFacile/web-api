// <copyright file="StartSetupCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>Starts the setup of a phase.</summary>
public sealed record StartSetupCommand : IMesCommand
{
    /// <summary>Gets the phase.</summary>
    public Guid Id { get; init; }

    /// <inheritdoc/>
    public Optional<string?> IdempotencyKey { get; init; }

    /// <inheritdoc/>
    public Optional<int?> ExpectedVersion { get; init; }

    /// <inheritdoc/>
    public Optional<DateTime?> OccurredAt { get; init; }
}
