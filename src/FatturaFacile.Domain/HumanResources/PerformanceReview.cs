// <copyright file="PerformanceReview.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>The review of the performance of an employee over a period.</summary>
public sealed class PerformanceReview : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee under review.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the reviewing employee, normally the manager.</summary>
    public Guid? ReviewerEmployeeId { get; set; }

    /// <summary>Gets or sets the number of the review, unique within the tenant.</summary>
    public string ReviewNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the period under review ("2027", "2027-H1").</summary>
    public string ReviewPeriod { get; set; } = string.Empty;

    /// <summary>Gets or sets the type (see <see cref="PerformanceReviewTypes"/>).</summary>
    public string ReviewType { get; set; } = PerformanceReviewTypes.Annual;

    /// <summary>Gets or sets the day the review was written.</summary>
    public DateOnly ReviewDate { get; set; }

    /// <summary>Gets or sets the overall rating (1 to 5), 60% goals and 40% competencies.</summary>
    public decimal OverallRating { get; set; }

    /// <summary>Gets or sets the goals score (1 to 5).</summary>
    public decimal GoalsScore { get; set; }

    /// <summary>Gets or sets the competencies score (1 to 5).</summary>
    public decimal CompetenciesScore { get; set; }

    /// <summary>Gets or sets the status (see <see cref="PerformanceReviewStatuses"/>).</summary>
    public string Status { get; set; } = PerformanceReviewStatuses.Submitted;

    /// <summary>Gets or sets a value indicating whether a promotion is recommended.</summary>
    public bool PromotionRecommended { get; set; }

    /// <summary>Gets or sets the job grade the employee is recommended for.</summary>
    public Guid? RecommendedJobGradeId { get; set; }

    /// <summary>Gets or sets the recommended salary increase, in percent.</summary>
    public decimal RecommendedSalaryIncreasePercent { get; set; }

    /// <summary>Gets or sets the notes on the career path.</summary>
    public string? CareerPathNotes { get; set; }

    /// <summary>Gets or sets how ready the employee is to succeed (see <see cref="SuccessorReadiness"/>).</summary>
    public string? SuccessorReadiness { get; set; }

    /// <summary>Gets or sets the goals assessed, as JSON.</summary>
    public string? Goals { get; set; }

    /// <summary>Gets or sets the competencies assessed, as JSON.</summary>
    public string? Competencies { get; set; }

    /// <summary>Gets or sets the strengths.</summary>
    public string? Strengths { get; set; }

    /// <summary>Gets or sets the areas of improvement.</summary>
    public string? ImprovementAreas { get; set; }

    /// <summary>Gets or sets a value indicating whether the review is locked by an approval.</summary>
    public bool IsLocked { get; set; }

    /// <summary>Gets or sets the instant the review was completed.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
