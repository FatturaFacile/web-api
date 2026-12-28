// <copyright file="CommunicationWebhooksController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Communication;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The public webhook of an inbound e-mail provider. The HMAC-SHA256 of "timestamp.body", sent in "X-Signature" with the
/// time in "X-Timestamp" and made with the inbound secret of the e-mail channel, is the credential.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/webhooks/communication")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.CommunicationInboundWebhookPolicy)]
public sealed class CommunicationWebhooksController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int MaximumBodyBytes = 1024 * 1024;

    /// <summary>Records an inbound e-mail in the conversation of its sender.</summary>
    /// <param name="channel">The e-mail channel configuration of the company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the stored message.</returns>
    [HttpPost("email/{channel:guid}", Name = "webhooks.communication.email")]
    [RequestSizeLimit(MaximumBodyBytes)]
    [ProducesResponseType<ApiResponse<ConversationMessageDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "The route is public and the HMAC of the body is the credential.")]
    public async Task<IActionResult> Email(Guid channel, CancellationToken cancellationToken)
    {
        var body = new MemoryStream();
        await using (body.ConfigureAwait(false))
        {
            await Request.Body.CopyToAsync(body, cancellationToken).ConfigureAwait(false);
            var command = new ReceiveInboundEmailCommand(channel, body.ToArray(), Header("X-Timestamp"), Header("X-Signature"));
            var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
            if (string.Equals(result.Outcome, InboundEmailOutcomes.UnknownChannel, StringComparison.Ordinal))
            {
                return await RefuseAsync(StatusCodes.Status404NotFound, "communication.messages.webhook_unknown_channel", "Unknown channel.", cancellationToken).ConfigureAwait(false);
            }

            if (string.Equals(result.Outcome, InboundEmailOutcomes.InvalidSignature, StringComparison.Ordinal))
            {
                return await RefuseAsync(StatusCodes.Status401Unauthorized, "communication.messages.webhook_invalid_signature", "Invalid signature.", cancellationToken).ConfigureAwait(false);
            }

            var message = await messages.TranslateAsync("communication.messages.message_received", "Message recorded.", cancellationToken).ConfigureAwait(false);
            return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result.Message, message));
        }
    }

    private async Task<IActionResult> RefuseAsync(int status, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Problem(detail: message, statusCode: status);
    }

    private string? Header(string name)
    {
        var value = Request.Headers[name].ToString();
        return value.Length == 0 ? null : value;
    }
}
