// <copyright file="RosterTemplateTimes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ShiftPlanning;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Turns the local start and end of a shift template into the instants of a day.</summary>
public static class RosterTemplateTimes
{
    /// <summary>Gets the start and end of a template on a local day, as UTC instants.</summary>
    /// <param name="jurisdiction">The jurisdiction of the roster.</param>
    /// <param name="template">The template.</param>
    /// <param name="day">The local day.</param>
    /// <returns>The start and the end; an end at or before the start falls on the next day.</returns>
    public static (DateTime Start, DateTime End) InstantsOn(string jurisdiction, RosterShiftTemplate template, DateOnly day)
    {
        ArgumentNullException.ThrowIfNull(template);
        var start = RosterZones.ToUtc(jurisdiction, day, template.StartTime);
        var end = RosterZones.ToUtc(jurisdiction, day, template.EndTime);
        return end <= start ? (start, RosterZones.ToUtc(jurisdiction, day.AddDays(1), template.EndTime)) : (start, end);
    }

    /// <summary>Builds the shift the compliance rules check for a template on a day.</summary>
    /// <param name="jurisdiction">The jurisdiction of the roster.</param>
    /// <param name="template">The template.</param>
    /// <param name="day">The local day.</param>
    /// <param name="employeeId">The employee.</param>
    /// <param name="assignmentId">The stored shift, or null for a candidate.</param>
    /// <returns>The planned shift.</returns>
    public static RosterPlannedShift Plan(string jurisdiction, RosterShiftTemplate template, DateOnly day, Guid employeeId, Guid? assignmentId)
    {
        var (start, end) = InstantsOn(jurisdiction, template, day);
        return new RosterPlannedShift(assignmentId, employeeId, start, end, template.BreakMinutes, template.IsOnCall, template.NightSurchargeApplicable);
    }
}
