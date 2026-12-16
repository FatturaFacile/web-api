// <copyright file="BudgetVersion.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Budgeting;

/// <summary>A budget version of a fiscal year (Laravel "budget_versions"): the budget, a revision, a forecast or a scenario.</summary>
public sealed class BudgetVersion : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name, unique within the fiscal year.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the fiscal year.</summary>
    public int FiscalYear { get; set; }

    /// <summary>Gets or sets the first day of the fiscal year.</summary>
    public DateOnly YearStart { get; set; }

    /// <summary>Gets or sets the kind of version.</summary>
    public string VersionType { get; set; } = BudgetVersionTypes.Budget;

    /// <summary>Gets or sets the kind of scenario.</summary>
    public string? ScenarioKind { get; set; }

    /// <summary>Gets or sets the granularity.</summary>
    public string Granularity { get; set; } = BudgetGranularities.Monthly;

    /// <summary>Gets or sets the number of the revision.</summary>
    public int RevisionNumber { get; set; }

    /// <summary>Gets or sets why the version revises its base.</summary>
    public string? RevisionReason { get; set; }

    /// <summary>Gets or sets the horizon of a rolling forecast.</summary>
    public int? RollingHorizonMonths { get; set; }

    /// <summary>Gets or sets the approval status.</summary>
    public string Status { get; set; } = BudgetVersionStatuses.Draft;

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the version this one was made from.</summary>
    public Guid? BaseVersionId { get; set; }

    /// <summary>Gets or sets the first period re-forecast.</summary>
    public int? ReforecastFromPeriod { get; set; }

    /// <summary>Gets or sets the twelve seasonal weights as a JSON array.</summary>
    public string? SeasonalWeightsJson { get; set; }

    /// <summary>Gets or sets who submitted the version.</summary>
    public Guid? SubmittedBy { get; set; }

    /// <summary>Gets or sets when the version was submitted.</summary>
    public DateTime? SubmittedAt { get; set; }

    /// <summary>Gets or sets who approved the version.</summary>
    public Guid? ApprovedBy { get; set; }

    /// <summary>Gets or sets when the version was approved.</summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>Gets or sets who locked the version.</summary>
    public Guid? LockedBy { get; set; }

    /// <summary>Gets or sets when the version was locked.</summary>
    public DateTime? LockedAt { get; set; }

    /// <summary>Gets or sets the fiscal year while this is its approved or locked budget: unique per company, so two cannot be approved at once.</summary>
    public int? ApprovedBudgetYear { get; set; }

    /// <summary>Gets the version of the stored row.</summary>
    public int LockVersion { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
