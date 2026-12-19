// <copyright file="OffboardingErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>The errors of the offboarding templates.</summary>
public static class OffboardingErrors
{
    /// <summary>The offboarding template does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException TemplateNotFound() => new("hr_offboarding_template_not_found", "Offboarding template not found.", parameters: null);

    /// <summary>The offboarding checklist does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ChecklistNotFound() => new("hr_offboarding_checklist_not_found", "Offboarding checklist not found.", parameters: null);

    /// <summary>The employee has not left, so there is nothing to offboard.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException EmployeeNotLeaving() =>
        new("hr_offboarding_employee_not_leaving", "employee_id", "The employee is not terminated: there is nothing to offboard.");

    /// <summary>An offboarding is open for the employee already.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException AlreadyStarted() =>
        new("hr_offboarding_already_started", "employee_id", "An offboarding is already open for this employee.");

    /// <summary>The task does not belong to an offboarding checklist.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException NotOffboardingTask() =>
        new("hr_offboarding_not_offboarding_task", "id", "The task does not belong to an offboarding checklist.");
}
