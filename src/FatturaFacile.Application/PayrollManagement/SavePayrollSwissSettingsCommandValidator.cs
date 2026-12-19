// <copyright file="SavePayrollSwissSettingsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Features.Payroll.Validators;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="SavePayrollSwissSettingsCommand"/>.</summary>
public sealed class SavePayrollSwissSettingsCommandValidator : AbstractValidator<SavePayrollSwissSettingsCommand>
{
    private const int MaximumDebtorNumberLength = 50;

    /// <summary>Initializes a new instance of the <see cref="SavePayrollSwissSettingsCommandValidator"/> class.</summary>
    public SavePayrollSwissSettingsCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            const decimal ratesMaximum = SavePayrollSwissSettingsCommand.MaximumRatePercent;
            PayrollSettingsRules.CheckNumber(command.AhvEmployeeRatePercent, "ahv_employee_rate_percent", 0m, ratesMaximum, exclusive: false, context);
            PayrollSettingsRules.CheckNumber(command.AhvEmployerRatePercent, "ahv_employer_rate_percent", 0m, ratesMaximum, exclusive: false, context);
            PayrollSettingsRules.CheckNumber(command.AhvAdministrationCostPercent, "ahv_administration_cost_percent", 0m, ratesMaximum, exclusive: false, context);
            PayrollSettingsRules.CheckNumber(command.AlvEmployeeRatePercent, "alv_employee_rate_percent", 0m, ratesMaximum, exclusive: false, context);
            PayrollSettingsRules.CheckNumber(command.AlvEmployerRatePercent, "alv_employer_rate_percent", 0m, ratesMaximum, exclusive: false, context);
            PayrollSettingsRules.CheckNumber(command.AlvAnnualCeiling, "alv_annual_ceiling", 0m, maximum: null, exclusive: true, context);
            PayrollSettingsRules.CheckNumber(command.UvgAnnualCeiling, "uvg_annual_ceiling", 0m, maximum: null, exclusive: true, context);
            PayrollSettingsRules.CheckNumber(command.NbuEmployeeRatePercent, "nbu_employee_rate_percent", 0m, ratesMaximum, exclusive: false, context);
            PayrollSettingsRules.CheckNumber(command.BuEmployerRatePercent, "bu_employer_rate_percent", 0m, ratesMaximum, exclusive: false, context);
            PayrollSettingsRules.CheckNumber(command.KtgEmployeeRatePercent, "ktg_employee_rate_percent", 0m, ratesMaximum, exclusive: false, context);
            PayrollSettingsRules.CheckNumber(command.KtgEmployerRatePercent, "ktg_employer_rate_percent", 0m, ratesMaximum, exclusive: false, context);
            PayrollSettingsRules.CheckNumber(command.FakEmployerRatePercent, "fak_employer_rate_percent", 0m, ratesMaximum, exclusive: false, context);
            PayrollSettingsRules.CheckNumber(command.BvgEmployerSharePercent, "bvg_employer_share_percent", 50m, 100m, exclusive: false, context);
            PayrollSettingsRules.CheckNumber(command.BvgRiskRatePercent, "bvg_risk_rate_percent", 0m, ratesMaximum, exclusive: false, context);
            PayrollSettingsRules.CheckNumber(command.PensionerAllowanceMonthly, "pensioner_allowance_monthly", 0m, maximum: null, exclusive: false, context);
            if (command.DefaultWorkCanton.HasValue && (command.DefaultWorkCanton.Value is not { } canton || !PayrollValidation.Cantons.Contains(canton, StringComparer.Ordinal)))
            {
                context.AddFailure("default_work_canton", "The selected default work canton is invalid.");
            }

            PayrollSettingsRules.CheckText(command.AhvMemberNumber, "ahv_member_number", 50, context);
            PayrollSettingsRules.CheckText(command.UvgInsurer, "uvg_insurer", 255, context);
            PayrollSettingsRules.CheckText(command.BvgInsurer, "bvg_insurer", 255, context);
            if (command.WithholdingDebtorNumbers.Value is { } numbers)
            {
                for (var index = 0; index < numbers.Count; index++)
                {
                    if (numbers[index].Length > MaximumDebtorNumberLength)
                    {
                        context.AddFailure(string.Create(CultureInfo.InvariantCulture, $"withholding_debtor_numbers.{index}"), "The withholding_debtor_numbers.* field must not be greater than 50 characters.");
                    }
                }
            }
        });
    }
}
