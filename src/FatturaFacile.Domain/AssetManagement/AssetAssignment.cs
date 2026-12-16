// <copyright file="AssetAssignment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AssetManagement;

/// <summary>The assignment of an asset to an employee, department, project or site, the Laravel table "eam_asset_assignments".</summary>
public sealed class AssetAssignment : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the owning company.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the asset.</summary>
    public Guid AssetId { get; set; }

    /// <summary>Gets or sets the assignment number (ASN-yyyyMMdd-XXXXXX).</summary>
    public string AssignmentNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the kind of assignee: employee, department, project, site or vehicle_operator.</summary>
    public string AssigneeType { get; set; } = "employee";

    /// <summary>Gets or sets the assignee.</summary>
    public Guid? AssigneeId { get; set; }

    /// <summary>Gets or sets the name of the assignee.</summary>
    public string AssigneeName { get; set; } = string.Empty;

    /// <summary>Gets or sets the department.</summary>
    public Guid? DepartmentId { get; set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid? ProjectId { get; set; }

    /// <summary>Gets or sets the location.</summary>
    public Guid? LocationId { get; set; }

    /// <summary>Gets or sets the date the assignment started.</summary>
    public DateOnly AssignedAt { get; set; }

    /// <summary>Gets or sets the date the asset is expected back.</summary>
    public DateOnly? ExpectedReturnAt { get; set; }

    /// <summary>Gets or sets the date the asset came back.</summary>
    public DateOnly? ReturnedAt { get; set; }

    /// <summary>Gets or sets the condition of the asset when it was assigned.</summary>
    public string? ConditionOnAssignment { get; set; }

    /// <summary>Gets or sets the condition of the asset when it came back.</summary>
    public string? ConditionOnReturn { get; set; }

    /// <summary>Gets or sets the status: active or returned.</summary>
    public string Status { get; set; } = "active";

    /// <summary>Gets or sets the user who recorded the assignment.</summary>
    public Guid? AssignedBy { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets the free metadata, a JSON object.</summary>
    public string? MetadataJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
