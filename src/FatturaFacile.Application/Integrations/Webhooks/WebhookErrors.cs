// <copyright file="WebhookErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>The errors of the webhooks.</summary>
public static class WebhookErrors
{
    /// <summary>The endpoint does not exist in the tenant.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException EndpointNotFound() => new("webhook_endpoint_not_found", "Webhook endpoint not found.", parameters: null);

    /// <summary>The delivery does not exist in the tenant.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException DeliveryNotFound() => new("webhook_delivery_not_found", "Webhook delivery not found.", parameters: null);

    /// <summary>The URL may not be called.</summary>
    /// <param name="message">Why.</param>
    /// <returns>The error.</returns>
    public static RequestValidationException UnsafeUrl(string message) => RequestValidationException.ForField("url", message);
}
