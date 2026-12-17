// <copyright file="DeclareProductionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>Declares good and scrapped pieces.</summary>
public sealed record DeclareProductionCommand : IMesCommand
{
    /// <summary>Gets the phase.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the good pieces.</summary>
    public Optional<decimal?> GoodQuantity { get; init; }

    /// <summary>Gets the scrapped pieces.</summary>
    public Optional<decimal?> ScrapQuantity { get; init; }

    /// <summary>Gets the defect reason.</summary>
    public Optional<string?> DefectReason { get; init; }

    /// <summary>Gets the note.</summary>
    public Optional<string?> Note { get; init; }

    /// <inheritdoc/>
    public Optional<string?> IdempotencyKey { get; init; }

    /// <inheritdoc/>
    public Optional<int?> ExpectedVersion { get; init; }

    /// <inheritdoc/>
    public Optional<DateTime?> OccurredAt { get; init; }
}
