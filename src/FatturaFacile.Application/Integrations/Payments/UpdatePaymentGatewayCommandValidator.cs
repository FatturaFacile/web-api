// <copyright file="UpdatePaymentGatewayCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>Validates <see cref="UpdatePaymentGatewayCommand"/>.</summary>
public sealed class UpdatePaymentGatewayCommandValidator : AbstractValidator<UpdatePaymentGatewayCommand>
{
    private const int MaxSecretLength = 255;

    /// <summary>Initializes a new instance of the <see cref="UpdatePaymentGatewayCommandValidator"/> class.</summary>
    /// <param name="resolver">The drivers.</param>
    public UpdatePaymentGatewayCommandValidator(PaymentGatewayResolver resolver)
    {
        ArgumentNullException.ThrowIfNull(resolver);
        _ = RuleFor(c => c.Provider)
            .Must(p => p is not null && resolver.Providers().Contains(p, StringComparer.Ordinal))
            .OverridePropertyName("provider")
            .WithMessage("The payment provider is not available.");
        _ = RuleFor(c => c.Credentials)
            .Must(c => (c?.SecretKey?.Length ?? 0) <= MaxSecretLength && (c?.WebhookSecret?.Length ?? 0) <= MaxSecretLength)
            .OverridePropertyName("credentials")
            .WithMessage("A secret must not be longer than 255 characters.");
        _ = RuleFor(c => c.AllowedPaymentMethods)
            .Must(m => m?.All(v => PaymentLinkMethods.All.Contains(v, StringComparer.Ordinal)) != false)
            .OverridePropertyName("allowed_payment_methods")
            .WithMessage("Unknown payment method.");
    }
}
