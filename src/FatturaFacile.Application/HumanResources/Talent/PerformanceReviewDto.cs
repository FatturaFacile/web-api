// <copyright file="PerformanceReviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>A performance review.</summary>
public sealed record PerformanceReviewDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string ReviewNumber { get; init; } = string.Empty;

    /// <summary>Gets the employee under review.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the reviewing employee.</summary>
    public Guid? ReviewerEmployeeId { get; init; }

    /// <summary>Gets the period.</summary>
    public string ReviewPeriod { get; init; } = string.Empty;

    /// <summary>Gets the type.</summary>
    public string ReviewType { get; init; } = string.Empty;

    /// <summary>Gets the day of the review.</summary>
    public DateOnly ReviewDate { get; init; }

    /// <summary>Gets the overall rating.</summary>
    public decimal OverallRating { get; init; }

    /// <summary>Gets the goals score.</summary>
    public decimal GoalsScore { get; init; }

    /// <summary>Gets the competencies score.</summary>
    public decimal CompetenciesScore { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets or initializes a value indicating whether a promotion is recommended.</summary>
    public bool PromotionRecommended { get; init; }

    /// <summary>Gets the job grade recommended.</summary>
    public Guid? RecommendedJobGradeId { get; init; }

    /// <summary>Gets the recommended salary increase in percent.</summary>
    public decimal RecommendedSalaryIncreasePercent { get; init; }

    /// <summary>Gets the notes on the career path.</summary>
    public string? CareerPathNotes { get; init; }

    /// <summary>Gets the readiness to succeed.</summary>
    public string? SuccessorReadiness { get; init; }

    /// <summary>Gets the goals assessed.</summary>
    public System.Text.Json.JsonElement? Goals { get; init; }

    /// <summary>Gets the competencies assessed.</summary>
    public System.Text.Json.JsonElement? Competencies { get; init; }

    /// <summary>Gets the strengths.</summary>
    public string? Strengths { get; init; }

    /// <summary>Gets the areas of improvement.</summary>
    public string? ImprovementAreas { get; init; }

    /// <summary>Gets or initializes a value indicating whether the review is locked.</summary>
    public bool IsLocked { get; init; }

    /// <summary>Gets the instant the review was completed.</summary>
    public DateTime? CompletedAt { get; init; }
}
