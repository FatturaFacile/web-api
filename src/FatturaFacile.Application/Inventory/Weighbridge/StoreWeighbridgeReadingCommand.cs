// <copyright file="StoreWeighbridgeReadingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// Stores a value a weighbridge device read.
/// </summary>
public sealed record StoreWeighbridgeReadingCommand : ICommand<WeighbridgeReadingDto>, ITransactionalRequest
{
    /// <summary>Gets the device code (required, at most 50 characters).</summary>
    public Optional<string?> DeviceCode { get; init; }

    /// <summary>Gets the weight in kg (required, not negative).</summary>
    public Optional<decimal?> WeightKg { get; init; }

    /// <summary>Gets whether the weight was stable (true when left out).</summary>
    public Optional<bool?> IsStable { get; init; }

    /// <summary>Gets when the weight was read (now when left out).</summary>
    public Optional<DateTime?> ReadAt { get; init; }
}
