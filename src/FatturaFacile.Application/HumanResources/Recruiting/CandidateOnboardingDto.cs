// <copyright file="CandidateOnboardingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The onboarding started when a candidate is hired.</summary>
public sealed record CandidateOnboardingDto
{
    /// <summary>Gets "started" or "not_available".</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the checklist that was created, or null.</summary>
    public Guid? ChecklistId { get; init; }

    /// <summary>Gets the number of tasks of the checklist.</summary>
    public int TasksCount { get; init; }
}
