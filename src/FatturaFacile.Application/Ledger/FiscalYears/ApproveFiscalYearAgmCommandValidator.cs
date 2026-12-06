// <copyright file="ApproveFiscalYearAgmCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.FiscalYears;

/// <summary>
/// Validates <see cref="ApproveFiscalYearAgmCommand"/>: the resolution reference is optional and has at most 190 characters.
/// </summary>
public sealed class ApproveFiscalYearAgmCommandValidator : AbstractValidator<ApproveFiscalYearAgmCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ApproveFiscalYearAgmCommandValidator"/> class.
    /// </summary>
    public ApproveFiscalYearAgmCommandValidator()
    {
        _ = When(c => c.ResolutionReference.Value is not null, () =>
            RuleFor(c => c.ResolutionReference.Value)
                .MaximumLength(FiscalCalendarRules.ResolutionReferenceMaxLength)
                .WithMessage($"The resolution reference field must not be greater than {FiscalCalendarRules.ResolutionReferenceMaxLength.ToString(CultureInfo.InvariantCulture)} characters.")
                .OverridePropertyName("resolution_reference"));
    }
}
