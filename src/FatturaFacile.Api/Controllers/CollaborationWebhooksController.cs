// <copyright file="CollaborationWebhooksController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.CollaborationWorkspace;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.WebUtilities;

namespace FatturaFacile.Api.Controllers;

/// <summary>Public callbacks of Microsoft Teams and Slack, authenticated by the platform and never by a user session.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="security">The callback authentication.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/webhooks/collaboration")]
[AllowAnonymous]
public sealed class CollaborationWebhooksController(ISender mediator, IWorkspaceWebhookSecurity security) : ControllerBase
{
    private const int MaximumBodyBytes = 1024 * 1024;

    /// <summary>Bot Framework activities of Microsoft Teams.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer of the activity.</returns>
    [HttpPost("teams/messages", Name = "collaboration.workspace.webhooks.teams")]
    [EnableRateLimiting(RateLimitingSettings.CollaborationWebhookPolicy)]
    [RequestSizeLimit(MaximumBodyBytes)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = "Authenticated by the Bot Framework token, not by a cookie.")]
    public async Task<IActionResult> Teams(CancellationToken cancellationToken)
    {
        var activity = Parse(Encoding.UTF8.GetString(await ReadBodyAsync(cancellationToken).ConfigureAwait(false)));
        var serviceUrl = activity is { } body && body.TryGetProperty("serviceUrl", out var url) && url.ValueKind == JsonValueKind.String ? url.GetString() : null;
        if (!await security.VerifyTeamsAsync(Request.Headers.Authorization.ToString(), serviceUrl, cancellationToken).ConfigureAwait(false))
        {
            return Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Invalid bearer token.");
        }

        var command = new HandleTeamsActivityCommand(activity!.Value, ClientAddress(), Request.Headers.UserAgent.ToString());
        return Ok(await mediator.Send(command, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>Slack Events API.</summary>
    /// <param name="signature">The signature of the body.</param>
    /// <param name="timestamp">When it was signed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer Slack expects.</returns>
    [HttpPost("slack/events", Name = "collaboration.workspace.webhooks.slack.events")]
    [EnableRateLimiting(RateLimitingSettings.CollaborationWebhookPolicy)]
    [RequestSizeLimit(MaximumBodyBytes)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = "Authenticated by the Slack signature, not by a cookie.")]
    public async Task<IActionResult> SlackEvents(
        [FromHeader(Name = "X-Slack-Signature")] string? signature,
        [FromHeader(Name = "X-Slack-Request-Timestamp")] string? timestamp,
        CancellationToken cancellationToken)
    {
        var bytes = await ReadBodyAsync(cancellationToken).ConfigureAwait(false);
        if (!security.VerifySlack(signature, timestamp, bytes))
        {
            return Unsigned();
        }

        if (Parse(Encoding.UTF8.GetString(bytes)) is not { } payload)
        {
            return BadRequest();
        }

        var answer = await mediator.Send(new HandleSlackEventCommand(payload), cancellationToken).ConfigureAwait(false);
        return Ok(answer);
    }

    /// <summary>Slack interactivity: card buttons and dialog submissions.</summary>
    /// <param name="signature">The signature of the body.</param>
    /// <param name="timestamp">When it was signed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer Slack expects.</returns>
    [HttpPost("slack/interactions", Name = "collaboration.workspace.webhooks.slack.interactions")]
    [RawRequestBody]
    [EnableRateLimiting(RateLimitingSettings.CollaborationWebhookPolicy)]
    [RequestSizeLimit(MaximumBodyBytes)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = "Authenticated by the Slack signature, not by a cookie.")]
    public async Task<IActionResult> SlackInteractions(
        [FromHeader(Name = "X-Slack-Signature")] string? signature,
        [FromHeader(Name = "X-Slack-Request-Timestamp")] string? timestamp,
        CancellationToken cancellationToken)
    {
        var bytes = await ReadBodyAsync(cancellationToken).ConfigureAwait(false);
        if (!security.VerifySlack(signature, timestamp, bytes))
        {
            return Unsigned();
        }

        var form = QueryHelpers.ParseQuery(Encoding.UTF8.GetString(bytes));
        return form.TryGetValue("payload", out var text) && Parse(text.ToString()) is { } payload
            ? Ok(await mediator.Send(new HandleSlackInteractionCommand(payload, ClientAddress(), Request.Headers.UserAgent.ToString()), cancellationToken).ConfigureAwait(false))
            : BadRequest();
    }

    private static JsonElement? Parse(string text)
    {
        try
        {
            using var document = JsonDocument.Parse(text);
            return document.RootElement.ValueKind == JsonValueKind.Object ? document.RootElement.Clone() : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private ObjectResult Unsigned() => Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Invalid signature.");

    private string? ClientAddress() => HttpContext.Connection.RemoteIpAddress?.ToString();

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
