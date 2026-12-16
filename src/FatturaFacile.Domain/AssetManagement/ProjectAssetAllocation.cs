// <copyright file="ProjectAssetAllocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AssetManagement;

/// <summary>The allocation of an asset to a project with its utilization rates, the Laravel table "eam_project_asset_allocations".</summary>
public sealed class ProjectAssetAllocation : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the asset.</summary>
    public Guid AssetId { get; set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the first day of the allocation.</summary>
    public DateOnly AllocatedFrom { get; set; }

    /// <summary>Gets or sets the last day of the allocation.</summary>
    public DateOnly? AllocatedTo { get; set; }

    /// <summary>Gets or sets the hourly rate.</summary>
    public decimal HourlyRate { get; set; }

    /// <summary>Gets or sets the daily rate.</summary>
    public decimal DailyRate { get; set; }

    /// <summary>Gets or sets the hours the project used the asset.</summary>
    public decimal UtilizedHours { get; set; }

    /// <summary>Gets or sets the days the project used the asset.</summary>
    public decimal UtilizedDays { get; set; }

    /// <summary>Gets or sets the cost attributed to the project (hours times the hourly rate plus days times the daily rate).</summary>
    public decimal AttributedCost { get; set; }

    /// <summary>Gets or sets the status: active or released.</summary>
    public string Status { get; set; } = "active";

    /// <summary>Gets or sets the user who recorded the allocation.</summary>
    public Guid? AllocatedByUserId { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets when the allocation was released.</summary>
    public DateTime? ReleasedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
