// <copyright file="PrjChangeOrder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>A change of scope of a project (table "prj_change_orders").</summary>
public sealed class PrjChangeOrder : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the number, unique in the project.</summary>
    public string OrderNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the description of the scope.</summary>
    public string ScopeDescription { get; set; } = string.Empty;

    /// <summary>Gets or sets the cost impact.</summary>
    public decimal CostImpactAmount { get; set; }

    /// <summary>Gets or sets the revenue impact.</summary>
    public decimal RevenueImpactAmount { get; set; }

    /// <summary>Gets or sets the days the planned end moves.</summary>
    public int ScheduleImpactDays { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets who approved.</summary>
    public Guid? ApprovedBy { get; set; }

    /// <summary>Gets or sets when it was approved.</summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>Gets or sets when it was applied to the project.</summary>
    public DateTime? AppliedAt { get; set; }

    /// <summary>Gets or sets when it was rejected.</summary>
    public DateTime? RejectedAt { get; set; }

    /// <summary>Gets or sets why it was rejected.</summary>
    public string? RejectionReason { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
