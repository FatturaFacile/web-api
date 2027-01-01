// <copyright file="SupplierSelfServiceRfqsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Portal;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.SupplierPortals;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SupplierPortals;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The requests for quotation of a signed-in supplier. Anonymous for the application: the bearer supplier session is
/// checked in every handler, and only requests the supplier was invited to are found.
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/supplier-self-service/rfqs")]
[Produces("application/json")]
[AllowAnonymous]
public sealed class SupplierSelfServiceRfqsController(ISender mediator) : ControllerBase
{
    /// <summary>The requests the supplier was invited to.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("", Name = "supplier-self-service.rfqs.index")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListOwnRfqsQuery(PortalHttpRequest.BearerToken(Request)), cancellationToken).ConfigureAwait(false)));

    /// <summary>One request with its lines and the own bid.</summary>
    /// <param name="rfqId">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("{rfqId:guid}", Name = "supplier-self-service.rfqs.show")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid rfqId, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetOwnRfqQuery(PortalHttpRequest.BearerToken(Request), rfqId), cancellationToken).ConfigureAwait(false)));

    /// <summary>The tender documents.</summary>
    /// <param name="rfqId">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("{rfqId:guid}/attachments", Name = "supplier-self-service.rfqs.attachments.index")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Attachments(Guid rfqId, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListOwnRfqAttachmentsQuery(PortalHttpRequest.BearerToken(Request), rfqId), cancellationToken).ConfigureAwait(false)));

    /// <summary>Downloads one tender document.</summary>
    /// <param name="rfqId">The request.</param>
    /// <param name="attachmentId">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("{rfqId:guid}/attachments/{attachmentId:guid}/download", Name = "supplier-self-service.rfqs.attachments.download")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid rfqId, Guid attachmentId, CancellationToken cancellationToken)
    {
        var query = new DownloadOwnRfqAttachmentQuery(PortalHttpRequest.BearerToken(Request), rfqId, attachmentId, SupplierPortalHttp.Client(HttpContext));
        var file = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Saves a draft, submits or revises the bid (multipart or JSON; "lines" may be a JSON string in a form).</summary>
    /// <param name="rfqId">The request.</param>
    /// <param name="validator">The bid validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored bid.</returns>
    [HttpPost("{rfqId:guid}/bid", Name = "supplier-self-service.rfqs.bid")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Bid(Guid rfqId, [FromServices] IValidator<SubmitRfqBidCommand> validator, CancellationToken cancellationToken)
    {
        var bid = await RfqBidPayload.ParseAsync(string.Empty, Request, validator, cancellationToken).ConfigureAwait(false);
        var command = new SubmitOwnRfqBidCommand(PortalHttpRequest.BearerToken(Request), rfqId, bid, SupplierPortalHttp.Client(HttpContext));
        return Ok(ApiResponse.Success(await mediator.Send(command, cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Sends a simple quote, once.</summary>
    /// <param name="rfqId">The request.</param>
    /// <param name="input">The quote.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored quote.</returns>
    [HttpPost("{rfqId:guid}/quote", Name = "supplier-self-service.rfqs.quote")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Quote(Guid rfqId, [FromBody] PortalQuoteInput input, CancellationToken cancellationToken)
    {
        var command = new SubmitOwnRfqQuoteCommand(PortalHttpRequest.BearerToken(Request), rfqId, input, SupplierPortalHttp.Client(HttpContext));
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(await mediator.Send(command, cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Declines the invitation.</summary>
    /// <param name="rfqId">The request.</param>
    /// <param name="body">The optional reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("{rfqId:guid}/decline", Name = "supplier-self-service.rfqs.decline")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Decline(Guid rfqId, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, CancellationToken cancellationToken)
    {
        string? reason = null;
        if (body is { ValueKind: JsonValueKind.Object } json
            && (json.TryGetProperty("reason", out var value) || json.TryGetProperty("declined_reason", out value))
            && value.ValueKind == JsonValueKind.String)
        {
            reason = value.GetString();
        }

        var command = new DeclineOwnRfqCommand(PortalHttpRequest.BearerToken(Request), rfqId, reason, SupplierPortalHttp.Client(HttpContext));
        var declined = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(new Dictionary<string, object?>(StringComparer.Ordinal) { ["declined"] = declined }));
    }
}
