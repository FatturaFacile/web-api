// <copyright file="PaymentGatewayCredentials.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>The credentials of a provider. They are never returned or logged.</summary>
/// <param name="SecretKey">The API key.</param>
/// <param name="WebhookSecret">The secret the webhook calls are signed with.</param>
public sealed record PaymentGatewayCredentials(string? SecretKey, string? WebhookSecret)
{
    /// <summary>Gets a value indicating whether nothing is set.</summary>
    public bool IsEmpty => string.IsNullOrWhiteSpace(SecretKey) && string.IsNullOrWhiteSpace(WebhookSecret);

    /// <inheritdoc/>
    public override string ToString() => nameof(PaymentGatewayCredentials);
}
