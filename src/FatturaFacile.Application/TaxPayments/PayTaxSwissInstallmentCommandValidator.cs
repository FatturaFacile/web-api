// <copyright file="PayTaxSwissInstallmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Validates <see cref="PayTaxSwissInstallmentCommand"/>.</summary>
public sealed class PayTaxSwissInstallmentCommandValidator : AbstractValidator<PayTaxSwissInstallmentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="PayTaxSwissInstallmentCommandValidator"/> class.</summary>
    public PayTaxSwissInstallmentCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(PayTaxSwissInstallmentCommand command, ValidationContext<PayTaxSwissInstallmentCommand> context)
    {
        if (command.InstallmentId is null)
        {
            context.AddFailure("installment_id", "The installment id field is required.");
        }

        if (command.PaidAmount is null)
        {
            context.AddFailure("paid_amount", "The paid amount field is required.");
        }

        TaxPaymentChecks.Amount(context, "paid_amount", command.PaidAmount, positive: true);
        if (command.PaymentDate is null)
        {
            context.AddFailure("payment_date", "The payment date field is required.");
        }

        TaxPaymentChecks.Text(context, "qr_payload", command.QrPayload, 2000);
    }
}
