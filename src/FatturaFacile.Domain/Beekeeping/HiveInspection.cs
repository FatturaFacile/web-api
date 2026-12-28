// <copyright file="HiveInspection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Beekeeping;

/// <summary>
/// An inspection of a hive with the automated colony alerts it raised ("bee_inspections").
/// </summary>
public sealed class HiveInspection : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the inspected hive.</summary>
    public Guid HiveId { get; set; }

    /// <summary>Gets or sets the apiary the hive stood in.</summary>
    public Guid ApiaryId { get; set; }

    /// <summary>Gets or sets the UTC instant of the inspection.</summary>
    public DateTime InspectedAt { get; set; }

    /// <summary>Gets or sets the user who inspected the hive.</summary>
    public Guid? OperatorId { get; set; }

    /// <summary>Gets or sets the weather note.</summary>
    public string? Weather { get; set; }

    /// <summary>Gets or sets the air temperature in degrees Celsius.</summary>
    public decimal? TemperatureC { get; set; }

    /// <summary>Gets or sets a value indicating whether the queen was seen.</summary>
    public bool QueenSeen { get; set; }

    /// <summary>Gets or sets a value indicating whether eggs were present.</summary>
    public bool EggsPresent { get; set; }

    /// <summary>Gets or sets a value indicating whether larvae were present.</summary>
    public bool LarvaePresent { get; set; }

    /// <summary>Gets or sets a value indicating whether capped brood was present.</summary>
    public bool CappedBroodPresent { get; set; }

    /// <summary>Gets or sets the number of brood frames.</summary>
    public int BroodFrames { get; set; }

    /// <summary>Gets or sets the number of store frames.</summary>
    public int StoreFrames { get; set; }

    /// <summary>Gets or sets the honey supers placed.</summary>
    public int SupersAdded { get; set; }

    /// <summary>Gets or sets the honey supers removed.</summary>
    public int SupersRemoved { get; set; }

    /// <summary>Gets or sets the swarm cells found.</summary>
    public int SwarmCellsFound { get; set; }

    /// <summary>Gets or sets the swarm cells destroyed.</summary>
    public int SwarmCellsDestroyed { get; set; }

    /// <summary>Gets or sets the feeding type ("syrup" or "candy").</summary>
    public string? FeedingType { get; set; }

    /// <summary>Gets or sets the feeding weight in kilograms.</summary>
    public decimal? FeedingKg { get; set; }

    /// <summary>Gets or sets the colony strength score (1 to 5).</summary>
    public int? StrengthScore { get; set; }

    /// <summary>Gets or sets free observations.</summary>
    public string? Observations { get; set; }

    /// <summary>Gets or sets the JSON array of alert codes.</summary>
    public string AlertsJson { get; set; } = "[]";

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
