// <copyright file="PayrollYearRequestValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates the year and the version of a payroll year request.</summary>
/// <typeparam name="T">The request type.</typeparam>
public abstract class PayrollYearRequestValidator<T> : AbstractValidator<T>
    where T : IPayrollYearRequest
{
    /// <summary>Initializes a new instance of the <see cref="PayrollYearRequestValidator{T}"/> class.</summary>
    protected PayrollYearRequestValidator()
    {
        _ = RuleFor(r => r).Custom((request, context) =>
        {
            PayrollPeriodRules.CheckYear(request.Year, context);
            if (!SalaryDeclarationVersions.IsValid(request.Version))
            {
                context.AddFailure("version", "The selected version is invalid.");
            }
        });
    }
}
