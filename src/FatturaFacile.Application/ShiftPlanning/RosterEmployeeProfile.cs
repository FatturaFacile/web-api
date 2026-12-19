// <copyright file="RosterEmployeeProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>What the roster needs to know about an employee on a day: the contract hours, the cost and the skills.</summary>
/// <param name="EmployeeId">The employee.</param>
/// <param name="FullName">The full name.</param>
/// <param name="WeeklyHours">The contractual weekly hours.</param>
/// <param name="HourlyCost">The hourly cost of the company.</param>
/// <param name="SkillIds">The positions and skills of the employee.</param>
/// <param name="RegularNightWork">Whether the contract provides regular night work.</param>
public sealed record RosterEmployeeProfile(
    Guid EmployeeId,
    string FullName,
    decimal WeeklyHours,
    decimal HourlyCost,
    IReadOnlyList<Guid> SkillIds,
    bool RegularNightWork);
