// <copyright file="PublicRfqPortalController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The anonymous RFQ bidding portal: an invited supplier opens, bids on or declines an RFQ with the token of its invitation
/// (no cookie or CSRF token is involved; the token is the credential).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated response messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/public/rfq-portal/{token}")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.RfqPortalPolicy)]
public sealed class PublicRfqPortalController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Opens the bidding view of the invitation.
    /// </summary>
    /// <param name="token">The invitation token.</param>
    /// <param name="locale">The language the supplier asks for.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    [HttpGet("", Name = "public.rfq-portal.show")]
    [ProducesResponseType<ApiResponse<RfqPortalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    public async Task<IActionResult> Show(string token, [FromQuery] string? locale, CancellationToken cancellationToken)
    {
        var view = await mediator.Send(new GetRfqPortalQuery(token, locale), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.rfq_portal_retrieved", "Request for quotation retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(view, message));
    }

    /// <summary>
    /// Downloads an attachment the supplier can see.
    /// </summary>
    /// <param name="token">The invitation token.</param>
    /// <param name="attachmentId">The attachment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("attachments/{attachmentId:guid}", Name = "public.rfq-portal.attachments.download")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    public async Task<IActionResult> Download(string token, Guid attachmentId, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadRfqPortalAttachmentQuery(token, attachmentId), cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>
    /// Saves a draft bid, or submits or revises the bid (multipart or JSON; "lines" may be a JSON string in a form).
    /// </summary>
    /// <param name="token">The invitation token.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored bid.</returns>
    [HttpPost("bid", Name = "public.rfq-portal.bid")]
    [ProducesResponseType<ApiResponse<RfqBidDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SubmitBid(string token, [FromServices] IValidator<SubmitRfqBidCommand> validator, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new VerifyRfqPortalTokenQuery(token), cancellationToken).ConfigureAwait(false);
        var command = await RfqBidPayload.ParseAsync(token, Request, validator, cancellationToken).ConfigureAwait(false);
        var bid = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var key = command.IsFinal ? "procurement.messages.rfq_bid_submitted" : "procurement.messages.rfq_bid_saved";
        var fallback = command.IsFinal ? "Bid submitted successfully" : "Bid draft saved successfully";
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(bid, message));
    }

    /// <summary>
    /// Declines the invitation.
    /// </summary>
    /// <param name="token">The invitation token.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invitation.</returns>
    [HttpPost("decline", Name = "public.rfq-portal.decline")]
    [ProducesResponseType<ApiResponse<RfqInvitationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Decline(string token, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<DeclineRfqInvitationCommand> validator, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new VerifyRfqPortalTokenQuery(token), cancellationToken).ConfigureAwait(false);
        var command = await RfqActionPayload.ParseDeclineAsync(token, body.GetValueOrDefault(), validator, cancellationToken).ConfigureAwait(false);
        var invitation = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.rfq_declined", "Invitation declined successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(invitation, message));
    }
}
