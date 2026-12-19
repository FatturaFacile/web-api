// <copyright file="OffboardingChecklistDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Onboarding;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>The offboarding checklist of an employee with its tasks.</summary>
public sealed record OffboardingChecklistDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the kind, always offboarding.</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the template the checklist came from.</summary>
    public Guid? OnboardingTemplateId { get; init; }

    /// <summary>Gets the day the due dates count from, the termination date.</summary>
    public DateOnly? ReferenceDate { get; init; }

    /// <summary>Gets the instant the last task was done.</summary>
    public DateTime? CompletedAt { get; init; }

    /// <summary>Gets the instant the checklist was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the tasks, in order.</summary>
    public IReadOnlyList<OnboardingTaskDto> Tasks { get; init; } = [];

    /// <summary>Gets the employee who leaves.</summary>
    public OffboardingEmployeeDto? Employee { get; init; }
}
