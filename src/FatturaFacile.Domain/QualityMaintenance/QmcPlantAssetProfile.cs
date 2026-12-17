// <copyright file="QmcPlantAssetProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.QualityMaintenance;

/// <summary>The plant profile of a fixed asset; an asset without one has the defaults.</summary>
public sealed class QmcPlantAssetProfile : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the asset.</summary>
    public Guid AssetId { get; set; }

    /// <summary>Gets or sets the criticality.</summary>
    public string Criticality { get; set; } = "medium";

    /// <summary>Gets or sets the operational status.</summary>
    public string OperationalStatus { get; set; } = "operational";

    /// <summary>Gets or sets the position in the plant tree.</summary>
    public string NodeType { get; set; } = "machine";

    /// <summary>Gets or sets the manufacturer.</summary>
    public string? Manufacturer { get; set; }

    /// <summary>Gets or sets the model.</summary>
    public string? Model { get; set; }

    /// <summary>Gets or sets the running hours.</summary>
    public decimal OperatingHours { get; set; }

    /// <summary>Gets or sets the cycle count.</summary>
    public long CycleCount { get; set; }

    /// <summary>Gets or sets the meter code of the running hours.</summary>
    public string HoursMeterCode { get; set; } = "hours";

    /// <summary>Gets or sets the spare parts as JSON.</summary>
    public string? SpareParts { get; set; }

    /// <summary>Gets or sets the technical specifications as JSON.</summary>
    public string? TechnicalSpecs { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
