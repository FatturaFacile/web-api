// <copyright file="AttachTaxSwissQrBillCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Validates <see cref="AttachTaxSwissQrBillCommand"/>.</summary>
public sealed class AttachTaxSwissQrBillCommandValidator : AbstractValidator<AttachTaxSwissQrBillCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AttachTaxSwissQrBillCommandValidator"/> class.</summary>
    public AttachTaxSwissQrBillCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) => TaxPaymentChecks.Text(context, "qr_payload", command.QrPayload, 2000, required: true));
    }
}
