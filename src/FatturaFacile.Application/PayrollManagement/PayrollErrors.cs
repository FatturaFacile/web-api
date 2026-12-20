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

    /// <summary>The payroll run is not found.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException RunNotFound() => new("payroll_run_not_found", "Payroll run not found.", parameters: null);

    /// <summary>The run can no longer be calculated because it was approved or closed.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException RunLocked() => new("payroll_run_locked", "The payroll run is approved or closed and cannot be recalculated.");

    /// <summary>The run cannot be approved because it is not calculated.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException RunNotCalculated() => new("payroll_run_not_calculated", "Only a calculated payroll run can be approved.");

    /// <summary>The run cannot be closed because it is not approved.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException RunNotApproved() => new("payroll_run_not_approved", "Only an approved payroll run can be closed.");

    /// <summary>The run cannot be used because it is not closed.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException RunNotFinal() => new("payroll_run_not_final", "The payroll run must be closed first.");

    /// <summary>The run cannot be reopened because it is neither approved nor closed.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException RunNotReopenable() => new("payroll_run_not_reopenable", "Only an approved or closed payroll run can be reopened.");

    /// <summary>No employee is employed in the month.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NoEmployeesInMonth() => new("payroll_run_no_employees", "month", "No employee is employed in the month.");

    /// <summary>The employee is not employed in the month.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException EmployeeNotEmployed() => new("payroll_employee_not_employed", "employee_id", "The employee is not employed in the month.");

    /// <summary>The bank account of an allocation is unknown.</summary>
    /// <param name="index">The position of the allocation.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException AllocationBankAccountInvalid(int index) => new(
        "payroll_allocation_bank_account_invalid",
        string.Create(System.Globalization.CultureInfo.InvariantCulture, $"allocations.{index}.bank_account_id"),
        "The selected bank account is invalid.");

    /// <summary>An employee of an allocation is unknown.</summary>
    /// <param name="index">The position of the allocation.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException AllocationEmployeeInvalid(int index) => new(
        "payroll_allocation_employee_invalid",
        string.Create(System.Globalization.CultureInfo.InvariantCulture, $"allocations.{index}.employee_ids"),
        "The selected employee is invalid.");

    /// <summary>No payslip of the run can be paid by the allocations.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException NothingToPay() => new("payroll_nothing_to_pay", "allocations", "No payslip with an amount to pay and an IBAN matches the allocations.");

    /// <summary>The salary certificate does not exist in the company.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException CertificateNotFound() => new("payroll_certificate_not_found", "Salary certificate not found.", parameters: null);

    /// <summary>The short-time work case does not exist in the company.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ShortTimeCaseNotFound() => new("payroll_short_time_case_not_found", "Short-time work case not found.", parameters: null);

    /// <summary>The short-time work claim does not exist in the company.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ShortTimeClaimNotFound() => new("payroll_short_time_claim_not_found", "Short-time work claim not found.", parameters: null);

    /// <summary>The claim was already applied to the payroll.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException ShortTimeClaimApplied() => new("payroll_short_time_claim_applied", "The short-time work claim was already applied to the payroll.");

    /// <summary>The department of a short-time work case does not exist in the company.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException DepartmentReferenceInvalid() => new("payroll_department_reference_invalid", "department_id", "The selected department id is invalid.");

    /// <summary>An employee of a short-time work claim does not exist in the company.</summary>
    /// <param name="index">The position of the employee.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ShortTimeEmployeeInvalid(int index) => new(
        "payroll_short_time_employee_invalid",
        string.Create(System.Globalization.CultureInfo.InvariantCulture, $"employees.{index}.employee_id"),
        "The selected employee is invalid.");

    /// <summary>The claim can no longer be recalculated because it moved on in its life cycle.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException ShortTimeClaimLocked() => new("payroll_short_time_claim_locked", "The short-time work claim can no longer be recalculated.");

    /// <summary>The claim was already submitted to the authority.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException ShortTimeClaimSubmitted() => new("payroll_short_time_claim_submitted", "The short-time work claim was already submitted.");

    /// <summary>The claim was not submitted yet, so no reimbursement can be recorded.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException ShortTimeClaimNotSubmitted() => new("payroll_short_time_claim_not_submitted", "The short-time work claim must be submitted before the reimbursement is recorded.");

    /// <summary>The reimbursement of the claim was already recorded.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException ShortTimeClaimReimbursed() => new("payroll_short_time_claim_reimbursed", "The reimbursement of the short-time work claim was already recorded.");

    /// <summary>The wage type does not exist in the company.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException WageTypeNotFound() => new("payroll_wage_type_not_found", "Wage type not found.", parameters: null);

    /// <summary>Another wage type of the company already has the code.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WageTypeCodeTaken() => new("payroll_wage_type_code_taken", "code", "The code has already been taken.");

    /// <summary>The code of a system wage type cannot be changed.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException WageTypeSystemCode() => new("payroll_wage_type_system_code", "code", "The code of a system wage type cannot be changed.");

    /// <summary>A system wage type cannot be deleted.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException WageTypeSystem() => new("payroll_wage_type_system", "A system wage type cannot be deleted.");

    /// <summary>The withholding tax statement of the period was already closed.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException WithholdingStatementClosed() => new("payroll_withholding_statement_closed", "The withholding tax statement of the period was already closed.");

    /// <summary>The year has no final payslips, so there is no salary declaration to hand over.</summary>
    /// <returns>The exception.</returns>
    public static ConflictException SwissdecDeclarationEmpty() => new("payroll_swissdec_declaration_empty", "The year has no final payslips to declare.");

    /// <summary>The tariff file has no tariff records.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException TariffFileInvalid() => new("payroll_tariff_file_invalid", "content", "The file contains no withholding tax tariff records.");

    /// <summary>The payslip link is unknown, expired, locked or the birth date does not match.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException PayslipLinkInvalid() => new("payroll_payslip_link_invalid", "The payslip link is not valid.", parameters: null);
}
