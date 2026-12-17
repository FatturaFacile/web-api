// <copyright file="InspectionResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShopControl.Quality;

/// <summary>A measured characteristic.</summary>
public sealed record InspectionResultDto
{
    /// <summary>Gets the characteristic.</summary>
    public Guid CharacteristicId { get; init; }

    /// <summary>Gets the name.</summary>
    public string CharacteristicName { get; init; } = string.Empty;

    /// <summary>Gets the measured value.</summary>
    public decimal MeasuredValue { get; init; }

    /// <summary>Gets the lower tolerance.</summary>
    public decimal? MinTolerance { get; init; }

    /// <summary>Gets the upper tolerance.</summary>
    public decimal? MaxTolerance { get; init; }

    /// <summary>Gets a value indicating whether it is critical.</summary>
    public bool IsCritical { get; init; }

    /// <summary>Gets a value indicating whether it is within tolerance.</summary>
    public bool IsConforming { get; init; }
}
