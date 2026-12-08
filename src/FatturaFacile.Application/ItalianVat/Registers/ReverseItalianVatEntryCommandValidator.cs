// <copyright file="ReverseItalianVatEntryCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FluentValidation;

namespace FatturaFacile.Application.ItalianVat.Registers;

/// <summary>
/// Validates <see cref="ReverseItalianVatEntryCommand"/>.
/// </summary>
public sealed class ReverseItalianVatEntryCommandValidator : AbstractValidator<ReverseItalianVatEntryCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReverseItalianVatEntryCommandValidator"/> class.
    /// </summary>
    public ReverseItalianVatEntryCommandValidator()
    {
        _ = RuleFor(c => c.EntryDate).NotNull().WithMessage("The entry date field is required.").OverridePropertyName("entry_date");
        _ = RuleFor(c => c.Reason).AtMost(200, "reason").OverridePropertyName("reason");
    }
}
