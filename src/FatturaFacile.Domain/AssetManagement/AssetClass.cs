// <copyright file="AssetClass.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AssetManagement;

/// <summary>An operational asset class (criticality, default maintenance interval). The Laravel table "eam_asset_classes".</summary>
public sealed class AssetClass : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique per tenant.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the criticality (see <see cref="AssetLookups.Criticalities"/>).</summary>
    public string Criticality { get; set; } = "medium";

    /// <summary>Gets or sets the default interval between two maintenance operations, in days.</summary>
    public int DefaultMaintenanceIntervalDays { get; set; } = 180;

    /// <summary>Gets or sets a value indicating whether the assets of the class need a custodian.</summary>
    public bool RequiresCustodian { get; set; }

    /// <summary>Gets or sets a value indicating whether the assets of the class need calibration.</summary>
    public bool RequiresCalibration { get; set; }

    /// <summary>Gets or sets a value indicating whether the class can be chosen.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the translations of the name, a JSON object keyed by locale.</summary>
    public string? TranslationsJson { get; set; }

    /// <summary>Gets or sets the technical schema of the assets of the class, a JSON object.</summary>
    public string? TechnicalSchemaJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
