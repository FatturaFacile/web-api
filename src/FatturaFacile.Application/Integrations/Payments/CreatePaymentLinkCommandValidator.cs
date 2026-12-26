// <copyright file="CreatePaymentLinkCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>Validates <see cref="CreatePaymentLinkCommand"/>.</summary>
public sealed class CreatePaymentLinkCommandValidator : AbstractValidator<CreatePaymentLinkCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreatePaymentLinkCommandValidator"/> class.</summary>
    public CreatePaymentLinkCommandValidator()
    {
        _ = RuleFor(c => c.InvoiceId).NotEmpty().OverridePropertyName("invoice_id");
        _ = RuleFor(c => c.PaymentMethod)
            .Must(m => m is null || PaymentLinkMethods.All.Contains(m, StringComparer.Ordinal))
            .OverridePropertyName("payment_method")
            .WithMessage("Unknown payment method.");
    }
}
