// <copyright file="PagoPaWebhookController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.PagoPa;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The endpoint PagoPA calls to hand a telematic receipt (RT) to a creditor (Laravel "PagoPaWebhookController"). The signature of the body,
/// the HMAC-SHA256 made with the webhook secret of the configuration and sent in the "X-PagoPa-Signature" header, is the credential: no
/// session, cookie or CSRF token is involved.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/webhooks/pagopa")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.PagoPaWebhookPolicy)]
public sealed class PagoPaWebhookController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int MaximumBodyBytes = 2 * 1024 * 1024;
    private const string SignatureHeader = "X-PagoPa-Signature";

    /// <summary>Takes in the receipt of a call; a receipt that was taken in before is acknowledged without being applied again.</summary>
    /// <param name="slug">The unguessable webhook slug of the configuration.</param>
    /// <param name="signature">The "X-PagoPa-Signature" header.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the receipt.</returns>
    [HttpPost("{slug:minlength(16):maxlength(80)}", Name = "webhooks.pagopa")]
    [RequestSizeLimit(MaximumBodyBytes)]
    [ProducesResponseType<ApiResponse<PagoPaRtReceiptDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Receive(string slug, [FromHeader(Name = SignatureHeader)] string? signature, CancellationToken cancellationToken)
    {
        var reader = new StreamReader(Request.Body);
        string body;
        using (reader)
        {
            body = await reader.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
        }

        var result = await mediator.Send(new ProcessPagoPaWebhookCommand(slug, body, signature), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pagopa.message.webhook_processed", "The receipt was processed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
