// <copyright file="EcommerceWebhookController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Application.Ecommerce.Webhooks;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The notifications of the shops (Laravel "EcommerceWebhookController"). The signature of the platform, computed with the
/// secret of the channel, is the credential: no session, cookie or CSRF token is involved.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/webhooks/ecommerce")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.EcommerceWebhookPolicy)]
public sealed class EcommerceWebhookController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int MaximumBodyBytes = 5 * 1024 * 1024;

    /// <summary>
    /// Imports the orders of a delivery into the tenant owning the channel. A delivery seen before is acknowledged without
    /// being applied again.
    /// </summary>
    /// <param name="channel">The unguessable identifier of the channel.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the outcome.</returns>
    [HttpPost("{channel:guid}", Name = "webhooks.ecommerce")]
    [RequestSizeLimit(MaximumBodyBytes)]
    [ProducesResponseType<ApiResponse<WebhookResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Receive(Guid channel, CancellationToken cancellationToken)
    {
        var headers = Request.Headers.ToDictionary(h => h.Key, h => h.Value.ToString(), StringComparer.OrdinalIgnoreCase);
        var call = new EcommerceWebhookCall(await ReadBodyAsync(cancellationToken).ConfigureAwait(false), headers);
        var result = await mediator.Send(new ProcessEcommerceWebhookCommand(channel, call), cancellationToken).ConfigureAwait(false);
        var message = result.Replayed == true
            ? await messages.TranslateAsync("ecommerce.messages.webhook_replayed", "The notification was already processed.", cancellationToken).ConfigureAwait(false)
            : await messages.TranslateAsync("ecommerce.messages.webhook_processed", "The notification was processed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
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
