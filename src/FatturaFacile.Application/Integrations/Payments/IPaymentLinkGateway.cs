// <copyright file="IPaymentLinkGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>An online payment provider. A driver knows nothing of the document being paid.</summary>
public interface IPaymentLinkGateway
{
    /// <summary>Gets the provider name.</summary>
    public string Name { get; }

    /// <summary>Gets the payment methods the driver can open a page for.</summary>
    public IReadOnlyList<string> SupportedMethods { get; }

    /// <summary>Asks the provider for a hosted payment page; no card data reaches this application.</summary>
    /// <param name="request">What to collect.</param>
    /// <param name="credentials">The credentials of the tenant.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The page.</returns>
    /// <exception cref="PaymentGatewayException">The provider refuses or cannot be reached.</exception>
    public Task<PaymentGatewayPage> CreatePageAsync(PaymentGatewayRequest request, PaymentGatewayCredentials credentials, CancellationToken cancellationToken);

    /// <summary>Reads a webhook call after checking that it comes from the provider.</summary>
    /// <param name="body">The raw body.</param>
    /// <param name="signature">The value of the signature header.</param>
    /// <param name="credentials">The credentials of the tenant.</param>
    /// <returns>The confirmation, or null for a call that does not concern the outcome of a payment.</returns>
    /// <exception cref="PaymentGatewayException">The signature is missing, wrong or too old.</exception>
    public PaymentConfirmation? ReadWebhook(string body, string? signature, PaymentGatewayCredentials credentials);
}
