// <copyright file="OpenFiscalYearCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Validates <see cref="OpenFiscalYearCommand"/>.
/// </summary>
public sealed class OpenFiscalYearCommandValidator : AbstractValidator<OpenFiscalYearCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="OpenFiscalYearCommandValidator"/> class.
    /// </summary>
    public OpenFiscalYearCommandValidator()
    {
        _ = RuleFor(c => c.CalendarId)
            .NotNull()
            .WithMessage("The calendar id field is required.")
            .OverridePropertyName("calendar_id");
        _ = RuleFor(c => c.FiscalYear)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The fiscal year field is required.")
            .InclusiveBetween(FiscalCalendarGenerator.MinFiscalYear, FiscalCalendarGenerator.MaxFiscalYear)
            .WithMessage("The fiscal year field is out of range.")
            .OverridePropertyName("fiscal_year");
    }
}
