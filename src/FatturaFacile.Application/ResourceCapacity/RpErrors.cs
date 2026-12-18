// <copyright file="RpErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The errors of the resource planning.</summary>
public static class RpErrors
{
    /// <summary>The skill does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException SkillNotFound() => new("rp_skill_not_found", "The skill does not exist.", parameters: null);

    /// <summary>The skill profile does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ProfileNotFound() => new("rp_skill_profile_not_found", "The skill profile does not exist.", parameters: null);

    /// <summary>The local holiday does not exist, or is a generic one a tenant cannot remove.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException LocalHolidayNotFound() => new("rp_local_holiday_not_found", "The holiday does not exist.", parameters: null);

    /// <summary>The allocation does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException AllocationNotFound() => new("rp_allocation_not_found", "The allocation does not exist.", parameters: null);

    /// <summary>The employee has no active contract on the day.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException EmployeeNotPlannable(Guid employeeId) =>
        Rule("rp_employee_not_found", "The employee has no active contract.", ("employee_id", employeeId));

    /// <summary>The dates of a booking do not make a period.</summary>
    /// <param name="startDate">The first day, when known.</param>
    /// <param name="endDate">The last day, when known.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException InvalidPeriod(DateOnly? startDate, DateOnly? endDate) =>
        Rule("rp_invalid_period", "The period is not valid.", ("start_date", startDate?.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)), ("end_date", endDate?.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)));

    /// <summary>The period has no day the employee works.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException NoWorkingDays(Guid employeeId) =>
        Rule("rp_no_working_days", "The period has no working day for the employee.", ("employee_id", employeeId));

    /// <summary>The booking would overload the employee.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="peakLoadPercent">The highest weekly load.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException Overload(Guid employeeId, decimal peakLoadPercent) =>
        Rule("rp_overload", "The booking would overload the employee.", ("employee_id", employeeId), ("peak_load_percent", peakLoadPercent));

    /// <summary>A committed booking needs a project.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException HardBookingNeedsProject() =>
        Rule("rp_hard_booking_requires_project", "A committed booking needs a project.");

    /// <summary>A tentative booking needs a project or an opportunity.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException SoftBookingNeedsReference() =>
        Rule("rp_soft_booking_requires_reference", "A tentative booking needs a project or an open opportunity.");

    /// <summary>The project does not accept allocations.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="status">The status of the project, null when it does not exist.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException ProjectNotAllocatable(Guid projectId, string? status) =>
        Rule("rp_project_not_allocatable", "The project does not exist or no longer accepts allocations.", ("project_id", projectId), ("status", status));

    /// <summary>The work breakdown node is not a node of the project.</summary>
    /// <param name="wbsNodeId">The node.</param>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException WbsNodeNotInProject(Guid wbsNodeId) =>
        Rule("rp_wbs_node_not_in_project", "The WBS node does not belong to the project.", ("wbs_node_id", wbsNodeId));

    /// <summary>The allocation is already committed.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException AlreadyHardCommitted() =>
        Rule("rp_already_hard_committed", "The allocation is already committed.");

    private static BusinessRuleViolationException Rule(string code, string message, params (string Name, object? Value)[] parameters) =>
        new(code, message, parameters.ToDictionary(p => p.Name, p => p.Value, StringComparer.Ordinal));
}
