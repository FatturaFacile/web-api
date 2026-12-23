// <copyright file="EbillHubWebhookController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.PagoPaEbillHub;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SwissEbill.Webhooks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The endpoint the eBill networks call to report what happened to the invoices of a biller (Laravel "EbillHubWebhookController"). The
/// signature of the body, the HMAC-SHA256 made with the webhook secret of the biller and sent in the "X-Ebill-Signature" header (with the
/// "X-Ebill-Timestamp" header when the sender signs the time), is the credential: no session, cookie or CSRF token is involved.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/webhooks/ebill-hub")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.EbillHubWebhookPolicy)]
public sealed class EbillHubWebhookController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int MaximumBodyBytes = 1024 * 1024;
    private const string SignatureHeader = "X-Ebill-Signature";
    private const string TimestampHeader = "X-Ebill-Timestamp";

    /// <summary>Applies the notifications of a call to the transmissions of the biller owning the address; a repeated notification is acknowledged and applied once.</summary>
    /// <param name="slug">The unguessable webhook slug of the biller.</param>
    /// <param name="signature">The "X-Ebill-Signature" header.</param>
    /// <param name="timestamp">The "X-Ebill-Timestamp" header.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the outcome of every notification.</returns>
    [HttpPost("{slug:minlength(16):maxlength(80)}", Name = "webhooks.ebill-hub")]
    [RequestSizeLimit(MaximumBodyBytes)]
    [ProducesResponseType<ApiResponse<EbillWebhookResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Receive(
        string slug,
        [FromHeader(Name = SignatureHeader)] string? signature,
        [FromHeader(Name = TimestampHeader)] string? timestamp,
        CancellationToken cancellationToken)
    {
        var buffer = new MemoryStream();
        await using (buffer.ConfigureAwait(false))
        {
            await Request.Body.CopyToAsync(buffer, cancellationToken).ConfigureAwait(false);
            var call = new EbillWebhookCall(buffer.ToArray()) { Signature = signature, Timestamp = timestamp };
            var result = await mediator.Send(new ProcessEbillHubWebhookCommand(slug, call), cancellationToken).ConfigureAwait(false);
            var message = await messages.TranslateAsync("ebill_hub.message.webhook_processed", "The notifications were processed.", cancellationToken).ConfigureAwait(false);
            return Ok(ApiResponse.Success(result, message));
        }
    }
}
