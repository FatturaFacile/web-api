// <copyright file="NetSalaryInputValidator{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Application.Tools.Payroll;
using FluentValidation;

namespace FatturaFacile.Application.Tools.NetSalary;

/// <summary>Validates a net salary input, both when it is calculated and when it is printed.</summary>
/// <typeparam name="T">The query.</typeparam>
public abstract class NetSalaryInputValidator<T> : AbstractValidator<T>
{
    private const int MaximumChildren = 9;

    /// <summary>Initializes a new instance of the <see cref="NetSalaryInputValidator{T}"/> class.</summary>
    /// <param name="input">Gets the content of a query.</param>
    protected NetSalaryInputValidator(Func<T, NetSalaryInput> input)
    {
        ArgumentNullException.ThrowIfNull(input);
        this.AddSalaryRules(
            q => input(q).Year,
            q => input(q).Amount,
            q => input(q).Period,
            q => input(q).SalariesPerYear,
            q => input(q).BirthYear);
        _ = RuleFor(q => input(q).Situation)
            .Must(NetSalarySituations.IsKnown)
            .WithMessage("The situation is unknown.")
            .OverridePropertyName("situation");
        _ = RuleFor(q => input(q).Canton).Must(ToolPayrollValidation.IsCanton).WithMessage("The canton is unknown.").OverridePropertyName("canton");
        _ = RuleFor(q => input(q))
            .Must(i => !NetSalarySituations.IsCrossBorder(i.Situation)
                || FrontierRules.Default.BorderCantons.Contains(i.Canton ?? string.Empty, StringComparer.Ordinal))
            .WithMessage("Cross-border workers from Italy work in GR, TI or VS.")
            .OverridePropertyName("canton");
        _ = RuleFor(q => input(q).Children)
            .Must(c => c is null or (>= 0 and <= MaximumChildren))
            .WithMessage("The number of children is between 0 and 9.")
            .OverridePropertyName("children");
        this.AddPercentRule(q => input(q).NbuRatePercent, 10m, "nbu_rate_percent");
        this.AddPensionRule(q => input(q).BvgMonthly);
        this.AddPercentRule(q => input(q).ManualSourceRatePercent, 50m, "manual_source_rate_percent");
        this.AddPercentRule(q => input(q).ItalianSurchargePercent, 5m, "italian_surcharge_percent");
        _ = RuleFor(q => input(q).WorkloadHerePercent)
            .Must(p => p is null or (> 0m and <= 100m))
            .WithMessage("The workload of this employment is above 0 and at most 100.")
            .OverridePropertyName("workload_here_percent");
        _ = RuleFor(q => input(q).WorkloadTotalPercent)
            .Must(p => p is null or (> 0m and <= 300m))
            .WithMessage("The total workload is above 0 and at most 300.")
            .OverridePropertyName("workload_total_percent");
        _ = RuleFor(q => input(q).EurPerChf)
            .Must(r => r is null or (>= 0.5m and <= 2m))
            .WithMessage("The exchange rate is between 0.5 and 2 euro per franc.")
            .OverridePropertyName("eur_per_chf");
    }
}
