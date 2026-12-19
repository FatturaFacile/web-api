// <copyright file="ListPayrollCertificatesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="ListPayrollCertificatesQuery"/>.</summary>
public sealed class ListPayrollCertificatesQueryValidator : AbstractValidator<ListPayrollCertificatesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListPayrollCertificatesQueryValidator"/> class.</summary>
    public ListPayrollCertificatesQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            if (query.Year is < PayrollPeriodRules.MinimumYear or > PayrollPeriodRules.MaximumYear)
            {
                context.AddFailure("year", "The year field must be between 2000 and 2100.");
            }

            if (query.Month is < 1 or > 12)
            {
                context.AddFailure("month", "The month field must be between 1 and 12.");
            }
        });
    }
}
