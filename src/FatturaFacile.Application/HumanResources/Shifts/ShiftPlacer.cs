// <copyright file="ShiftPlacer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using HrEmployeeRecord = FatturaFacile.Domain.HumanResources.Employee;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Fills a shift with the values of its type: the planned instants, the break and the working minutes.</summary>
public static class ShiftPlacer
{
    /// <summary>Places a shift as a draft; a published shift that is moved goes back to draft and leaves the publication.</summary>
    /// <param name="shift">The shift to fill (new or existing).</param>
    /// <param name="employee">The employee.</param>
    /// <param name="type">The shift type.</param>
    /// <param name="workDate">The local day.</param>
    /// <param name="source">The source (see <see cref="ShiftSources"/>).</param>
    /// <param name="note">The note.</param>
    /// <returns>The same shift.</returns>
    public static Shift Fill(Shift shift, HrEmployeeRecord employee, ShiftType type, DateOnly workDate, string source, string? note)
    {
        ArgumentNullException.ThrowIfNull(shift);
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(type);
        var instants = ShiftTimes.InstantsOn(type, workDate);
        shift.EmployeeId = employee.Id;
        shift.DepartmentId = employee.DepartmentId;
        shift.ShiftTypeId = type.Id;
        shift.WorkDate = workDate;
        shift.StartsAt = instants?.Start;
        shift.EndsAt = instants?.End;
        shift.BreakMinutes = type.BreakMinutes;
        shift.PlannedMinutes = ShiftTimes.PlannedMinutes(type, instants);
        shift.Status = ShiftStatuses.Draft;
        shift.Source = source;
        shift.Note = note;
        shift.ShiftPublicationId = null;
        return shift;
    }
}
