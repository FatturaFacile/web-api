// <copyright file="ArubaWebhookController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.ArubaEInvoicing;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.ArubaEInvoicing;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The endpoints Aruba calls to push events to a company. The webhook secret of the company, sent in the "X-Aruba-Webhook-Secret" header
/// (or as a bearer token, or as the "token" query parameter), is the credential: no session, cookie or CSRF token is involved.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/webhooks/aruba")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.ArubaWebhookPolicy)]
public sealed class ArubaWebhookController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int MaximumBodyBytes = 8 * 1024 * 1024;
    private const string BearerPrefix = "Bearer ";
    private const string SecretHeader = "X-Aruba-Webhook-Secret";

    /// <summary>Receives an event of Aruba: a received invoice, a notification, a new state or the used space. A repeated call is acknowledged without being applied again.</summary>
    /// <param name="endpoint">"createInvoice", "createNotification", "updateInvoiceStatus" or "updateUsage".</param>
    /// <param name="token">The webhook secret, for callers that cannot send a header.</param>
    /// <param name="secretHeader">The "X-Aruba-Webhook-Secret" header.</param>
    /// <param name="authorization">The "Authorization" header.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the state of the call.</returns>
    [HttpPost("{endpoint}", Name = "aruba.webhook")]
    [RequestSizeLimit(MaximumBodyBytes)]
    [ProducesResponseType<ApiResponse<ArubaWebhookResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Receive(
        string endpoint,
        [FromQuery] string? token,
        [FromHeader(Name = SecretHeader)] string? secretHeader,
        [FromHeader(Name = "Authorization")] string? authorization,
        CancellationToken cancellationToken)
    {
        if (!ArubaWebhookEndpoints.IsKnown(endpoint))
        {
            return NotFound();
        }

        var body = await ReadBodyAsync(cancellationToken).ConfigureAwait(false);
        var bearer = authorization?.StartsWith(BearerPrefix, StringComparison.OrdinalIgnoreCase) == true ? authorization[BearerPrefix.Length..].Trim() : null;
        var secret = secretHeader ?? bearer ?? token;
        var headers = new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["User-Agent"] = Request.Headers.UserAgent.ToString(),
            ["Content-Type"] = Request.ContentType,
        };
        var call = new ArubaWebhookCall(secret, body, ArubaPayload.WebhookFields(body), headers, HttpContext.Connection.RemoteIpAddress?.ToString());
        var result = await mediator.Send(new ProcessArubaWebhookCommand(endpoint, call), cancellationToken).ConfigureAwait(false);
        var message = result.Duplicate
            ? await messages.TranslateAsync("aruba.message.webhook_duplicate", "Webhook call already processed.", cancellationToken).ConfigureAwait(false)
            : await messages.TranslateAsync("aruba.message.webhook_accepted", "Webhook call accepted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<string> ReadBodyAsync(CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(Request.Body);
        return await reader.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
    }
}
