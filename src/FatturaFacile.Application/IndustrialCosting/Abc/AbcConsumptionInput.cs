// <copyright file="AbcConsumptionInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>The driver volume a batch consumed.</summary>
public sealed record AbcConsumptionInput
{
    /// <summary>Gets the pool code.</summary>
    public Optional<string?> PoolCode { get; init; }

    /// <summary>Gets the volume.</summary>
    public Optional<decimal?> DriverVolume { get; init; }
}
