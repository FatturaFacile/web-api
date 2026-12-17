// <copyright file="PrjWbsNode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>A node of the multilevel WBS of a project (module 078), independent of the tasks.</summary>
public sealed class PrjWbsNode : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the parent node.</summary>
    public Guid? ParentNodeId { get; set; }

    /// <summary>Gets or sets the dotted code.</summary>
    public string WbsCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the kind of node.</summary>
    public string NodeType { get; set; } = "work_package";

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = "todo";

    /// <summary>Gets or sets the required role.</summary>
    public string? RequiredRole { get; set; }

    /// <summary>Gets or sets the planned hours.</summary>
    public decimal PlannedHours { get; set; }

    /// <summary>Gets or sets the actual hours.</summary>
    public decimal ActualHours { get; set; }

    /// <summary>Gets or sets the planned cost.</summary>
    public decimal PlannedCost { get; set; }

    /// <summary>Gets or sets the actual cost.</summary>
    public decimal ActualCost { get; set; }

    /// <summary>Gets or sets the planned revenue.</summary>
    public decimal PlannedRevenue { get; set; }

    /// <summary>Gets or sets the start.</summary>
    public DateOnly? StartDate { get; set; }

    /// <summary>Gets or sets the end.</summary>
    public DateOnly? EndDate { get; set; }

    /// <summary>Gets or sets the percent complete.</summary>
    public decimal PercentComplete { get; set; }

    /// <summary>Gets or sets the position among the siblings.</summary>
    public int SortOrder { get; set; }

    /// <summary>Gets or sets the earliest start.</summary>
    public DateOnly? EarlyStart { get; set; }

    /// <summary>Gets or sets the earliest finish.</summary>
    public DateOnly? EarlyFinish { get; set; }

    /// <summary>Gets or sets the latest start.</summary>
    public DateOnly? LateStart { get; set; }

    /// <summary>Gets or sets the latest finish.</summary>
    public DateOnly? LateFinish { get; set; }

    /// <summary>Gets or sets the total float.</summary>
    public int? TotalFloatDays { get; set; }

    /// <summary>Gets or sets the free float.</summary>
    public int? FreeFloatDays { get; set; }

    /// <summary>Gets or sets a value indicating whether the node is critical.</summary>
    public bool IsCritical { get; set; }

    /// <summary>Gets or sets the responsible person.</summary>
    public Guid? AssignedUserId { get; set; }

    /// <summary>Gets or sets the cost center code.</summary>
    public string? CostCenterCode { get; set; }

    /// <summary>Gets or sets the notes on the deliverable.</summary>
    public string? DeliverableNotes { get; set; }

    /// <summary>Gets or sets a value indicating whether the node is a billable milestone.</summary>
    public bool IsBillableMilestone { get; set; }

    /// <summary>Gets or sets the billed amount.</summary>
    public decimal BillingAmount { get; set; }

    /// <summary>Gets or sets the billed percentage.</summary>
    public decimal BillingPercent { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
