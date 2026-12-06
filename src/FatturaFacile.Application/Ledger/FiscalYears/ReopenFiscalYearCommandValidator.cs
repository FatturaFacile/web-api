// <copyright file="ReopenFiscalYearCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.FiscalYears;

/// <summary>
/// Validates <see cref="ReopenFiscalYearCommand"/>: the reason is required and has 3 to 500 characters.
/// </summary>
public sealed class ReopenFiscalYearCommandValidator : AbstractValidator<ReopenFiscalYearCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReopenFiscalYearCommandValidator"/> class.
    /// </summary>
    public ReopenFiscalYearCommandValidator()
    {
        _ = RuleFor(c => c.Reason.Value)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The reason field is required.")
            .MinimumLength(FiscalCalendarRules.ReopenReasonMinLength)
            .WithMessage($"The reason field must be at least {FiscalCalendarRules.ReopenReasonMinLength.ToString(CultureInfo.InvariantCulture)} characters.")
            .MaximumLength(FiscalCalendarRules.ReopenReasonMaxLength)
            .WithMessage($"The reason field must not be greater than {FiscalCalendarRules.ReopenReasonMaxLength.ToString(CultureInfo.InvariantCulture)} characters.")
            .OverridePropertyName("reason");
    }
}
