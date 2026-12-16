// <copyright file="AssetCustodian.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AssetManagement;

/// <summary>One period of custody of an asset by a member of the company, the Laravel table "eam_asset_custodians".</summary>
public sealed class AssetCustodian : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the asset.</summary>
    public Guid AssetId { get; set; }

    /// <summary>Gets or sets the user the asset is given to.</summary>
    public Guid CustodianUserId { get; set; }

    /// <summary>Gets or sets the user who recorded the custody.</summary>
    public Guid? AssignedByUserId { get; set; }

    /// <summary>Gets or sets the department.</summary>
    public string? Department { get; set; }

    /// <summary>Gets or sets when the custody started.</summary>
    public DateTime AssignedAt { get; set; }

    /// <summary>Gets or sets when the asset is expected back.</summary>
    public DateTime? ExpectedReturnAt { get; set; }

    /// <summary>Gets or sets when the asset was returned.</summary>
    public DateTime? ReturnedAt { get; set; }

    /// <summary>Gets or sets the condition of the asset when the custody started.</summary>
    public string? ConditionOnCheckout { get; set; }

    /// <summary>Gets or sets the condition of the asset when it was returned.</summary>
    public string? ConditionOnReturn { get; set; }

    /// <summary>Gets or sets the status: active or returned.</summary>
    public string Status { get; set; } = "active";

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
