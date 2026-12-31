// <copyright file="ReverseYearEndCloseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Validates <see cref="ReverseYearEndCloseCommand"/>.
/// </summary>
public sealed class ReverseYearEndCloseCommandValidator : AbstractValidator<ReverseYearEndCloseCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReverseYearEndCloseCommandValidator"/> class.
    /// </summary>
    public ReverseYearEndCloseCommandValidator()
    {
        _ = RuleFor(c => c.Reason)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The reason field is required.")
            .Length(FiscalCalendarRules.ReopenReasonMinLength, FiscalCalendarRules.ReopenReasonMaxLength)
            .WithMessage("The reason field must be between 3 and 500 characters.")
            .OverridePropertyName("reason");
    }
}
