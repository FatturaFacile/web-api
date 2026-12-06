// <copyright file="ChangeRecurringJournalStatusCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Validates <see cref="ChangeRecurringJournalStatusCommand"/> with the rule of Laravel "ChangeRecurringJournalStatusRequest".
/// </summary>
public sealed class ChangeRecurringJournalStatusCommandValidator : AbstractValidator<ChangeRecurringJournalStatusCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ChangeRecurringJournalStatusCommandValidator"/> class.
    /// </summary>
    public ChangeRecurringJournalStatusCommandValidator()
    {
        _ = RuleFor(c => c.Status)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The status field is required.")
            .Must(value => RecurringStatuses.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected status is invalid.")
            .OverridePropertyName("status");
    }
}
