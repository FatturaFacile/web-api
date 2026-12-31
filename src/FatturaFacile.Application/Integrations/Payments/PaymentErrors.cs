// <copyright file="PaymentErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>The errors of the online payments.</summary>
public static class PaymentErrors
{
    /// <summary>The link does not exist in the tenant.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException LinkNotFound() => new("payment_link_not_found", "Payment link not found.", parameters: null);

    /// <summary>The tenant of a webhook does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException TenantNotFound() => new("payment_webhook_not_found", "Unknown webhook endpoint.", parameters: null);
}
