// <copyright file="PaymentGatewayResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>Finds the driver of a provider. The local stand-in exists only where the host allows it.</summary>
/// <param name="gateways">The registered drivers.</param>
/// <param name="options">The settings.</param>
public sealed class PaymentGatewayResolver(IEnumerable<IPaymentLinkGateway> gateways, IOptions<PaymentGatewayOptions> options)
{
    /// <summary>Gets the providers that can be chosen.</summary>
    /// <returns>The names.</returns>
    public IReadOnlyList<string> Providers() => [.. gateways.Select(g => g.Name).Where(IsAllowed).Order(StringComparer.Ordinal)];

    /// <summary>Finds a driver.</summary>
    /// <param name="provider">The provider name.</param>
    /// <returns>The driver, or null when it is unknown or not available here.</returns>
    public IPaymentLinkGateway? Find(string provider) =>
        IsAllowed(provider) ? gateways.FirstOrDefault(g => string.Equals(g.Name, provider, StringComparison.Ordinal)) : null;

    private bool IsAllowed(string provider) =>
        options.Value.AllowLocalProvider || !string.Equals(provider, PaymentProviders.Local, StringComparison.Ordinal);
}
