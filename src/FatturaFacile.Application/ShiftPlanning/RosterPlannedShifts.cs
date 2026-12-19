// <copyright file="RosterPlannedShifts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ShiftPlanning;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Builds the shifts the compliance rules check from stored shifts.</summary>
public static class RosterPlannedShifts
{
    /// <summary>Builds the planned shift of a stored shift in the hands of an employee.</summary>
    /// <param name="assignment">The stored shift.</param>
    /// <param name="employeeId">The employee who would work it.</param>
    /// <param name="template">The template of the shift, if it still exists.</param>
    /// <returns>The planned shift.</returns>
    public static RosterPlannedShift Of(RosterShiftAssignment assignment, Guid employeeId, RosterShiftTemplate? template)
    {
        ArgumentNullException.ThrowIfNull(assignment);
        return new RosterPlannedShift(assignment.Id, employeeId, assignment.StartAt, assignment.EndAt, template?.BreakMinutes ?? 0, template?.IsOnCall ?? false, template?.NightSurchargeApplicable ?? true);
    }
}
