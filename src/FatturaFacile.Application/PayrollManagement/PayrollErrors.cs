// <copyright file="PayrollErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The business errors of the payroll module.</summary>
public static class PayrollErrors
{
    /// <summary>The employee does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException EmployeeNotFound() => new("payroll_employee_not_found", "Employee not found.", parameters: null);

    /// <summary>The payslip does not exist for the employee.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException PayslipNotFound() => new("payroll_payslip_not_found", "Payslip not found.", parameters: null);

    /// <summary>The absence does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException AbsenceNotFound() => new("payroll_absence_not_found", "Absence not found.", parameters: null);

    /// <summary>The child does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ChildNotFound() => new("payroll_child_not_found", "Child not found.", parameters: null);

    /// <summary>The collective agreement does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException AgreementNotFound() => new("payroll_agreement_not_found", "Collective agreement not found.", parameters: null);

    /// <summary>The level does not exist in the agreement.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException AgreementLevelNotFound() => new("payroll_agreement_level_not_found", "Agreement level not found.", parameters: null);

    /// <summary>The family allowance rate does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException FamilyAllowanceRateNotFound() => new("payroll_family_allowance_rate_not_found", "Family allowance rate not found.", parameters: null);

    /// <summary>The employee has no payroll profile.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ProfileNotFound() => new("payroll_profile_not_found", "Payroll profile not found.", parameters: null);

    /// <summary>The variable input does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException InputNotFound() => new("payroll_input_not_found", "Payroll input not found.", parameters: null);

    /// <summary>The topic of the legal parameters is not known.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException LegalTopicNotFound() => new("payroll_legal_topic_not_found", "Legal parameter topic not found.", parameters: null);

    /// <summary>Another input of the employee has the wage type in the month.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException InputDuplicate() => new("payroll_input_duplicate", "wage_type_code", "The employee already has an input with this wage type in the month.");

    /// <summary>The row is shared by every company and cannot be changed.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException SharedRowReadOnly() => new("payroll_shared_row_read_only", "A shared row cannot be changed.");

    /// <summary>Another agreement of the company has the code.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException AgreementCodeTaken() => new("payroll_agreement_code_taken", "code", "The code has already been taken.");

    /// <summary>Another level of the agreement has the code.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException AgreementLevelTaken() => new("payroll_agreement_level_taken", "level", "The level has already been taken.");

    /// <summary>The employee a request refers to by its body does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException EmployeeReferenceInvalid() => new("payroll_employee_reference_invalid", "employee_id", "The selected employee id is invalid.");

    /// <summary>The statement needs an exchange rate and neither the request nor the parameters of the year give one.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ExchangeRateMissing() => new(
        "payroll_frontier_exchange_rate_missing",
        "exchange_rate",
        "The exchange rate is missing: send it with the request or set the average rate of the year in the legal parameters.");
}
