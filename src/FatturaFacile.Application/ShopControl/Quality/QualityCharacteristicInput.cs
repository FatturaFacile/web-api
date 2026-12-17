// <copyright file="QualityCharacteristicInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopControl.Quality;

/// <summary>A characteristic of a new plan.</summary>
public sealed record QualityCharacteristicInput
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> CharacteristicName { get; init; }

    /// <summary>Gets the target.</summary>
    public Optional<decimal?> TargetValue { get; init; }

    /// <summary>Gets the lower tolerance.</summary>
    public Optional<decimal?> MinTolerance { get; init; }

    /// <summary>Gets the upper tolerance.</summary>
    public Optional<decimal?> MaxTolerance { get; init; }

    /// <summary>Gets the unit, MM by default.</summary>
    public Optional<string?> Uom { get; init; }

    /// <summary>Gets the method.</summary>
    public Optional<string?> InspectionMethod { get; init; }

    /// <summary>Gets a value indicating whether it is critical.</summary>
    public Optional<bool?> IsCritical { get; init; }
}
