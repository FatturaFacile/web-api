// <copyright file="QmcPlanFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.MaintenancePlans;

/// <summary>The filters of the maintenance plans.</summary>
public sealed record QmcPlanFilters
{
    /// <summary>Gets the asset.</summary>
    public Guid? AssetId { get; init; }

    /// <summary>Gets the activity.</summary>
    public bool? IsActive { get; init; }

    /// <summary>Gets the strategy.</summary>
    public string? Strategy { get; init; }

    /// <summary>Gets a value indicating whether only due plans are listed.</summary>
    public bool Due { get; init; }

    /// <summary>Gets the text searched.</summary>
    public string? Search { get; init; }
}
