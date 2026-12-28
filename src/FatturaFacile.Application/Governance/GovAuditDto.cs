// <copyright file="GovAuditDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>An internal audit with its team, dates and number of findings.</summary>
public sealed record GovAuditDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the plan.</summary>
    public Guid? AuditPlanId { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the kind of audit.</summary>
    public string AuditType { get; init; } = string.Empty;

    /// <summary>Gets the scope.</summary>
    public string Scope { get; init; } = string.Empty;

    /// <summary>Gets the objectives.</summary>
    public string? Objectives { get; init; }

    /// <summary>Gets the lead auditor.</summary>
    public Guid LeadAuditorId { get; init; }

    /// <summary>Gets the lead auditor by name.</summary>
    public GovPersonDto? LeadAuditor { get; init; }

    /// <summary>Gets the other members of the team.</summary>
    public IReadOnlyList<Guid> TeamMemberIds { get; init; } = [];

    /// <summary>Gets the planned start.</summary>
    public DateOnly PlannedStart { get; init; }

    /// <summary>Gets the planned end.</summary>
    public DateOnly PlannedEnd { get; init; }

    /// <summary>Gets the actual start.</summary>
    public DateOnly? ActualStart { get; init; }

    /// <summary>Gets the actual end.</summary>
    public DateOnly? ActualEnd { get; init; }

    /// <summary>Gets the state.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the conclusion.</summary>
    public string? Conclusion { get; init; }

    /// <summary>Gets a value indicating whether the planned start has passed without a start.</summary>
    public bool IsLateToStart { get; init; }

    /// <summary>Gets the number of findings.</summary>
    public int? FindingsCount { get; init; }

    /// <summary>Gets when it was planned.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when it last changed.</summary>
    public DateTime? UpdatedAt { get; init; }
}
