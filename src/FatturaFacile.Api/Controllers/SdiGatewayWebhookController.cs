// <copyright file="SdiGatewayWebhookController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sdi.Webhooks;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The endpoint registered on an SDI API provider (Laravel "SdiGatewayWebhookController"). The tenant secret is the
/// credential: no session, cookie or CSRF token is involved.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/webhooks/sdi/gateways")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.SdiWebhookPolicy)]
public sealed class SdiGatewayWebhookController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int MaximumBodyBytes = 1024 * 1024;
    private const string BearerPrefix = "Bearer ";
    private const string SignatureHeader = "Invoicetronic-Signature";

    /// <summary>
    /// Wakes up the read of the channel of a tenant. The payload is neither trusted nor parsed.
    /// </summary>
    /// <param name="tenant">The tenant.</param>
    /// <param name="token">The tenant secret, for providers that cannot sign.</param>
    /// <param name="authorization">The "Authorization" header.</param>
    /// <param name="signature">The "Invoicetronic-Signature" header.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>202 for a verified call.</returns>
    [HttpPost("{tenant:guid}", Name = "sdi.gateway-webhook")]
    [RequestSizeLimit(MaximumBodyBytes)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Receive(
        Guid tenant,
        [FromQuery] string? token,
        [FromHeader(Name = "Authorization")] string? authorization,
        [FromHeader(Name = SignatureHeader)] string? signature,
        CancellationToken cancellationToken)
    {
        var body = await ReadBodyAsync(cancellationToken).ConfigureAwait(false);
        var bearer = authorization?.StartsWith(BearerPrefix, StringComparison.OrdinalIgnoreCase) == true ? authorization[BearerPrefix.Length..].Trim() : null;
        var call = new SdiWebhookCall(token, bearer, signature, body);
        _ = await mediator.Send(new ReceiveSdiGatewayWebhookCommand(tenant, call), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sdi.messages.poll_queued", "SDI channel read queued", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status202Accepted, ApiResponse.Success<object>(data: null, message));
    }

    private async Task<byte[]> ReadBodyAsync(CancellationToken cancellationToken)
    {
        var buffer = new MemoryStream();
        await using (buffer.ConfigureAwait(false))
        {
            await Request.Body.CopyToAsync(buffer, cancellationToken).ConfigureAwait(false);
            return buffer.ToArray();
        }
    }
}
