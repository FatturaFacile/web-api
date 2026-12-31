// <copyright file="CreateFiscalCalendarCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Validates <see cref="CreateFiscalCalendarCommand"/>.
/// </summary>
public sealed class CreateFiscalCalendarCommandValidator : AbstractValidator<CreateFiscalCalendarCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateFiscalCalendarCommandValidator"/> class.
    /// </summary>
    public CreateFiscalCalendarCommandValidator()
    {
        _ = RuleFor(c => c.Code)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The code field is required.")
            .MaximumLength(FiscalCalendar.CodeMaxLength)
            .WithMessage("The code field is too long.")
            .OverridePropertyName("code");
        _ = RuleFor(c => c.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The name field is required.")
            .MaximumLength(FiscalCalendar.NameMaxLength)
            .WithMessage("The name field is too long.")
            .OverridePropertyName("name");
        _ = RuleFor(c => c.LedgerType)
            .Must(ledger => ledger is null || JournalTypes.Ledgers.Contains(ledger, StringComparer.Ordinal))
            .WithMessage("The selected ledger type is invalid.")
            .OverridePropertyName("ledger_type");
        _ = RuleFor(c => c.CalendarType)
            .Must(type => type is not null && FiscalCalendarTypes.All.Contains(type, StringComparer.Ordinal))
            .WithMessage("The selected calendar type is invalid.")
            .OverridePropertyName("calendar_type");
        _ = RuleFor(c => c.StartMonth)
            .InclusiveBetween(1, 12)
            .WithMessage("The start month field must be between 1 and 12.")
            .OverridePropertyName("start_month");
        _ = RuleFor(c => c.WeekEndDay)
            .InclusiveBetween((int)DayOfWeek.Sunday, (int)DayOfWeek.Saturday)
            .WithMessage("The week end day field must be between 0 and 6.")
            .OverridePropertyName("week_end_day");
    }
}
