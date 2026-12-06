// <copyright file="ReverseJournalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Validates <see cref="ReverseJournalCommand"/> with the rules of Laravel "ReverseJournalEntryRequest".
/// </summary>
public sealed class ReverseJournalCommandValidator : AbstractValidator<ReverseJournalCommand>
{
    /// <summary>
    /// The maximum length of the reason of a reversal.
    /// </summary>
    public const int ReasonMaxLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReverseJournalCommandValidator"/> class.
    /// </summary>
    public ReverseJournalCommandValidator()
    {
        _ = RuleFor(c => c.ReversalDate)
            .NotNull()
            .WithMessage("The reversal date field is required.")
            .OverridePropertyName("reversal_date");
        _ = When(c => c.Reason is not null, () =>
            RuleFor(c => c.Reason)
                .MaximumLength(ReasonMaxLength)
                .WithMessage($"The reason field must not be greater than {ReasonMaxLength.ToString(CultureInfo.InvariantCulture)} characters.")
                .OverridePropertyName("reason"));
    }
}
