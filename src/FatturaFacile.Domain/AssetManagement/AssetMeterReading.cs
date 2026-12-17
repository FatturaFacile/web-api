// <copyright file="AssetMeterReading.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AssetManagement;

/// <summary>A cumulative meter reading of an asset (hours, kilometres, cycles), the Laravel table "eam_asset_meter_readings".</summary>
public sealed class AssetMeterReading : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the asset.</summary>
    public Guid AssetId { get; set; }

    /// <summary>Gets or sets the code of the meter (lowercase letters, digits and underscores).</summary>
    public string MeterCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the cumulative reading.</summary>
    public decimal ReadingValue { get; set; }

    /// <summary>Gets or sets when the meter was read.</summary>
    public DateTime ReadAt { get; set; }

    /// <summary>Gets or sets where the reading comes from (manual).</summary>
    public string Source { get; set; } = "manual";

    /// <summary>Gets or sets the user who recorded the reading.</summary>
    public Guid? RecordedByUserId { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets the increase over the previous reading.</summary>
    public decimal Delta { get; set; }

    /// <summary>Gets or sets the reference of the sender, which makes a retried message change nothing.</summary>
    public string? ExternalReference { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
