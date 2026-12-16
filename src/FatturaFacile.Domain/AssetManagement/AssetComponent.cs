// <copyright file="AssetComponent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AssetManagement;

/// <summary>A part of an asset that is tracked on its own (a motor, a screen, a licence), the Laravel table "eam_asset_components".</summary>
public sealed class AssetComponent : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the asset the component belongs to.</summary>
    public Guid ParentAssetId { get; set; }

    /// <summary>Gets or sets the asset record of the component, when it is an asset itself.</summary>
    public Guid? ComponentAssetId { get; set; }

    /// <summary>Gets or sets the component code (CMP-XXXXXX when none is sent).</summary>
    public string ComponentCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the serial number.</summary>
    public string? SerialNumber { get; set; }

    /// <summary>Gets or sets the share of the cost of the parent that is allocated to the component.</summary>
    public decimal CostAllocation { get; set; }

    /// <summary>Gets or sets the useful life in months.</summary>
    public int UsefulLifeMonths { get; set; }

    /// <summary>Gets or sets the physical condition.</summary>
    public string Condition { get; set; } = "new";

    /// <summary>Gets or sets the status: active, replaced, detached or failed.</summary>
    public string Status { get; set; } = "active";

    /// <summary>Gets or sets the installation date.</summary>
    public DateOnly? InstalledDate { get; set; }

    /// <summary>Gets or sets the free metadata, a JSON object.</summary>
    public string? MetadataJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
