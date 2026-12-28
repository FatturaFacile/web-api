// <copyright file="SuperIntake.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Beekeeping;

/// <summary>
/// Honey supers harvested from an apiary and delivered to the extraction room ("bee_super_intakes").
/// </summary>
public sealed class SuperIntake : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the harvested apiary.</summary>
    public Guid ApiaryId { get; set; }

    /// <summary>Gets or sets the extraction batch; <see langword="null"/> until the supers are extracted.</summary>
    public Guid? ExtractionBatchId { get; set; }

    /// <summary>Gets or sets the harvest date.</summary>
    public DateOnly HarvestedOn { get; set; }

    /// <summary>Gets or sets the botanical origin.</summary>
    public string BotanicalOrigin { get; set; } = string.Empty;

    /// <summary>Gets or sets the number of supers.</summary>
    public int SupersCount { get; set; }

    /// <summary>Gets or sets the gross weight in kilograms.</summary>
    public decimal GrossWeightKg { get; set; }

    /// <summary>Gets or sets the net weight in kilograms.</summary>
    public decimal NetWeightKg { get; set; }

    /// <summary>Gets or sets free notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
