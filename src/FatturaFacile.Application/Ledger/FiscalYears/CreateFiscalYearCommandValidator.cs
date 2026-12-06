// <copyright file="CreateFiscalYearCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.FiscalYears;

/// <summary>
/// Validates <see cref="CreateFiscalYearCommand"/> (Laravel "StoreFiscalYearRequest"): the year code is required and at most 20
/// characters; the dates are required and the end date is after the start date.
/// </summary>
public sealed class CreateFiscalYearCommandValidator : AbstractValidator<CreateFiscalYearCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateFiscalYearCommandValidator"/> class.
    /// </summary>
    public CreateFiscalYearCommandValidator()
    {
        _ = RuleFor(c => c.YearCode.Value)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The year code field is required.")
            .MaximumLength(FiscalCalendarRules.YearCodeMaxLength)
            .WithMessage($"The year code field must not be greater than {FiscalCalendarRules.YearCodeMaxLength.ToString(CultureInfo.InvariantCulture)} characters.")
            .OverridePropertyName("year_code");
        _ = RuleFor(c => c.StartDate.Value)
            .NotNull()
            .WithMessage("The start date field is required.")
            .OverridePropertyName("start_date");
        _ = RuleFor(c => c.EndDate.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The end date field is required.")
            .Must((command, end) => command.StartDate.Value is { } start && end > start)
            .WithMessage("The end date field must be a date after start date.")
            .OverridePropertyName("end_date");
    }
}
