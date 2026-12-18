// <copyright file="HrErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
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

    /// <summary>This change is not possible for an employee who is in this status.</summary>
    /// <param name="status">The current status.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException EmployeeDeparted(string status) => new(
        "hr_employee_departed",
        "employment_status",
        $"This change is not possible for an employee who is {status}.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>The employee is already terminated.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException EmployeeAlreadyTerminated() =>
        new("hr_employee_already_terminated", "employment_status", "The employee is already terminated.");

    /// <summary>Only a terminated employee can be rehired.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException EmployeeNotTerminated() =>
        new("hr_employee_not_terminated", "employment_status", "Only a terminated employee can be rehired.");

    /// <summary>The same promotion is already recorded on this date.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException PromotionDuplicate() =>
        new("hr_promotion_duplicate", "effective_date", "The same promotion is already recorded on this date.");

    /// <summary>Another contract already uses this number.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ContractNumberExists() =>
        new("hr_contract_number_exists", "contract_number", "Another contract already uses this number.");

    /// <summary>A replaced or ended contract stays in the history and cannot be changed.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ContractNotActive() =>
        new("hr_contract_not_active", "contract", "A replaced or ended contract stays in the history and cannot be changed.");

    /// <summary>A status period cannot start or end from the current status.</summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The requested status.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException StatusTransition(string from, string to) => new(
        "hr_status_transition",
        "employment_status",
        $"The status cannot change from {from} to {to}.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = from, ["to"] = to });

    /// <summary>A status period cannot end before it starts.</summary>
    /// <param name="field">The request field.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException StatusEndBeforeStart(string field) =>
        new("hr_status_end_before_start", field, "The end of the period cannot precede its start.");

    /// <summary>A new contract must start after the active one.</summary>
    /// <param name="start">The first day of the active contract.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ContractStartNotAfter(DateOnly start) => new(
        "hr_contract_start_not_after",
        "start_date",
        string.Create(CultureInfo.InvariantCulture, $"The new contract must start after the active one ({start:yyyy-MM-dd})."),
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["date"] = start.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) });

    /// <summary>The contract does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ContractNotFound() => new("hr_contract_not_found", "Contract not found.", parameters: null);

    /// <summary>The salary component does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException SalaryComponentNotFound() => new("hr_salary_component_not_found", "Salary component not found.", parameters: null);

    /// <summary>The emergency contact does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException EmergencyContactNotFound() => new("hr_emergency_contact_not_found", "Emergency contact not found.", parameters: null);

    /// <summary>The residence permit does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ResidencePermitNotFound() => new("hr_residence_permit_not_found", "Residence permit not found.", parameters: null);

    /// <summary>The document does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException DocumentNotFound() => new("hr_document_not_found", "Document not found.", parameters: null);

    /// <summary>No residence permit is recorded for an EU, EEA or Swiss citizen.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException PermitNotForEuCitizen() =>
        new("hr_permit_not_for_eu_citizen", "permit_type", "A residence permit is not recorded for an EU/EEA/Swiss citizen.");

    /// <summary>Only contracts, amendments and payslips have versions.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException DocumentNotVersioned() =>
        new("hr_document_not_versioned", "document_type", "Only contracts, amendments and payslips have versions.");

    /// <summary>Only the latest version can be superseded.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException DocumentNotLatest() =>
        new("hr_document_not_latest", "file", "Only the latest version of a document can be superseded.");

    /// <summary>The version history cannot be deleted.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException DocumentHistoryImmutable() =>
        new("hr_document_history_immutable", "document", "The version history of a contract, amendment or payslip cannot be deleted.");

    /// <summary>The stored file is missing.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException DocumentFileMissing() =>
        new("hr_document_file_missing", "file", "The file of the document is not available.");

    /// <summary>The delivered document does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException DeliveryNotFound() => new("hr_delivery_not_found", "Document not found.", parameters: null);

    /// <summary>The payslip batch does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException PayslipBatchNotFound() => new("hr_payslip_batch_not_found", "Payslip batch not found.", parameters: null);

    /// <summary>The change request does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ChangeRequestNotFound() => new("hr_change_request_not_found", "Change request not found.", parameters: null);

    /// <summary>Only a pending request can be reviewed.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ChangeRequestAlreadyReviewed() =>
        new("hr_change_request_reviewed", "status", "The change request was already reviewed.");

    /// <summary>The payroll PDF cannot be used.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException PayslipUnreadable() =>
        new("hr_payslip_unreadable", "file", "The PDF cannot be read or has too many pages.");

    /// <summary>The page was already delivered or does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException PayslipPageNotPending() =>
        new("hr_payslip_page_not_pending", "page", "The page is not waiting to be assigned.");

    /// <summary>The user of a working time request is not a member of the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException TimeUserNotFound() => new("hr_time_user_not_found", "User not found.", parameters: null);

    /// <summary>The clock event does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException TimeEventNotFound() => new("hr_time_event_not_found", "Clock event not found.", parameters: null);

    /// <summary>The caller can reach only the own working time records.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException TimeForbidden() =>
        new("hr_time_forbidden", "Only the own working time records can be reached, unless you manage the working time.");

    /// <summary>The event is not allowed in the current state of the clock.</summary>
    /// <param name="state">The state (Off, Working or OnBreak).</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException TimeInvalidInState(string state) => new(
        "hr_time_invalid_in_state",
        "event_type",
        $"This event is not allowed while the state is {state}.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["state"] = state });

    /// <summary>A deleted or already replaced event cannot be corrected.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException TimeEventVoided() =>
        new("hr_time_event_voided", "id", "A deleted event cannot be corrected.");

    /// <summary>Changing a record of a day needs a reason.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException TimeCorrectionReasonRequired() =>
        new("hr_time_correction_reason_required", "reason", "The day is already recorded: a reason is required to correct it.");

    /// <summary>The month of the record is closed.</summary>
    /// <param name="year">The year.</param>
    /// <param name="month">The month.</param>
    /// <returns>The exception to throw.</returns>
    public static ConflictException TimePeriodClosed(int year, int month) => new(
        "hr_time_period_closed",
        string.Create(CultureInfo.InvariantCulture, $"The month {month:00}/{year} is closed."),
        new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["year"] = year.ToString(CultureInfo.InvariantCulture),
            ["month"] = month.ToString("00", CultureInfo.InvariantCulture),
        });

    /// <summary>The user has no employee record in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException NoOwnEmployee() =>
        new("hr_no_own_employee", "No employee record is linked to your user in this company.");

    /// <summary>The leave type does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException LeaveTypeNotFound() => new("hr_leave_type_not_found", "Leave type not found.", parameters: null);

    /// <summary>The accrual policy does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException LeavePolicyNotFound() => new("hr_leave_policy_not_found", "Accrual policy not found.", parameters: null);

    /// <summary>The leave request does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException LeaveRequestNotFound() => new("hr_leave_request_not_found", "Leave request not found.", parameters: null);

    /// <summary>The leave type code is taken.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException LeaveTypeCodeExists() => new("hr_leave_type_code_exists", "code", "Another leave type already uses this code.");

    /// <summary>The accrual policy code is taken.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException LeavePolicyCodeExists() => new("hr_leave_policy_code_exists", "code", "Another accrual policy already uses this code.");

    /// <summary>The sent leave type is not one of the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException LeaveTypeUnknown() => new("hr_leave_type_unknown", "leave_type_id", "The selected leave type is invalid.");

    /// <summary>The leave type is no longer in use.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException LeaveTypeInactive() => new("hr_leave_type_inactive", "leave_type_id", "This leave type is no longer in use.");

    /// <summary>The validity of a policy ends before it starts.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException LeavePolicyPeriod() => new("hr_leave_policy_period", "valid_to", "The validity cannot end before it starts.");

    /// <summary>Another request covers some of these days.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException LeaveOverlap() => new("hr_leave_overlap", "start_date", "Another leave request already covers some of these days.");

    /// <summary>The balance of the request is missing.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException LeaveBalanceMissing() => new("hr_leave_balance_missing", "leave_type_id", "The leave balance of the request is missing.");

    /// <summary>A workflow decides the request.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException LeaveDecidedByWorkflow() => new("hr_leave_in_workflow", "The leave request is being approved through its workflow: decide it there.");

    /// <summary>The request can no longer be cancelled.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException LeaveNotCancellable() => new("hr_leave_not_cancellable", "Only a pending request or an approved request that has not started yet can be cancelled.");

    /// <summary>The request was already decided or withdrawn.</summary>
    /// <param name="status">The current status.</param>
    /// <returns>The exception to throw.</returns>
    public static ConflictException LeaveNotDecidable(string status) => new(
        "hr_leave_not_decidable",
        $"A {status} leave request cannot be decided.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status });

    /// <summary>More hours are requested than the balance holds.</summary>
    /// <param name="available">The available hours.</param>
    /// <param name="requested">The requested hours.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException LeaveBalanceInsufficient(decimal available, decimal requested) => new(
        "hr_leave_balance_insufficient",
        "total_hours",
        string.Create(CultureInfo.InvariantCulture, $"Insufficient leave balance. Available: {available:0.##}h, requested: {requested:0.##}h."),
        new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["available"] = available.ToString("0.##", CultureInfo.InvariantCulture),
            ["requested"] = requested.ToString("0.##", CultureInfo.InvariantCulture),
        });
}
