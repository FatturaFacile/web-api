// <copyright file="AssetTransfer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AssetManagement;

/// <summary>The move of an asset to another location, custodian, project or cost center, the Laravel table "eam_asset_transfers".</summary>
public sealed class AssetTransfer : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the asset.</summary>
    public Guid AssetId { get; set; }

    /// <summary>Gets or sets the transfer number (TRF-yyyyMMdd-XXXXXX).</summary>
    public string TransferNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the location the asset leaves.</summary>
    public Guid? FromLocationId { get; set; }

    /// <summary>Gets or sets the location the asset goes to.</summary>
    public Guid? ToLocationId { get; set; }

    /// <summary>Gets or sets the custodian the asset leaves.</summary>
    public Guid? FromCustodianId { get; set; }

    /// <summary>Gets or sets the custodian the asset goes to.</summary>
    public Guid? ToCustodianId { get; set; }

    /// <summary>Gets or sets the project the asset leaves.</summary>
    public Guid? FromProjectId { get; set; }

    /// <summary>Gets or sets the project the asset goes to.</summary>
    public Guid? ToProjectId { get; set; }

    /// <summary>Gets or sets the cost center the asset leaves.</summary>
    public Guid? FromCostCenterId { get; set; }

    /// <summary>Gets or sets the cost center the asset goes to.</summary>
    public Guid? ToCostCenterId { get; set; }

    /// <summary>Gets or sets the date of the transfer.</summary>
    public DateOnly TransferDate { get; set; }

    /// <summary>Gets or sets the status: pending or completed.</summary>
    public string Status { get; set; } = "pending";

    /// <summary>Gets or sets the reason.</summary>
    public string? Reason { get; set; }

    /// <summary>Gets or sets a value indicating whether an approval workflow locks the transfer.</summary>
    public bool IsLocked { get; set; }

    /// <summary>Gets or sets when the transfer was completed.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
