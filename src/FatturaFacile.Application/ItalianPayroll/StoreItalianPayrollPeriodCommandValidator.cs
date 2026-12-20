// <copyright file="StoreItalianPayrollPeriodCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Checks <see cref="StoreItalianPayrollPeriodCommand"/>.</summary>
public sealed class StoreItalianPayrollPeriodCommandValidator : AbstractValidator<StoreItalianPayrollPeriodCommand>
{
    private const int MinYear = 2000;
    private const int MaxYear = 2100;
    private const int MinMonth = 1;
    private const int MaxMonth = 12;

    /// <summary>Initializes a new instance of the <see cref="StoreItalianPayrollPeriodCommandValidator"/> class.</summary>
    public StoreItalianPayrollPeriodCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.Year is not { } year)
            {
                context.AddFailure("year", "The year field is required.");
            }
            else if (year is < MinYear or > MaxYear)
            {
                context.AddFailure("year", "The year field must be between 2000 and 2100.");
            }

            if (command.Month is not { } month)
            {
                context.AddFailure("month", "The month field is required.");
            }
            else if (month is < MinMonth or > MaxMonth)
            {
                context.AddFailure("month", "The month field must be between 1 and 12.");
            }
        });
    }
}
