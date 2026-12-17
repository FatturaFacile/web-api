// <copyright file="ResumePhaseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>Resumes a suspended phase.</summary>
public sealed record ResumePhaseCommand : IMesCommand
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
