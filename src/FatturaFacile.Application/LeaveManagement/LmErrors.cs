// <copyright file="LmErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>The errors of the leave management module.</summary>
public static class LmErrors
{
    /// <summary>The caller may not manage the leave configuration.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException Forbidden() =>
        new("lm_forbidden", "You are not allowed to do this in leave management.");

    /// <summary>The approval chain does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ChainNotFound() => new("lm_chain_not_found", "Approval chain not found.", parameters: null);

    /// <summary>The steps of the approval chain are not usable.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ChainInvalid() => new(
        "lm_approval_chain_invalid",
        "steps",
        "An approval chain has one to three steps; a role step names a role and a user step names a member of the company.");

    /// <summary>Another active chain covers the leave type and country.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException ChainExists() =>
        new("lm_approval_chain_exists", "An active approval chain already exists for this leave type and country.");

    /// <summary>The delegation does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException DelegationNotFound() => new("lm_delegation_not_found", "Approval delegation not found.", parameters: null);

    /// <summary>The delegation is not usable.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException DelegationInvalid() => new(
        "lm_delegation_invalid",
        "delegate_user_id",
        "A delegation needs two different members of the company and a period that does not end before it starts.");

    /// <summary>The period of a calendar ends before it starts or is longer than a year.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException PeriodInvalid() => new(
        "lm_period_invalid",
        "to",
        "The to field must be a date after or equal to from and at most 366 days later.");

    /// <summary>The employee of an evaluation was not named.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException EmployeeIdRequired() =>
        new("lm_employee_id_required", "employee_id", "The employee id field is required.");

    /// <summary>The holiday calendar does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException CalendarNotFound() => new("lm_calendar_not_found", "Holiday calendar not found.", parameters: null);

    /// <summary>Another holiday calendar has the code for the year.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException CalendarExists() =>
        new("lm_calendar_exists", "A holiday calendar with this code already exists for the year.");

    /// <summary>The entitlement policy does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException PolicyNotFound() => new("lm_policy_not_found", "Leave entitlement policy not found.", parameters: null);

    /// <summary>Another entitlement policy has the code.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException PolicyExists() =>
        new("lm_policy_exists", "A leave entitlement policy with this code already exists.");

    /// <summary>The country has no holiday catalog.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException UnsupportedCountry() =>
        new("lm_unsupported_country", "country", "The selected country is invalid.");

    /// <summary>The canton is not one of the 26 Swiss cantons.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException InvalidCanton() =>
        new("lm_invalid_canton", "canton_or_province_code", "The selected canton or province code is invalid.");

    /// <summary>The day of the patron saint does not exist in the year.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException InvalidPatronSaintDate() =>
        new("lm_invalid_patron_saint_date", "municipality_patron_saint_date", "The municipality patron saint date is not a day of the year.");

    /// <summary>The employee does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException EmployeeNotFound() => new("lm_employee_not_found", "Employee not found.", parameters: null);

    /// <summary>The leave request does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException RequestNotFound() => new("lm_request_not_found", "Leave request not found.", parameters: null);

    /// <summary>The department does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException DepartmentNotFound() => new("lm_department_not_found", "Department not found.", parameters: null);

    /// <summary>The employee already has a leave request on some of the days.</summary>
    /// <param name="start">The first day of the request.</param>
    /// <param name="end">The last day of the request.</param>
    /// <returns>The exception to throw.</returns>
    public static ConflictException Overlap(string start, string end) => new(
        "lm_overlapping_request",
        $"The employee already has an absence between {start} and {end}.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["start_date"] = start, ["end_date"] = end });

    /// <summary>The request would bring the department below its hard minimum staffing.</summary>
    /// <param name="date">The first day below the minimum.</param>
    /// <param name="present">The people present that day.</param>
    /// <param name="required">The people who must be present.</param>
    /// <returns>The exception to throw.</returns>
    public static ConflictException StaffingBreached(string date, int present, int required) => new(
        "lm_staffing_threshold_breached",
        string.Create(CultureInfo.InvariantCulture, $"The department would have {present} people present on {date}; the minimum is {required}."),
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["date"] = date, ["present"] = present, ["required"] = required });

    /// <summary>The balance does not cover the request.</summary>
    /// <param name="available">The balance available.</param>
    /// <param name="requested">The amount requested.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException InsufficientBalance(string available, string requested) => new(
        "lm_insufficient_balance",
        "requested_days",
        $"The balance available is {available}; {requested} were requested.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["available"] = available, ["requested"] = requested });

    /// <summary>The Legge 104 permits of the month would exceed the limit.</summary>
    /// <param name="used">The hours already used.</param>
    /// <param name="requested">The hours requested.</param>
    /// <param name="limit">The hours allowed.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException Legge104LimitExceeded(string used, string requested, string limit) => new(
        "lm_legge_104_limit_exceeded",
        "requested_hours",
        $"Legge 104 permits of the month are limited to {limit} hours: {used} used, {requested} requested.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["used"] = used, ["requested"] = requested, ["limit"] = limit });

    /// <summary>An Italian sick absence needs the INPS protocol of the certificate.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException InpsPucRequired() => new(
        "lm_inps_puc_required",
        "inps_medical_certificate_protocol_number",
        "The INPS protocol (PUC) of the medical certificate is required for an Italian sick absence.");

    /// <summary>The request is not in a status the action applies to.</summary>
    /// <param name="status">The status of the request.</param>
    /// <param name="action">The action.</param>
    /// <returns>The exception to throw.</returns>
    public static ConflictException InvalidStateTransition(string status, string action) => new(
        "lm_invalid_state_transition",
        $"The {action} action does not apply to a {status} leave request.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = status, ["action"] = action });

    /// <summary>A workflow decides the request, so it cannot be decided here.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException LockedByWorkflow() =>
        new("lm_locked_by_workflow", "A workflow decides this leave request.");

    /// <summary>The caller is neither the approver of the open step nor a substitute.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException NotCurrentApprover() =>
        new("lm_not_current_approver", "You are not the approver of the open step of this request.");

    /// <summary>Nobody decides the own request.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException OwnRequestApproval() =>
        new("lm_own_request_approval", "You cannot decide your own leave request.");

    /// <summary>The request has no approval step waiting.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException NoOpenApprovalStep() =>
        new("lm_no_open_approval_step", "The request has no approval step waiting for a decision.");
}
