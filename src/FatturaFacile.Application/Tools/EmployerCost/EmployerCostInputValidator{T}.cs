// <copyright file="EmployerCostInputValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Tools.Payroll;
using FluentValidation;

namespace FatturaFacile.Application.Tools.EmployerCost;

/// <summary>Validates an employer cost input, both when it is calculated and when it is printed.</summary>
/// <typeparam name="T">The query.</typeparam>
public abstract class EmployerCostInputValidator<T> : AbstractValidator<T>
{
    private const decimal MaximumRate = 20m;

    /// <summary>Initializes a new instance of the <see cref="EmployerCostInputValidator{T}"/> class.</summary>
    /// <param name="input">Gets the content of a query.</param>
    protected EmployerCostInputValidator(Func<T, EmployerCostInput> input)
    {
        ArgumentNullException.ThrowIfNull(input);
        this.AddSalaryRules(
            q => input(q).Year,
            q => input(q).Amount,
            q => input(q).Period,
            q => input(q).SalariesPerYear,
            q => input(q).BirthYear);
        _ = RuleFor(q => input(q).Canton).Must(ToolPayrollValidation.IsCanton).WithMessage("The canton is unknown.").OverridePropertyName("canton");
        this.AddPensionRule(q => input(q).BvgMonthly);
        this.AddPercentRule(q => input(q).BuRatePercent, MaximumRate, "bu_rate_percent");
        this.AddPercentRule(q => input(q).KtgRatePercent, MaximumRate, "ktg_rate_percent");
        this.AddPercentRule(q => input(q).FakRatePercent, MaximumRate, "fak_rate_percent");
        this.AddPercentRule(q => input(q).OtherFundsRatePercent, MaximumRate, "other_funds_rate_percent");
        this.AddPercentRule(q => input(q).AdministrationRatePercent, 5m, "administration_rate_percent");
        this.AddPercentRule(q => input(q).NbuRatePercent, 10m, "nbu_rate_percent");
    }
}
