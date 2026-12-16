// <copyright file="ActivityPoolDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>An activity pool.</summary>
public sealed record ActivityPoolDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the kind of activity.</summary>
    public string ActivityType { get; init; } = string.Empty;

    /// <summary>Gets the driver.</summary>
    public Guid? DriverId { get; init; }

    /// <summary>Gets the cost.</summary>
    public decimal TotalActivityCost { get; init; }

    /// <summary>Gets the driver volume.</summary>
    public decimal TotalDriverVolume { get; init; }

    /// <summary>Gets the cost per driver unit.</summary>
    public decimal CalculatedRatePerDriverUnit { get; init; }

    /// <summary>Gets the standard cost per driver unit.</summary>
    public decimal StandardRatePerDriverUnit { get; init; }
}
