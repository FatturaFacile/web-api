// <copyright file="SimulateHiringQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Checks <see cref="SimulateHiringQuery"/>.</summary>
public sealed class SimulateHiringQueryValidator : AbstractValidator<SimulateHiringQuery>
{
    /// <summary>Initializes a new instance of the <see cref="SimulateHiringQueryValidator"/> class.</summary>
    public SimulateHiringQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            PayrollPeriodRules.CheckYear(query.Year.Value, context);
            CheckSalary(query, context);
            if (query.FteRatio.HasValue && query.FteRatio.Value is not (> 0m and <= 1m))
            {
                context.AddFailure("fte_ratio", "The fte ratio field must be greater than 0 and not greater than 1.");
            }

            if (query.SalaryInstallmentsPerYear.HasValue && query.SalaryInstallmentsPerYear.Value is not (>= 12 and <= 14))
            {
                context.AddFailure("salary_installments_per_year", "The salary installments per year field must be between 12 and 14.");
            }

            CheckPercent(query.WithholdingTaxRatePercent, "withholding_tax_rate_percent", context);
            CheckPercent(query.PensionFundEmployeeRatePercent, "pension_fund_employee_rate_percent", context);
            if (query.ResidenceCountry.HasValue && query.ResidenceCountry.Value is not { Length: 2 })
            {
                context.AddFailure("residence_country", "The residence country field must be 2 characters.");
            }
        });
    }

    private static void CheckSalary(SimulateHiringQuery query, ValidationContext<SimulateHiringQuery> context)
    {
        var gross = query.AnnualGross.Value;
        var target = query.TargetNetMonthly.Value;
        if (gross is null && target is null)
        {
            context.AddFailure("annual_gross", "The annual gross field is required when target net monthly is not present.");
            context.AddFailure("target_net_monthly", "The target net monthly field is required when annual gross is not present.");
            return;
        }

        if (gross is not null && target is not null)
        {
            context.AddFailure("annual_gross", "The annual gross field prohibits target net monthly from being present.");
            return;
        }

        if (gross is { } annual && (annual <= 0m || annual > SimulateHiringQuery.MaximumAnnualGross))
        {
            context.AddFailure("annual_gross", string.Create(CultureInfo.InvariantCulture, $"The annual gross field must be greater than 0 and not greater than {SimulateHiringQuery.MaximumAnnualGross:0}."));
        }

        if (target is { } net && (net <= 0m || net > SimulateHiringQuery.MaximumTargetNet))
        {
            context.AddFailure("target_net_monthly", string.Create(CultureInfo.InvariantCulture, $"The target net monthly field must be greater than 0 and not greater than {SimulateHiringQuery.MaximumTargetNet:0}."));
        }
    }

    private static void CheckPercent(Messaging.Optional<decimal?> percent, string field, ValidationContext<SimulateHiringQuery> context)
    {
        if (percent.HasValue && percent.Value is not (>= 0m and <= 100m))
        {
            context.AddFailure(field, $"The {field.Replace('_', ' ')} field must be between 0 and 100.");
        }
    }
}
