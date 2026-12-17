// <copyright file="PrjTask.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>A work package of the WBS of a project (table "prj_tasks").</summary>
public sealed class PrjTask : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the phase.</summary>
    public Guid? PhaseId { get; set; }

    /// <summary>Gets or sets the milestone.</summary>
    public Guid? MilestoneId { get; set; }

    /// <summary>Gets or sets the parent task.</summary>
    public Guid? ParentTaskId { get; set; }

    /// <summary>Gets or sets the number.</summary>
    public string TaskNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the WBS code.</summary>
    public string? WbsCode { get; set; }

    /// <summary>Gets or sets the position.</summary>
    public int SortOrder { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = PrjVocabulary.TaskBacklog;

    /// <summary>Gets or sets the priority.</summary>
    public string Priority { get; set; } = "medium";

    /// <summary>Gets or sets the planned start.</summary>
    public DateOnly PlannedStartDate { get; set; }

    /// <summary>Gets or sets the planned end.</summary>
    public DateOnly PlannedEndDate { get; set; }

    /// <summary>Gets or sets the baseline start.</summary>
    public DateOnly? BaselineStartDate { get; set; }

    /// <summary>Gets or sets the baseline end.</summary>
    public DateOnly? BaselineEndDate { get; set; }

    /// <summary>Gets or sets the actual start.</summary>
    public DateOnly? ActualStartDate { get; set; }

    /// <summary>Gets or sets the actual end.</summary>
    public DateOnly? ActualEndDate { get; set; }

    /// <summary>Gets or sets the estimated hours.</summary>
    public decimal EstimatedHours { get; set; }

    /// <summary>Gets or sets the booked hours.</summary>
    public decimal ActualHours { get; set; }

    /// <summary>Gets or sets the progress from 0 to 100.</summary>
    public decimal ProgressPercentage { get; set; }

    /// <summary>Gets or sets a value indicating whether the task drives its milestone.</summary>
    public bool IsMilestoneDriver { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
