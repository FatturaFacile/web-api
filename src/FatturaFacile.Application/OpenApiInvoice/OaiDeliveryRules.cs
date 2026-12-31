// <copyright file="OaiDeliveryRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Tells whether a failed transmission is known not to have reached the service.</summary>
public static class OaiDeliveryRules
{
    private static readonly string[] NotDelivered =
    [
        "token_missing", "integration_disabled", "gateway_unauthorized", "gateway_payment_required",
        "gateway_forbidden", "gateway_not_found", "gateway_rejected", "gateway_rate_limited",
    ];

    /// <summary>
    /// Gets a value indicating whether the service refused the document. After any other failure (timeout, server error,
    /// interruption, conflict) it may hold the document already.
    /// </summary>
    /// <param name="errorCode">The stored error code.</param>
    /// <returns>Whether sending it again cannot create a second document.</returns>
    public static bool WasRefused(string? errorCode) => errorCode is not null && NotDelivered.Contains(errorCode, StringComparer.Ordinal);
}
