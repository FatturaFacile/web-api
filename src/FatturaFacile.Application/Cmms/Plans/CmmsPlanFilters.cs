// <copyright file="CmmsPlanFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>The filters of the plan list.</summary>
public sealed record CmmsPlanFilters
{
    /// <summary>Gets the asset.</summary>
    public Guid? AssetId { get; init; }

    /// <summary>Gets the trigger.</summary>
    public string? TriggerType { get; init; }

    /// <summary>Gets whether the plan is active.</summary>
    public bool? IsActive { get; init; }

    /// <summary>Gets the text searched in code and name.</summary>
    public string? Search { get; init; }
}
