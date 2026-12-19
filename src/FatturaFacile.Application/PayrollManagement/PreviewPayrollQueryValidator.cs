// <copyright file="PreviewPayrollQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="PreviewPayrollQuery"/>.</summary>
public sealed class PreviewPayrollQueryValidator : AbstractValidator<PreviewPayrollQuery>
{
    /// <summary>Initializes a new instance of the <see cref="PreviewPayrollQueryValidator"/> class.</summary>
    public PreviewPayrollQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            if (query.EmployeeId.Value is null)
            {
                context.AddFailure("employee_id", "The employee id field is required.");
            }

            if (query.TargetMonth.Value is { Year: < PayrollPeriodRules.MinimumYear or > PayrollPeriodRules.MaximumYear })
            {
                context.AddFailure("target_month", "The target month field must be a day between the years 2000 and 2100.");
            }
        });
    }
}
