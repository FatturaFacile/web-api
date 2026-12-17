// <copyright file="ProductionQualityCharacteristicDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShopControl.Quality;

/// <summary>A characteristic of an inspection plan.</summary>
public sealed record ProductionQualityCharacteristicDto
{
    /// <summary>Gets the characteristic.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string CharacteristicName { get; init; } = string.Empty;

    /// <summary>Gets the target.</summary>
    public decimal? TargetValue { get; init; }

    /// <summary>Gets the lower tolerance.</summary>
    public decimal? MinTolerance { get; init; }

    /// <summary>Gets the upper tolerance.</summary>
    public decimal? MaxTolerance { get; init; }

    /// <summary>Gets the unit.</summary>
    public string Uom { get; init; } = string.Empty;

    /// <summary>Gets the method.</summary>
    public string? InspectionMethod { get; init; }

    /// <summary>Gets a value indicating whether it is critical.</summary>
    public bool IsCritical { get; init; }
}
