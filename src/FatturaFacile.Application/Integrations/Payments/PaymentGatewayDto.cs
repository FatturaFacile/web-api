// <copyright file="PaymentGatewayDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>The gateway settings as shown: never the credentials.</summary>
/// <param name="Provider">The provider.</param>
/// <param name="HasCredentials">Whether credentials are stored.</param>
/// <param name="AllowedPaymentMethods">The methods offered; null offers all.</param>
[SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "Returned as text.")]
public sealed record PaymentGatewayDto(string Provider, bool HasCredentials, IReadOnlyList<string>? AllowedPaymentMethods)
{
    /// <summary>Gets the address the provider calls; filled by the host.</summary>
    public string? WebhookUrl { get; init; }
}
