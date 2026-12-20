// <copyright file="PayrollListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The columns of the lists of the payroll module a grid can sort and filter by.</summary>
public static class PayrollListing
{
    /// <summary>Gets the columns of the absences.</summary>
    public static GridColumnMap<PayrollAbsence> Absences { get; } = new GridColumnMap<PayrollAbsence>()
        .Add("id", x => x.Id)
        .Add("employee_id", x => x.EmployeeId)
        .Add("absence_type", x => x.AbsenceType)
        .Add("start_date", x => x.StartDate)
        .Add("end_date", x => x.EndDate)
        .Add("percent", x => x.Percent);

    /// <summary>Gets the columns of the children of the employees.</summary>
    public static GridColumnMap<PayrollEmployeeChild> Children { get; } = new GridColumnMap<PayrollEmployeeChild>()
        .Add("id", x => x.Id)
        .Add("employee_id", x => x.EmployeeId)
        .Add("first_name", x => x.FirstName)
        .Add("last_name", x => x.LastName)
        .Add("date_of_birth", x => x.DateOfBirth)
        .Add("in_education", x => x.InEducation)
        .Add("allowance_eligible", x => x.AllowanceEligible);

    /// <summary>Gets the columns of the collective agreements.</summary>
    public static GridColumnMap<PayrollCollectiveAgreement> Agreements { get; } = new GridColumnMap<PayrollCollectiveAgreement>()
        .Add("id", x => x.Id)
        .Add("code", x => x.Code)
        .Add("name", x => x.Name)
        .Add("installments", x => x.Installments);

    /// <summary>Gets the columns of the annual legal parameters.</summary>
    public static GridColumnMap<PayrollAnnualParameter> AnnualParameters { get; } = new GridColumnMap<PayrollAnnualParameter>()
        .Add("id", x => x.Id)
        .Add("country", x => x.Country)
        .Add("year", x => x.Year);

    /// <summary>Gets the columns of the family allowance rates.</summary>
    public static GridColumnMap<PayrollFamilyAllowanceRate> FamilyAllowanceRates { get; } = new GridColumnMap<PayrollFamilyAllowanceRate>()
        .Add("id", x => x.Id)
        .Add("canton", x => x.Canton)
        .Add("valid_from", x => x.ValidFrom)
        .Add("child_allowance", x => x.ChildAllowance)
        .Add("education_allowance", x => x.EducationAllowance);

    /// <summary>Gets the columns of the variable payroll inputs.</summary>
    public static GridColumnMap<PayrollTimeInput> Inputs { get; } = new GridColumnMap<PayrollTimeInput>()
        .Add("id", x => x.Id)
        .Add("employee_id", x => x.EmployeeId)
        .Add("year", x => x.Year)
        .Add("month", x => x.Month)
        .Add("wage_type_code", x => x.WageTypeCode)
        .Add("amount", x => x.Amount);

    /// <summary>Gets the columns of the legal parameters.</summary>
    public static GridColumnMap<PayrollLegalParameter> LegalParameters { get; } = new GridColumnMap<PayrollLegalParameter>()
        .Add("id", x => x.Id)
        .Add("topic", x => x.Topic)
        .Add("year", x => x.Year)
        .Add("source", x => x.Source);

    /// <summary>Gets the columns of the payslips.</summary>
    public static GridColumnMap<PayrollPayslip> Payslips { get; } = new GridColumnMap<PayrollPayslip>()
        .Add("id", x => x.Id)
        .Add("payroll_run_id", x => x.PayrollRunId)
        .Add("employee_id", x => x.EmployeeId)
        .Add("year", x => x.Year)
        .Add("month", x => x.Month)
        .Add("employee_name", x => x.EmployeeName)
        .Add("gross_salary", x => x.GrossSalary)
        .Add("net_salary", x => x.NetSalary);

    /// <summary>Gets the columns of the payroll profiles of the employees.</summary>
    public static GridColumnMap<PayrollEmployeeProfile> EmployeeProfiles { get; } = new GridColumnMap<PayrollEmployeeProfile>()
        .Add("id", x => x.Id)
        .Add("employee_id", x => x.EmployeeId)
        .Add("residence_country", x => x.ResidenceCountry)
        .Add("residence_canton", x => x.ResidenceCanton)
        .Add("work_canton", x => x.WorkCanton)
        .Add("pay_type", x => x.PayType)
        .Add("collective_agreement_code", x => x.CollectiveAgreementCode)
        .Add("frontier_regime", x => x.FrontierRegime);

    /// <summary>Gets the columns of the payroll runs a list can sort and filter by.</summary>
    public static GridColumnMap<PayrollRunRecord> Runs { get; } = new GridColumnMap<PayrollRunRecord>()
        .Add("id", x => x.Id)
        .Add("year", x => x.Year)
        .Add("month", x => x.Month)
        .Add("status", x => x.Status)
        .Add("currency", x => x.Currency)
        .Add("payment_date", x => x.PaymentDate);

    /// <summary>Gets the columns of the salary certificates.</summary>
    public static GridColumnMap<PayrollSalaryCertificate> SalaryCertificates { get; } = new GridColumnMap<PayrollSalaryCertificate>()
        .Add("id", x => x.Id)
        .Add("employee_id", x => x.EmployeeId)
        .Add("year", x => x.Year)
        .Add("period_from", x => x.PeriodFrom)
        .Add("period_to", x => x.PeriodTo)
        .Add("box8_gross", x => x.Box8Gross)
        .Add("box11_net", x => x.Box11Net);

    /// <summary>Gets the columns of the short-time work cases.</summary>
    public static GridColumnMap<PayrollShortTimeCase> ShortTimeCases { get; } = new GridColumnMap<PayrollShortTimeCase>()
        .Add("id", x => x.Id)
        .Add("kind", x => x.Kind)
        .Add("department_id", x => x.DepartmentId)
        .Add("starts_on", x => x.StartsOn)
        .Add("ends_on", x => x.EndsOn)
        .Add("is_urgent", x => x.IsUrgent);

    /// <summary>Gets the columns of the wage types a list can sort and filter by.</summary>
    public static GridColumnMap<PayrollWageTypeRecord> WageTypes { get; } = new GridColumnMap<PayrollWageTypeRecord>()
        .Add("id", x => x.Id)
        .Add("code", x => x.Code)
        .Add("name", x => x.Name)
        .Add("kind", x => x.Kind)
        .Add("sort_order", x => x.SortOrder)
        .Add("is_system", x => x.IsSystem)
        .Add("is_active", x => x.IsActive);
}
