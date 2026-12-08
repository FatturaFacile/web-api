// <copyright file="RecordItalianVatF24PaymentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FluentValidation;

namespace FatturaFacile.Application.ItalianVat.F24;

/// <summary>
/// Validates <see cref="RecordItalianVatF24PaymentCommand"/>.
/// </summary>
public sealed class RecordItalianVatF24PaymentCommandValidator : AbstractValidator<RecordItalianVatF24PaymentCommand>
{
    private const decimal MaxAmount = 9_999_999_999_999.99m;

    /// <summary>Initializes a new instance of the <see cref="RecordItalianVatF24PaymentCommandValidator"/> class.</summary>
    public RecordItalianVatF24PaymentCommandValidator()
    {
        _ = RuleFor(c => c.Amount)
            .Cascade(CascadeMode.Stop)
            .NotNull().WithMessage("The amount field is required.")
            .GreaterThan(0m).WithMessage("The amount field must be greater than 0.")
            .LessThanOrEqualTo(MaxAmount).WithMessage("The amount field is too large.")
            .OverridePropertyName("amount");
        _ = RuleFor(c => c.PaidAt).NotNull().WithMessage("The paid at field is required.").OverridePropertyName("paid_at");
        _ = RuleFor(c => c.Reference)
            .MaximumLength(ItalianVatF24Payment.ReferenceMaxLength).WithMessage("The reference field must not be greater than 40 characters.")
            .OverridePropertyName("reference");
    }
}
