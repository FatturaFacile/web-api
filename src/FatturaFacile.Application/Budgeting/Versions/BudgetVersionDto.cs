// <copyright file="BudgetVersionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Versions;

/// <summary>A budget version with the stamps of its approval.</summary>
public sealed record BudgetVersionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the fiscal year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the first day of the fiscal year.</summary>
    public DateOnly YearStart { get; init; }

    /// <summary>Gets the kind.</summary>
    public string VersionType { get; init; } = string.Empty;

    /// <summary>Gets the kind of scenario.</summary>
    public string? ScenarioKind { get; init; }

    /// <summary>Gets the granularity.</summary>
    public string Granularity { get; init; } = string.Empty;

    /// <summary>Gets the revision number.</summary>
    public int RevisionNumber { get; init; }

    /// <summary>Gets why the version was revised.</summary>
    public string? RevisionReason { get; init; }

    /// <summary>Gets the horizon of a rolling forecast.</summary>
    public int? RollingHorizonMonths { get; init; }

    /// <summary>Gets a value indicating whether the version is an original or revised budget.</summary>
    public bool IsFormal { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the base version.</summary>
    public Guid? BaseVersionId { get; init; }

    /// <summary>Gets the first period re-forecast.</summary>
    public int? ReforecastFromPeriod { get; init; }

    /// <summary>Gets the seasonal weights.</summary>
    public IReadOnlyList<decimal>? SeasonalWeights { get; init; }

    /// <summary>Gets who submitted.</summary>
    public Guid? SubmittedBy { get; init; }

    /// <summary>Gets when submitted.</summary>
    public DateTime? SubmittedAt { get; init; }

    /// <summary>Gets who approved.</summary>
    public Guid? ApprovedBy { get; init; }

    /// <summary>Gets when approved.</summary>
    public DateTime? ApprovedAt { get; init; }

    /// <summary>Gets who locked.</summary>
    public Guid? LockedBy { get; init; }

    /// <summary>Gets when locked.</summary>
    public DateTime? LockedAt { get; init; }

    /// <summary>Gets the number of lines.</summary>
    public int LinesCount { get; init; }

    /// <summary>Gets the number of drivers.</summary>
    public int DriversCount { get; init; }

    /// <summary>Gets the sum of the lines.</summary>
    public string TotalAmount { get; init; } = "0.00";

    /// <summary>Gets the approval trail, when asked.</summary>
    public IReadOnlyList<BudgetApprovalDto>? Approvals { get; init; }

    /// <summary>Gets the creation instant.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the last change.</summary>
    public DateTime? UpdatedAt { get; init; }
}
