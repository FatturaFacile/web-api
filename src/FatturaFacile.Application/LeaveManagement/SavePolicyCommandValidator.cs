// <copyright file="SavePolicyCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LeaveManagement;
using FluentValidation;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Validates <see cref="SavePolicyCommand"/>.</summary>
public sealed class SavePolicyCommandValidator : AbstractValidator<SavePolicyCommand>
{
    private const decimal MaxEntitlement = 3000m;

    private const decimal MaxPercent = 100m;

    /// <summary>Initializes a new instance of the <see cref="SavePolicyCommandValidator"/> class.</summary>
    public SavePolicyCommandValidator()
    {
        _ = RuleFor(c => c).Custom((c, context) =>
        {
            LmFieldRules.Text(context, "code", c.Code, 60, required: true);
            LmFieldRules.Text(context, "name", c.Name, 160, required: true);
            LmFieldRules.OneOf(context, "country", c.Country, LmCountries.All, required: true);
            LmFieldRules.OneOf(context, "leave_type", c.LeaveType, LmLeaveTypeCodes.All, required: true);
            LmFieldRules.Text(context, "ccnl_or_contract_ref", c.CcnlOrContractRef, 120, required: false);
            LmFieldRules.OneOf(context, "unit_mode", c.UnitMode, LmUnitModes.All, required: true);
            LmFieldRules.Range(context, "annual_entitlement", c.AnnualEntitlement, 0m, MaxEntitlement, required: true);
            LmFieldRules.Range(context, "annual_entitlement_under_20", c.AnnualEntitlementUnder20, 0m, MaxEntitlement, required: false);
            LmFieldRules.Range(context, "annual_entitlement_over_50", c.AnnualEntitlementOver50, 0m, MaxEntitlement, required: false);
            LmFieldRules.Range(context, "hours_per_workday", c.HoursPerWorkday, 1m, 24m, required: false);
            LmFieldRules.OneOf(context, "accrual_frequency", c.AccrualFrequency, LmAccrualFrequencies.All, required: true);
            LmFieldRules.Range(context, "min_days_worked_in_month_for_accrual", c.MinDaysWorkedInMonthForAccrual, 0m, 31m, required: false);
            LmFieldRules.Range(context, "max_carry_over", c.MaxCarryOver, 0m, MaxEntitlement, required: false);
            LmFieldRules.Range(context, "expiration_months", c.ExpirationMonths, 1m, 60m, required: false);
            LmFieldRules.Range(context, "waiting_period_days", c.WaitingPeriodDays, 0m, 365m, required: false);
            LmFieldRules.Range(context, "employer_indemnity_percent", c.EmployerIndemnityPercent, 0m, MaxPercent, required: false);
            LmFieldRules.Range(context, "insurer_indemnity_percent", c.InsurerIndemnityPercent, 0m, MaxPercent, required: false);
            LmFieldRules.Range(context, "insurer_indemnity_percent_tier2", c.InsurerIndemnityPercentTier2, 0m, MaxPercent, required: false);
            LmFieldRules.Range(context, "comporto_max_days", c.ComportoMaxDays, 1m, 1095m, required: false);
            LmFieldRules.Range(context, "comporto_window_months", c.ComportoWindowMonths, 1m, 60m, required: false);
            LmFieldRules.Range(context, "ch_curtailment_grace_months", c.ChCurtailmentGraceMonths, 0m, 12m, required: false);
            LmFieldRules.Range(context, "legge_104_monthly_days_limit", c.Legge104MonthlyDaysLimit, 0m, 31m, required: false);
        });
    }
}
