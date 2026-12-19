// <copyright file="PayrollMonthRequestValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates the year and the month of a payroll month request.</summary>
/// <typeparam name="T">The request type.</typeparam>
public abstract class PayrollMonthRequestValidator<T> : AbstractValidator<T>
    where T : IPayrollMonthRequest
{
    /// <summary>Initializes a new instance of the <see cref="PayrollMonthRequestValidator{T}"/> class.</summary>
    protected PayrollMonthRequestValidator()
    {
        _ = RuleFor(r => r).Custom((request, context) =>
        {
            PayrollPeriodRules.CheckYear(request.Year, context);
            PayrollPeriodRules.CheckMonth(request.Month, context);
        });
    }
}
