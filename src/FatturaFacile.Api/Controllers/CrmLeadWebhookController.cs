// <copyright file="CrmLeadWebhookController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Application.Crm.Intake;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The public addresses that receive leads from forms and advertising platforms. The signature or key of the call is
/// the credential: no session, cookie or CSRF token is involved.
/// </summary>
/// <param name="mediator">The request sender.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/webhooks")]
[AllowAnonymous]
public sealed class CrmLeadWebhookController(ISender mediator) : ControllerBase
{
    private const int MaximumBodyBytes = 256 * 1024;

    /// <summary>Answers the subscription check of a platform on a source.</summary>
    /// <param name="sourceId">The source.</param>
    /// <param name="mode">The mode.</param>
    /// <param name="challenge">The challenge.</param>
    /// <param name="verifyToken">The token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The challenge.</returns>
    [HttpGet("crm/leads/{sourceId:guid}")]
    [EnableRateLimiting(RateLimitingSettings.CrmLeadWebhookPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> VerifySource(
        Guid sourceId,
        [FromQuery(Name = "hub_mode")] string? mode,
        [FromQuery(Name = "hub_challenge")] string? challenge,
        [FromQuery(Name = "hub_verify_token")] string? verifyToken,
        CancellationToken cancellationToken)
    {
        var query = new VerifyCrmSourceSubscriptionQuery(
            sourceId,
            mode ?? Request.Query["hub.mode"],
            challenge ?? Request.Query["hub.challenge"],
            verifyToken ?? Request.Query["hub.verify_token"]);
        return Content(await mediator.Send(query, cancellationToken).ConfigureAwait(false), "text/plain");
    }

    /// <summary>Receives a lead of a source.</summary>
    /// <param name="sourceId">The source.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 for a new lead, 200 for a known one.</returns>
    [HttpPost("crm/leads/{sourceId:guid}")]
    [EnableRateLimiting(RateLimitingSettings.CrmLeadWebhookPolicy)]
    [RequestSizeLimit(MaximumBodyBytes)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ReceiveLead(Guid sourceId, CancellationToken cancellationToken)
    {
        var call = await ReadAsync(cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(new CaptureCrmSourceLeadCommand(sourceId, call), cancellationToken).ConfigureAwait(false);
        return StatusCode(string.Equals(result.Status, "created", StringComparison.Ordinal) ? StatusCodes.Status201Created : StatusCodes.Status200OK, new { data = result });
    }

    /// <summary>Receives the behaviour of a lead.</summary>
    /// <param name="sourceId">The source.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 for a new event, 200 for a repeated one.</returns>
    [HttpPost("crm/leads/{sourceId:guid}/events")]
    [EnableRateLimiting(RateLimitingSettings.CrmLeadWebhookPolicy)]
    [RequestSizeLimit(MaximumBodyBytes)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ReceiveEvent(Guid sourceId, CancellationToken cancellationToken)
    {
        var call = await ReadAsync(cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(new CaptureCrmSourceEventCommand(sourceId, call), cancellationToken).ConfigureAwait(false);
        return StatusCode(result.Created ? StatusCodes.Status201Created : StatusCodes.Status200OK, new { data = result });
    }

    /// <summary>Answers the subscription check of a platform on a web-to-lead address.</summary>
    /// <param name="token">The token of the address.</param>
    /// <param name="mode">The mode.</param>
    /// <param name="challenge">The challenge.</param>
    /// <param name="verifyToken">The token to verify.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The challenge.</returns>
    [HttpGet("leads/{token}")]
    [EnableRateLimiting(RateLimitingSettings.CrmLeadWebhookPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> VerifyEndpoint(
        string token,
        [FromQuery(Name = "hub_mode")] string? mode,
        [FromQuery(Name = "hub_challenge")] string? challenge,
        [FromQuery(Name = "hub_verify_token")] string? verifyToken,
        CancellationToken cancellationToken)
    {
        var query = new VerifyCrmEndpointSubscriptionQuery(
            token,
            mode ?? Request.Query["hub.mode"],
            challenge ?? Request.Query["hub.challenge"],
            verifyToken ?? Request.Query["hub.verify_token"]);
        return Content(await mediator.Send(query, cancellationToken).ConfigureAwait(false), "text/plain");
    }

    /// <summary>Receives a lead of a web-to-lead address.</summary>
    /// <param name="token">The token of the address.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 for a new lead, 200 for a known one.</returns>
    [HttpPost("leads/{token}")]
    [EnableRateLimiting(RateLimitingSettings.CrmLeadWebhookPolicy)]
    [RequestSizeLimit(MaximumBodyBytes)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> ReceiveEndpointLead(string token, CancellationToken cancellationToken)
    {
        var call = await ReadAsync(cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(new CaptureCrmEndpointLeadCommand(token, call), cancellationToken).ConfigureAwait(false);
        return StatusCode(result.Created ? StatusCodes.Status201Created : StatusCodes.Status200OK, result);
    }

    private async Task<CrmIntakeCall> ReadAsync(CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(Request.Body);
        var body = await reader.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
        var headers = Request.Headers.ToDictionary(h => h.Key, h => h.Value.ToString(), StringComparer.OrdinalIgnoreCase);
        return new CrmIntakeCall(body, Request.ContentType, headers);
    }
}
