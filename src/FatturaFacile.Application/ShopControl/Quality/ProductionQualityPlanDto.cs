// <copyright file="ProductionQualityPlanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShopControl.Quality;

/// <summary>An inspection plan.</summary>
public sealed record ProductionQualityPlanDto
{
    /// <summary>Gets the plan.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string PlanCode { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the inspection type.</summary>
    public string InspectionType { get; init; } = string.Empty;

    /// <summary>Gets the item.</summary>
    public Guid? MfgItemId { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the defects still accepted.</summary>
    public int AcceptanceDefectLimit { get; init; }

    /// <summary>Gets a value indicating whether the plan is in use.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the characteristics.</summary>
    public IReadOnlyList<ProductionQualityCharacteristicDto> Characteristics { get; init; } = [];
}
