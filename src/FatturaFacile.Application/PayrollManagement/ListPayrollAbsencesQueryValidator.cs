// <copyright file="ListPayrollAbsencesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="ListPayrollAbsencesQuery"/>.</summary>
public sealed class ListPayrollAbsencesQueryValidator : AbstractValidator<ListPayrollAbsencesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListPayrollAbsencesQueryValidator"/> class.</summary>
    public ListPayrollAbsencesQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            if (query.Year is < 2000 or > 2100)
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
