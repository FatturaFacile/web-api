// <copyright file="ConsumeMaterialCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>Registers a component consumed from a lot.</summary>
public sealed record ConsumeMaterialCommand : IMesCommand
{
    /// <summary>Gets the phase.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the component.</summary>
    public Optional<Guid?> MfgItemId { get; init; }

    /// <summary>Gets the lot number.</summary>
    public Optional<string?> LotCode { get; init; }

    /// <summary>Gets the quantity.</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the confirmation of an over-consumption.</summary>
    public Optional<bool?> OverConsumptionConfirmed { get; init; }

    /// <inheritdoc/>
    public Optional<string?> IdempotencyKey { get; init; }

    /// <inheritdoc/>
    public Optional<int?> ExpectedVersion { get; init; }

    /// <inheritdoc/>
    public Optional<DateTime?> OccurredAt { get; init; }
}
