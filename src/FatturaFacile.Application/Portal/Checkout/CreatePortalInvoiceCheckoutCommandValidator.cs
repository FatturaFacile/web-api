// <copyright file="CreatePortalInvoiceCheckoutCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Portal;
using FluentValidation;

namespace FatturaFacile.Application.Portal.Checkout;

/// <summary>
/// Validates <see cref="CreatePortalInvoiceCheckoutCommand"/>.
/// </summary>
public sealed class CreatePortalInvoiceCheckoutCommandValidator : AbstractValidator<CreatePortalInvoiceCheckoutCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreatePortalInvoiceCheckoutCommandValidator"/> class.</summary>
    public CreatePortalInvoiceCheckoutCommandValidator()
    {
        _ = RuleFor(x => x.PaymentMethod)
            .Must(PortalPaymentMethods.IsSupported)
            .When(x => x.PaymentMethod is not null)
            .WithMessage("The selected payment method is invalid.");
    }
}
