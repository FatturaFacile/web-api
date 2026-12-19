// <copyright file="CalculatePayrollMonthCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="CalculatePayrollMonthCommand"/>.</summary>
public sealed class CalculatePayrollMonthCommandValidator : AbstractValidator<CalculatePayrollMonthCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CalculatePayrollMonthCommandValidator"/> class.</summary>
    public CalculatePayrollMonthCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.Year.Value is not null)
            {
                PayrollPeriodRules.CheckYear(command.Year.Value, context);
            }

            if (command.Month.Value is not null)
            {
                PayrollPeriodRules.CheckMonth(command.Month.Value, context);
            }
        });
    }
}
