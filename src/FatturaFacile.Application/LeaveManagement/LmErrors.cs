// <copyright file="LmErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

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
}
