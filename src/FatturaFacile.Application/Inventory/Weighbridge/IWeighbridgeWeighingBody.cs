// <copyright file="IWeighbridgeWeighingBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Weighbridge;

/// <summary>
/// The weight of a weighing: typed, taken from a device reading, or (second pass) the tare stored on the vehicle card.
/// </summary>
public interface IWeighbridgeWeighingBody
{
    /// <summary>Gets the weight in kg (greater than zero).</summary>
    public Optional<decimal?> WeightKg { get; }

    /// <summary>Gets the device reading the weight comes from.</summary>
    public Optional<Guid?> ReadingId { get; }
}
