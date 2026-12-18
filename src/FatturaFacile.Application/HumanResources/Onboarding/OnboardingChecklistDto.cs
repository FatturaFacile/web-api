// <copyright file="OnboardingChecklistDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Onboarding;

/// <summary>The onboarding checklist of an employee with its tasks.</summary>
public sealed record OnboardingChecklistDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the kind: onboarding or offboarding.</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the template the checklist came from.</summary>
    public Guid? OnboardingTemplateId { get; init; }

    /// <summary>Gets the day the due dates count from.</summary>
    public DateOnly? ReferenceDate { get; init; }

    /// <summary>Gets the instant the last task was done.</summary>
    public DateTime? CompletedAt { get; init; }

    /// <summary>Gets the instant the checklist was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the tasks, in order.</summary>
    public IReadOnlyList<OnboardingTaskDto> Tasks { get; init; } = [];
}
