// <copyright file="AssociationPaymentCallbackController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Associations.Payments;
using FatturaFacile.Application.Integrations.Payments;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>Where the online payment provider confirms the payment of a fee. The signature of the body is the credential.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/association-payments/callback")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.AssociationPaymentPolicy)]
public sealed class AssociationPaymentCallbackController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int MaximumBodyBytes = 1024 * 1024;

    /// <summary>Takes in the outcome of an online payment; a repeated call changes nothing.</summary>
    /// <param name="signature">The signature of the body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The status of the payment link.</returns>
    [HttpPost("", Name = "associations.payments.callback")]
    [RequestSizeLimit(MaximumBodyBytes)]
    [ProducesResponseType<ApiResponse<PaymentCallbackResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = "Signed server-to-server call without cookies.")]
    public async Task<IActionResult> Callback(
        [FromHeader(Name = LocalPaymentLinkGateway.SignatureHeader)] string? signature,
        CancellationToken cancellationToken)
    {
        string body;
        using (var reader = new StreamReader(Request.Body))
        {
            body = await reader.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
        }

        var result = await mediator.Send(new HandlePaymentCallbackCommand(body, signature), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.payment_callback_received", "Notification received", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
