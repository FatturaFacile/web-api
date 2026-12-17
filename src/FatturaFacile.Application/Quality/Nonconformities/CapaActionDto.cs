// <copyright file="CapaActionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>A corrective or preventive action.</summary>
public sealed record CapaActionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the non-conformity.</summary>
    public Guid? NonconformityId { get; init; }

    /// <summary>Gets the number.</summary>
    public string Number { get; init; } = string.Empty;

    /// <summary>Gets the type.</summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the owner.</summary>
    public Guid OwnerId { get; init; }

    /// <summary>Gets the due date.</summary>
    public DateOnly DueDate { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets when it was implemented.</summary>
    public DateTime? CompletedAt { get; init; }

    /// <summary>Gets who implemented it.</summary>
    public Guid? CompletedBy { get; init; }

    /// <summary>Gets the day of the effectiveness check.</summary>
    public DateOnly? EffectivenessCheckDueDate { get; init; }

    /// <summary>Gets when the effectiveness was checked.</summary>
    public DateTime? EffectivenessCheckedAt { get; init; }

    /// <summary>Gets who checked it.</summary>
    public Guid? EffectivenessCheckedBy { get; init; }

    /// <summary>Gets the outcome of the check.</summary>
    public string? EffectivenessResult { get; init; }

    /// <summary>Gets the notes of the check.</summary>
    public string? EffectivenessNotes { get; init; }

    /// <summary>Gets a value indicating whether the due date passed before implementation.</summary>
    public bool IsOverdue { get; init; }

    /// <summary>Gets the root cause analysis.</summary>
    public Guid? RootCauseAnalysisId { get; init; }

    /// <summary>Gets the action this one follows.</summary>
    public Guid? FollowUpOfId { get; init; }

    /// <summary>Gets the implementation notes.</summary>
    public string? ImplementationNotes { get; init; }

    /// <summary>Gets the verification criteria.</summary>
    public string? VerificationCriteria { get; init; }

    /// <summary>Gets the days between implementation and check.</summary>
    public int? VerificationDelayDays { get; init; }

    /// <summary>Gets a value indicating whether the effectiveness check is late.</summary>
    public bool IsVerificationOverdue { get; init; }

    /// <summary>Gets the creation instant.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the last change instant.</summary>
    public DateTime? UpdatedAt { get; init; }
}
