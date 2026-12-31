// <copyright file="PlatformTelegramWebhookController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Application.Platform.Notifications;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>The webhook of the Telegram bot; the secret in the address is the credential.</summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/platform/telegram/webhook")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.CommunicationInboundWebhookPolicy)]
public sealed class PlatformTelegramWebhookController(ISender mediator) : ControllerBase
{
    /// <summary>Links the chat that sent "/start" with a pending token; anything else is acknowledged and ignored.</summary>
    /// <param name="secret">The secret of the address.</param>
    /// <param name="body">The update.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200.</returns>
    [HttpPost("{secret:maxlength(256)}", Name = "api.v1.platform.telegram.webhook")]
    [RequestSizeLimit(65536)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Receive(string secret, [FromBody] TelegramUpdateBody body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        var chatId = body.Message?.Chat?.Id?.ToString(CultureInfo.InvariantCulture);
        return ReceiveAsync(new ReceiveTelegramUpdateCommand(secret, body.Message?.Text, chatId), cancellationToken);
    }

    private async Task<IActionResult> ReceiveAsync(ReceiveTelegramUpdateCommand command, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null));
    }
}
