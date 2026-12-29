// <copyright file="ListNetSalaryTariffsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Tools.Payroll;
using FluentValidation;

namespace FatturaFacile.Application.Tools.NetSalary;

/// <summary>Validates <see cref="ListNetSalaryTariffsQuery"/>.</summary>
public sealed class ListNetSalaryTariffsQueryValidator : AbstractValidator<ListNetSalaryTariffsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListNetSalaryTariffsQueryValidator"/> class.</summary>
    public ListNetSalaryTariffsQueryValidator()
    {
        _ = RuleFor(q => q.Year)
            .Must(year => ToolPayrollRates.Years.Contains(year))
            .WithMessage("There are no rates for this year.")
            .OverridePropertyName("year");
    }
}
