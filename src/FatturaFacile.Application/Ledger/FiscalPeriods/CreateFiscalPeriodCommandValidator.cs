// <copyright file="CreateFiscalPeriodCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.FiscalPeriods;

/// <summary>
/// Validates <see cref="CreateFiscalPeriodCommand"/> (Laravel "StoreFiscalPeriodRequest"): the fiscal year exists in the tenant, the
/// number is from 1 to 13, the name has at most 100 characters, the dates are required and the end date is after the start date.
/// </summary>
public sealed class CreateFiscalPeriodCommandValidator : AbstractValidator<CreateFiscalPeriodCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateFiscalPeriodCommandValidator"/> class.
    /// </summary>
    /// <param name="years">The fiscal year repository.</param>
    public CreateFiscalPeriodCommandValidator(IRepository<FiscalYear> years)
    {
        ArgumentNullException.ThrowIfNull(years);
        _ = RuleFor(c => c.FiscalYearId.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The fiscal year id field is required.")
            .MustAsync((id, token) => years.AnyAsync(y => y.Id == id, token))
            .WithMessage("The selected fiscal year id is invalid.")
            .OverridePropertyName("fiscal_year_id");
        _ = RuleFor(c => c.PeriodNumber.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The period number field is required.")
            .InclusiveBetween(FiscalCalendarRules.FirstPeriodNumber, FiscalCalendarRules.AdjustmentPeriodNumber)
            .WithMessage($"The period number field must be between {FiscalCalendarRules.FirstPeriodNumber.ToString(CultureInfo.InvariantCulture)} and {FiscalCalendarRules.AdjustmentPeriodNumber.ToString(CultureInfo.InvariantCulture)}.")
            .OverridePropertyName("period_number");
        _ = RuleFor(c => c.PeriodName.Value)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The period name field is required.")
            .MaximumLength(FiscalCalendarRules.PeriodNameMaxLength)
            .WithMessage($"The period name field must not be greater than {FiscalCalendarRules.PeriodNameMaxLength.ToString(CultureInfo.InvariantCulture)} characters.")
            .OverridePropertyName("period_name");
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
