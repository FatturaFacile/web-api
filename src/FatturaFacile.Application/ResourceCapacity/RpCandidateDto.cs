// <copyright file="RpCandidateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>An employee ranked against the requirements of a role.</summary>
public sealed record RpCandidateDto
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the employee name.</summary>
    public string EmployeeName { get; init; } = string.Empty;

    /// <summary>Gets the department name.</summary>
    public string? DepartmentName { get; init; }

    /// <summary>Gets the score from 0 to 100: 60 % skill proficiency and 40 % availability.</summary>
    public int Score { get; init; }

    /// <summary>Gets a value indicating whether nothing blocks the employee.</summary>
    public bool Eligible { get; init; }

    /// <summary>Gets the requirements that are met.</summary>
    public IReadOnlyList<RpMatchedSkillDto> MatchedSkills { get; init; } = [];

    /// <summary>Gets the reasons why the employee does not fit.</summary>
    public IReadOnlyList<RpBlockerDto> Blockers { get; init; } = [];

    /// <summary>Gets the hours still free over the window.</summary>
    public decimal AvailableHours { get; init; }

    /// <summary>Gets the hours the role needs over the window.</summary>
    public decimal RequestedHours { get; init; }

    /// <summary>Gets the average free hours on a working day.</summary>
    public decimal ResidualHoursPerDay { get; init; }

    /// <summary>Gets the highest weekly load with the role added, in percent.</summary>
    public decimal PeakLoadAfterPercent { get; init; }

    /// <summary>Gets the hourly cost.</summary>
    public decimal HourlyCost { get; init; }
}
