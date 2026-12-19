// <copyright file="ExitInterviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>The exit interview of an employee who left.</summary>
public sealed record ExitInterviewDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the employee who left.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the offboarding checklist.</summary>
    public Guid? OnboardingChecklistId { get; init; }

    /// <summary>Gets the employee who held the interview.</summary>
    public Guid? InterviewerEmployeeId { get; init; }

    /// <summary>Gets the day the interview was held.</summary>
    public DateOnly ConductedOn { get; init; }

    /// <summary>Gets the reason for leaving.</summary>
    public string ReasonCode { get; init; } = string.Empty;

    /// <summary>Gets whether the employee would recommend the company.</summary>
    public bool? WouldRecommend { get; init; }

    /// <summary>Gets whether the employee may be hired again.</summary>
    public bool? EligibleForRehire { get; init; }

    /// <summary>Gets the satisfaction rating, from 1 to 5.</summary>
    public int? SatisfactionRating { get; init; }

    /// <summary>Gets the feedback.</summary>
    public string? Feedback { get; init; }

    /// <summary>Gets the instant the interview was recorded.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the employee who left.</summary>
    public OffboardingEmployeeDto? Employee { get; init; }
}
