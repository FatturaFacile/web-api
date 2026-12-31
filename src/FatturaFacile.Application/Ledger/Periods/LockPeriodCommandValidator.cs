// <copyright file="LockPeriodCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Validates <see cref="LockPeriodCommand"/>.
/// </summary>
public sealed class LockPeriodCommandValidator : AbstractValidator<LockPeriodCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LockPeriodCommandValidator"/> class.
    /// </summary>
    public LockPeriodCommandValidator()
    {
        _ = RuleFor(c => c.Subledger)
            .Must(module => module is null || FiscalCalendarRules.SubledgerModules.Contains(module, StringComparer.OrdinalIgnoreCase))
            .WithMessage("The selected subledger is invalid.")
            .OverridePropertyName("subledger");
    }
}
