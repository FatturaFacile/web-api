// <copyright file="ResponsibilityCenterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>A responsibility center; amounts are decimal strings.</summary>
public record ResponsibilityCenterDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the parent.</summary>
    public Guid? ParentId { get; init; }

    /// <summary>Gets the company.</summary>
    public Guid? CompanyId { get; init; }

    /// <summary>Gets the linked cost center.</summary>
    public Guid? AnalyticalCostCenterId { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the type.</summary>
    public string CenterType { get; init; } = string.Empty;

    /// <summary>Gets the managing user.</summary>
    public Guid? ManagerUserId { get; init; }

    /// <summary>Gets the manager name.</summary>
    public string? ManagerName { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the invested capital.</summary>
    public string InvestedCapital { get; init; } = string.Empty;

    /// <summary>Gets the pricing rule.</summary>
    public string InternalTransferPricingRule { get; init; } = string.Empty;

    /// <summary>Gets the internal mark-up.</summary>
    public string InternalMarkupPct { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the center is in use.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the first valid day.</summary>
    public DateOnly? ValidFrom { get; init; }

    /// <summary>Gets the last valid day.</summary>
    public DateOnly? ValidTo { get; init; }
}
