// <copyright file="OmnichannelWebhooksController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.OmnichannelMessaging;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.OmnichannelMessaging;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Api.Controllers;

/// <summary>The anonymous addresses the providers call, and the temporary document download they fetch.</summary>
/// <param name="mediator">The request sender.</param>
/// <param name="options">The deployment settings.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/webhooks/omnichannel")]
[AllowAnonymous]
public sealed class OmnichannelWebhooksController(ISender mediator, IOptions<OmnichannelOptions> options, ResourceMessages messages) : ControllerBase
{
    private const int MaximumBodyBytes = 1024 * 1024;

    /// <summary>Answers the subscription check of Meta.</summary>
    /// <param name="accountId">The account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The challenge as text, or 403.</returns>
    [HttpGet("whatsapp/{accountId:guid}", Name = "webhooks.omnichannel.verify")]
    [EnableRateLimiting(RateLimitingSettings.OmnichannelWebhookPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Verify(Guid accountId, CancellationToken cancellationToken)
    {
        var granted = await mediator.Send(new VerifyOmniWebhookQuery(accountId, Hub("mode"), Hub("verify_token")), cancellationToken).ConfigureAwait(false);
        return granted
            ? Content(Hub("challenge") ?? string.Empty, "text/plain")
            : new ContentResult { StatusCode = StatusCodes.Status403Forbidden, Content = "Forbidden", ContentType = "text/plain" };
    }

    /// <summary>Receives delivery receipts, incoming messages and button taps.</summary>
    /// <param name="channel">whatsapp, telegram or sms.</param>
    /// <param name="accountId">The account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What was applied.</returns>
    [HttpPost("{channel:regex(^(whatsapp|telegram|sms)$)}/{accountId:guid}", Name = "webhooks.omnichannel.receive")]
    [EnableRateLimiting(RateLimitingSettings.OmnichannelWebhookPolicy)]
    [RequestSizeLimit(MaximumBodyBytes)]
    [ProducesResponseType<ApiResponse<OmniWebhookResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = "Authenticated by the signature of the provider, not by a cookie.")]
    public async Task<IActionResult> Receive(string channel, Guid accountId, CancellationToken cancellationToken)
    {
        var publicBase = OmnichannelRoutes.PublicBase(options.Value.PublicBaseUrl, Request);
        var call = new OmniWebhookCall(
            await ReadBodyAsync(cancellationToken).ConfigureAwait(false),
            Request.Headers.ToDictionary(h => h.Key, h => h.Value.ToString(), StringComparer.OrdinalIgnoreCase),
            publicBase.AbsoluteUri.TrimEnd('/') + Request.Path + Request.QueryString,
            publicBase);
        var result = await mediator.Send(new ReceiveOmniWebhookCommand(channel, accountId, call), cancellationToken).ConfigureAwait(false);
        switch (result.Outcome)
        {
            case OmniWebhookOutcomes.UnknownAccount:
                return NotFound();
            case OmniWebhookOutcomes.InvalidSignature:
                return Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Invalid signature.");
            default:
                var message = await messages.TranslateAsync("omnichannel.messages.webhook_received", "Callback received.", cancellationToken).ConfigureAwait(false);
                return Ok(ApiResponse.Success(new OmniWebhookResponse(result.Processed, result.Duplicate), message));
        }
    }

    /// <summary>Serves the PDF of a message to whoever holds its temporary address.</summary>
    /// <param name="id">The message.</param>
    /// <param name="token">The token of the address.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF, or 404.</returns>
    [HttpGet("media/{id:guid}", Name = "webhooks.omnichannel.media")]
    [EnableRateLimiting(RateLimitingSettings.OmnichannelMediaPolicy)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "application/pdf")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Media(Guid id, [FromQuery] string? token, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetOmniMediaQuery(id, token), cancellationToken).ConfigureAwait(false);
        return file is null ? NotFound() : File(file.Content, "application/pdf", file.FileName);
    }

    private string? Hub(string name)
    {
        var value = Request.Query["hub." + name].ToString();
        if (value.Length == 0)
        {
            value = Request.Query["hub_" + name].ToString();
        }

        return value.Length == 0 ? null : value;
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
