// <copyright file="PayTaxVstDeclarationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TaxPayments;
using FluentValidation;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Validates <see cref="PayTaxVstDeclarationCommand"/>.</summary>
public sealed class PayTaxVstDeclarationCommandValidator : AbstractValidator<PayTaxVstDeclarationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="PayTaxVstDeclarationCommandValidator"/> class.</summary>
    public PayTaxVstDeclarationCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(PayTaxVstDeclarationCommand command, ValidationContext<PayTaxVstDeclarationCommand> context)
    {
        if (command.PaidOn is null)
        {
            context.AddFailure("paid_on", "The paid on field is required.");
        }

        if (command.Amount is null)
        {
            context.AddFailure("amount", "The amount field is required.");
        }

        TaxPaymentChecks.Amount(context, "amount", command.Amount, positive: true);
        TaxPaymentChecks.Text(context, "payment_reference", command.PaymentReference, 80);
    }
}
