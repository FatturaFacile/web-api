// <copyright file="PaymentLinkWebhookController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Integrations.Payments;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The endpoint the payment provider of a tenant calls. The signature of the raw body, checked with the secret of that tenant,
/// is the credential: no session, cookie or CSRF token is involved.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/webhooks/payment-links")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.PaymentLinkWebhookPolicy)]
public sealed class PaymentLinkWebhookController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int MaximumBodyBytes = 1024 * 1024;

    /// <summary>Takes in a confirmation; an event that was taken in before is acknowledged without being applied again.</summary>
    /// <param name="tenant">The tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 when accepted, 400 for a bad signature.</returns>
    [HttpPost("{tenant:guid}", Name = "payment-links.webhook")]
    [RequestSizeLimit(MaximumBodyBytes)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = "Signed server-to-server call without cookies.")]
    public async Task<IActionResult> Receive(Guid tenant, CancellationToken cancellationToken)
    {
        string body;
        using (var reader = new StreamReader(Request.Body))
        {
            body = await reader.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
        }

        var signatures = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var name in (string[])[LocalPaymentLinkGateway.SignatureHeader, PaymentSignatureHeaders.Stripe])
        {
            if (Request.Headers.TryGetValue(name, out var value))
            {
                signatures[name] = value.ToString();
            }
        }

        try
        {
            _ = await mediator.Send(new ProcessPaymentWebhookCommand(tenant, body, signatures), cancellationToken).ConfigureAwait(false);
        }
        catch (PaymentGatewayException exception)
        {
            return Problem(detail: exception.Message, statusCode: StatusCodes.Status400BadRequest);
        }

        var message = await messages.TranslateAsync("integrations.messages.payment_webhook_received", "Notification received.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }
}
