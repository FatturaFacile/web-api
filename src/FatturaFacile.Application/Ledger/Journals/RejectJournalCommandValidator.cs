// <copyright file="RejectJournalCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Validates <see cref="RejectJournalCommand"/> with the rule of Laravel "RejectJournalEntryRequest": a reason of at most 500 characters.
/// </summary>
public sealed class RejectJournalCommandValidator : AbstractValidator<RejectJournalCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RejectJournalCommandValidator"/> class.
    /// </summary>
    public RejectJournalCommandValidator()
    {
        _ = RuleFor(c => c.Reason)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The reason field is required.")
            .MaximumLength(JournalTypes.DescriptionMaxLength)
            .WithMessage($"The reason field must not be greater than {JournalTypes.DescriptionMaxLength.ToString(CultureInfo.InvariantCulture)} characters.")
            .OverridePropertyName("reason");
    }
}
