// <copyright file="EmployeeConsolidationSql.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Infrastructure.Persistence;

/// <summary>
/// The statements copying the previous employee, child and absence tables into the consolidated records, for SQLite
/// and PostgreSQL. Identifiers are kept, so payslips, inputs, certificates and time records stay linked; the payroll
/// profile and the employment contract of an employee reuse its identifier. Encrypted values are copied as stored.
/// </summary>
[SuppressMessage("Meziantou.Analyzer", "MA0136:Raw String contains an implicit end of line character", Justification = "SQL statements: any end of line is whitespace.")]
public static class EmployeeConsolidationSql
{
    /// <summary>
    /// Builds the copy statements.
    /// </summary>
    /// <param name="provider">The database provider name.</param>
    /// <returns>The statements, in execution order.</returns>
    public static IReadOnlyList<string> Copy(string? provider)
    {
        var sqlite = provider?.Contains("Sqlite", StringComparison.Ordinal) ?? false;

        return
        [
            Employees(sqlite),
            Profiles(sqlite),
            Contracts(sqlite),
            Children(sqlite),
            Absences(sqlite),
        ];
    }

    private static string Day(bool sqlite, string column) => sqlite ? $"substr({column}, 1, 10)" : $"CAST({column} AS date)";

    private static string Employees(bool sqlite) => $"""
        INSERT INTO hr_employees (id, tenant_id, user_id, employee_number, first_name, last_name, full_name, work_email, phone,
            nationality, employment_status, employment_type, hire_date, termination_date, base_annual_salary, hourly_cost_rate,
            currency, fte_ratio, approval_status, is_locked, is_within20_km_border_zone, dependent_children_count,
            created_at, updated_at, deleted_at)
        SELECT id, tenant_id, user_id, employee_number, first_name, last_name, TRIM(first_name || ' ' || last_name),
            COALESCE(email, ''), phone, COALESCE(nationality, ''), employment_status, employment_type,
            {Day(sqlite, "hire_date")}, {Day(sqlite, "termination_date")}, base_annual_salary, hourly_cost_rate, currency,
            fte_ratio, 'approved', FALSE, FALSE, 0, created_at, updated_at, deleted_at
        FROM legacy_hr_employees
        """;

    private static string Profiles(bool sqlite) => $"""
        INSERT INTO payroll_employee_profiles (id, tenant_id, employee_id, department_name, work_schedule_code,
            time_recording_mode, legal_max_weekly_hours, work_days_per_week, time_recording_agreement_date, birth_date,
            residence_country, work_canton, withholding_tax_code, hourly_wage, social_security_number, iban, street,
            house_number, postal_code, city, gender, residence_permit, residence_canton, civil_status, church_tax, pay_type,
            salary_installments_per_year, weekly_hours, holiday_weeks, is_fixed_term_contract, is_withholding_tax_subject,
            withholding_tax_rate_percent, non_occupational_accident_rate_percent, occupational_accident_rate_percent,
            daily_sickness_rate_percent, family_allowance_fund_rate_percent, pension_fund_employee_rate_percent,
            regional_surcharge_rate_percent, municipal_surcharge_rate_percent, collective_agreement_code, contract_level,
            inps_qualification, region_code, municipality_code, frontier_employment_interrupted, frontier_returns_daily,
            frontier_apply80_percent_basis, waive_retiree_allowance, extrapolate_qst_to_full_time,
            other_employment_fte_percent, single_parent_concubinage, created_at, updated_at, deleted_at)
        SELECT id, tenant_id, id, department_name, work_schedule_code,
            time_recording_mode, legal_max_weekly_hours, work_days_per_week, {Day(sqlite, "time_recording_agreement_date")},
            {Day(sqlite, "date_of_birth")},
            COALESCE(residence_country, 'CH'), work_canton, withholding_tax_code, hourly_wage, social_security_number, iban, street,
            house_number, postal_code, city, gender, residence_permit, residence_canton, civil_status, church_tax, pay_type,
            salary_installments_per_year, weekly_hours, holiday_weeks, is_fixed_term_contract, is_withholding_tax_subject,
            withholding_tax_rate_percent, nbu_rate_percent, bu_rate_percent,
            ktg_rate_percent, fak_rate_percent, pension_fund_employee_rate_percent,
            regional_surcharge_rate_percent, municipal_surcharge_rate_percent, collective_agreement_code, contract_level,
            inps_qualification, region_code, municipality_code, FALSE, TRUE,
            FALSE, FALSE, FALSE,
            0, FALSE, created_at, updated_at, deleted_at
        FROM legacy_hr_employees
        """;

    private static string Contracts(bool sqlite) => $"""
        INSERT INTO hr_employment_contracts (id, tenant_id, employee_id, contract_number, contract_type, job_title, start_date,
            end_date, weekly_hours, fte_percentage, base_annual_salary, hourly_rate, loaded_hourly_cost, currency, status,
            is_active, collective_agreement, level_code, installments_per_year, ch_withholding_tax_applicable,
            ch_quellensteuer_tariff_code, created_at, updated_at, deleted_at)
        SELECT id, tenant_id, id, 'PAY-' || LOWER(REPLACE(CAST(id AS TEXT), '-', '')),
            CASE WHEN is_fixed_term_contract THEN 'fixed_term' ELSE 'permanent' END, COALESCE(job_title, ''),
            {Day(sqlite, "hire_date")}, {Day(sqlite, "termination_date")}, weekly_hours, fte_ratio * 100, base_annual_salary,
            hourly_wage, hourly_cost_rate, currency, 'active', TRUE, collective_agreement_code, contract_level,
            salary_installments_per_year, is_withholding_tax_subject, withholding_tax_code, created_at, updated_at, deleted_at
        FROM legacy_hr_employees
        """;

    private static string Children(bool sqlite) => $"""
        INSERT INTO payroll_employee_children (id, tenant_id, employee_id, first_name, last_name, date_of_birth, in_education,
            education_end_date, allowance_eligible, created_at, updated_at)
        SELECT id, tenant_id, employee_id, first_name, last_name, {Day(sqlite, "date_of_birth")}, in_education,
            {Day(sqlite, "education_end_date")}, allowance_eligible, created_at, updated_at
        FROM legacy_hr_employee_children
        """;

    private static string Absences(bool sqlite) => $"""
        INSERT INTO payroll_absences (id, tenant_id, employee_id, absence_type, start_date, end_date, percent, note,
            created_at, updated_at)
        SELECT id, tenant_id, employee_id,
            CASE absence_type
                WHEN 'Sickness' THEN 'sickness'
                WHEN 'Accident' THEN 'accident'
                WHEN 'Maternity' THEN 'maternity'
                WHEN 'Paternity' THEN 'paternity'
                WHEN 'Military' THEN 'military_service'
                WHEN 'Unpaid' THEN 'unpaid_leave'
                WHEN 'Vacation' THEN 'vacation'
                WHEN 'Other' THEN 'other'
                ELSE absence_type
            END,
            {Day(sqlite, "start_date")}, {Day(sqlite, "end_date")}, percent, note, created_at, updated_at
        FROM legacy_hr_absences
        """;
}
