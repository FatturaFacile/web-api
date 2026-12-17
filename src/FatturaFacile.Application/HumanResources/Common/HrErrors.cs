// <copyright file="HrErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.HumanResources.Common;

/// <summary>The errors of the human resources module.</summary>
public static class HrErrors
{
    /// <summary>The employee does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException EmployeeNotFound() => new("hr_employee_not_found", "Employee not found.", parameters: null);

    /// <summary>The department does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException DepartmentNotFound() => new("hr_department_not_found", "Department not found.", parameters: null);

    /// <summary>The position does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException PositionNotFound() => new("hr_position_not_found", "Position not found.", parameters: null);

    /// <summary>The employee number is taken.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException EmployeeNumberExists() =>
        new("hr_employee_number_exists", "employee_number", "Another employee already uses this number.");

    /// <summary>The user already has a personnel record.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException UserAlreadyLinked() =>
        new("hr_user_already_linked", "user_id", "The user is already linked to another employee.");

    /// <summary>The probation period cannot be confirmed in this status.</summary>
    /// <param name="status">The current employment status.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ProbationNotCompletable(string status) => new(
        "hr_probation_not_completable",
        "employment_status",
        $"The probation period cannot be confirmed for an employee who is {status}.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>The department code is taken.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException DepartmentCodeExists() =>
        new("hr_department_code_exists", "code", "Another department already uses this code.");

    /// <summary>A department cannot depend on itself or on a department below it.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException DepartmentCycle() =>
        new("hr_department_cycle", "parent_id", "A department cannot depend on one of its own sub-departments.");

    /// <summary>The position code is taken.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException PositionCodeExists() =>
        new("hr_position_code_exists", "code", "Another position already uses this code.");

    /// <summary>A position cannot report to itself.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException PositionSelfReporting() =>
        new("hr_position_self_reporting", "reports_to_position_id", "A position cannot report to itself.");
}
