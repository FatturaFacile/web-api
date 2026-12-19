// <copyright file="RosterAssignmentWrite.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ShiftPlanning;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>What to write to a shift of a roster.</summary>
/// <param name="Period">The roster period.</param>
/// <param name="Template">The template.</param>
/// <param name="Date">The local day.</param>
/// <param name="EmployeeId">The employee, or null for an open shift.</param>
/// <param name="RequiredSkillId">The role or skill the shift requires.</param>
/// <param name="Existing">The stored shift to change, or null to create one.</param>
/// <param name="RejectBlocking">Whether a blocking finding refuses the write.</param>
public sealed record RosterAssignmentWrite(
    RosterSchedulePeriod Period,
    RosterShiftTemplate Template,
    DateOnly Date,
    Guid? EmployeeId,
    Guid? RequiredSkillId,
    RosterShiftAssignment? Existing,
    bool RejectBlocking);
