// <copyright file="PayrollReferenceData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Payroll.Swiss;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// The figures of the shared payroll reference rows, copied from the Laravel "PayrollReferenceSeeder" and from the
/// "SwissPayrollParameters" and "ItalianPayrollParameters" classes it reads.
/// </summary>
internal static class PayrollReferenceData
{
    /// <summary>Gets the Swiss parameters of 2026.</summary>
    public static IReadOnlyDictionary<string, decimal> Swiss2026 { get; } = new Dictionary<string, decimal>(StringComparer.Ordinal)
    {
        ["bvg_entry_threshold"] = BvgThresholds.ForYear(2026).EntryThreshold,
        ["bvg_coordination_deduction"] = BvgThresholds.ForYear(2026).CoordinationDeduction,
        ["bvg_maximum_salary"] = BvgThresholds.ForYear(2026).MaximumSalary,
        ["bvg_minimum_coordinated_salary"] = BvgThresholds.ForYear(2026).MinimumCoordinatedSalary,
        ["nbu_minimum_weekly_hours"] = 8m,
        ["ahv_employee_rate"] = 0.053m,
        ["alv_employee_rate"] = 0.011m,
        ["alv_max_annual_salary"] = 148_200m,
        ["ahv_retiree_monthly_allowance"] = 1400m,
        ["reference_age"] = 65m,
        ["lafam_minimum_monthly_income"] = 630m,
    };

    /// <summary>Gets the Italian parameters of 2026.</summary>
    public static IReadOnlyDictionary<string, decimal> Italian2026 { get; } = new Dictionary<string, decimal>(StringComparer.Ordinal)
    {
        ["inps_employee_rate"] = 0.0919m,
        ["inps_additional_rate"] = 0.01m,
        ["inps_first_bracket"] = 56_224m,
        ["indicative_employer_inps_rate"] = 0.29m,
        ["tfr_divisor"] = 13.5m,
        ["tfr_solidarity_rate"] = 0.005m,
        ["irpef_first_limit"] = 28_000m,
        ["irpef_second_limit"] = 50_000m,
        ["irpef_first_rate"] = 0.23m,
        ["irpef_second_rate"] = 0.33m,
        ["irpef_third_rate"] = 0.43m,
        ["work_deduction_first_limit"] = 15_000m,
        ["work_deduction_maximum"] = 1955m,
        ["work_deduction_base"] = 1910m,
        ["work_deduction_spread"] = 1190m,
        ["work_deduction_spread_range"] = 13_000m,
        ["work_deduction_taper_range"] = 22_000m,
        ["work_deduction_increase"] = 65m,
        ["work_deduction_increase_from"] = 25_000m,
        ["work_deduction_increase_to"] = 35_000m,
        ["wedge_deduction_from"] = 20_000m,
        ["wedge_deduction_full_to"] = 32_000m,
        ["wedge_deduction_end"] = 40_000m,
        ["wedge_deduction_amount"] = 1000m,
        ["wedge_deduction_taper_range"] = 8000m,
        ["wedge_bonus_first_limit"] = 8500m,
        ["wedge_bonus_second_limit"] = 15_000m,
        ["wedge_bonus_third_limit"] = 20_000m,
        ["wedge_bonus_first_rate"] = 0.071m,
        ["wedge_bonus_second_rate"] = 0.053m,
        ["wedge_bonus_third_rate"] = 0.048m,
    };

    /// <summary>Gets the figures of the short-time work compensation of 2025.</summary>
    public static IReadOnlyDictionary<string, decimal> ShortTimeWork2025 { get; } = new Dictionary<string, decimal>(StringComparer.Ordinal)
    {
        ["compensation_percent"] = 80m,
        ["minimum_loss_percent"] = 10m,
        ["waiting_days_per_period"] = 1m,
        ["maximum_periods"] = 12m,
        ["framework_months"] = 24m,
        ["high_loss_percent"] = 85m,
        ["high_loss_maximum_periods"] = 4m,
        ["claim_deadline_months"] = 3m,
        ["notice_days"] = 10m,
        ["urgent_notice_days"] = 3m,
        ["maximum_insured_monthly_salary"] = 12_350m,
    };

    /// <summary>
    /// Gets the figures of the bad weather compensation of 2025. The waiting days are not set, as in the source
    /// (the current text of the ordinance has to be read), so no entry is given for them.
    /// </summary>
    public static IReadOnlyDictionary<string, decimal> BadWeather2025 { get; } = new Dictionary<string, decimal>(StringComparer.Ordinal)
    {
        ["compensation_percent"] = 80m,
        ["maximum_periods"] = 6m,
        ["framework_months"] = 24m,
        ["claim_deadline_months"] = 3m,
        ["report_by_day_of_next_month"] = 5m,
        ["maximum_insured_monthly_salary"] = 12_350m,
    };
}
