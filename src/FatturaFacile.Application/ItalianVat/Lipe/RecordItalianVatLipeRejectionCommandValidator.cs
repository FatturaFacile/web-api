// <copyright file="RecordItalianVatLipeRejectionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FluentValidation;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// Rules of the rejection body.
/// </summary>
public sealed class RecordItalianVatLipeRejectionCommandValidator : AbstractValidator<RecordItalianVatLipeRejectionCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecordItalianVatLipeRejectionCommandValidator"/> class.
    /// </summary>
    public RecordItalianVatLipeRejectionCommandValidator()
    {
        _ = RuleFor(c => c.Reason)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("The reason field is required.")
                .MaximumLength(ItalianVatLipeCommunication.ReasonMaxLength).WithMessage("The reason field must not be greater than 1000 characters.")
                .OverridePropertyName("reason");
    }
}
