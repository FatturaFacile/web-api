// <copyright file="OnboardingTaskDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Onboarding;

/// <summary>A task of an onboarding checklist.</summary>
public sealed record OnboardingTaskDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the checklist.</summary>
    public Guid OnboardingChecklistId { get; init; }

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the code of an offboarding task; null for an onboarding task.</summary>
    public string? Code { get; init; }

    /// <summary>Gets the day the task is due.</summary>
    public DateOnly? DueOn { get; init; }

    /// <summary>Gets the position in the checklist.</summary>
    public int SortOrder { get; init; }

    /// <summary>Gets the instant the task was done.</summary>
    public DateTime? CompletedAt { get; init; }

    /// <summary>Gets who did the task.</summary>
    public Guid? CompletedBy { get; init; }
}
