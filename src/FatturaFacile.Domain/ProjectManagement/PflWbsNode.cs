// <copyright file="PflWbsNode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>A node of the work breakdown structure of a portfolio project.</summary>
public sealed class PflWbsNode : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the parent node.</summary>
    public Guid? ParentNodeId { get; set; }

    /// <summary>Gets or sets the hierarchical code.</summary>
    public string WbsCode { get; set; } = "1";

    /// <summary>Gets or sets the position among the siblings.</summary>
    public int SortOrder { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the required role.</summary>
    public string? AssignedRole { get; set; }

    /// <summary>Gets or sets the assigned user.</summary>
    public Guid? AssigneeId { get; set; }

    /// <summary>Gets or sets the kind of node.</summary>
    public string NodeType { get; set; } = PflVocabulary.WorkPackage;

    /// <summary>Gets or sets the duration in days.</summary>
    public int DurationDays { get; set; }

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

    /// <summary>Gets or sets the progress, 0 to 100.</summary>
    public decimal PercentComplete { get; set; }

    /// <summary>Gets or sets the board column.</summary>
    public string KanbanStatus { get; set; } = PflVocabulary.Todo;

    /// <summary>Gets or sets the earliest start, in days from the project start.</summary>
    public int EarlyStart { get; set; }

    /// <summary>Gets or sets the earliest finish, in days.</summary>
    public int EarlyFinish { get; set; }

    /// <summary>Gets or sets the latest start, in days.</summary>
    public int LateStart { get; set; }

    /// <summary>Gets or sets the latest finish, in days.</summary>
    public int LateFinish { get; set; }

    /// <summary>Gets or sets the total float.</summary>
    public int TotalFloatDays { get; set; }

    /// <summary>Gets or sets the free float.</summary>
    public int FreeFloatDays { get; set; }

    /// <summary>Gets or sets a value indicating whether the node is on the critical path.</summary>
    public bool IsCritical { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
