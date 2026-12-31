// <copyright file="PortalSupportController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Portal;
using FatturaFacile.Application.Portal;
using FatturaFacile.Application.Portal.Tickets;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Session-authenticated support ticket endpoints for the customer portal (Laravel "PortalSupportController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/portal/tickets")]
[Produces("application/json")]
[AllowAnonymous]
public sealed class PortalSupportController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists support tickets belonging to the signed-in customer.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The customer support tickets.</returns>
    [HttpGet(Name = "portal.session.tickets.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PortalTicketDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new ListPortalSessionTicketsQuery(PortalHttpRequest.BearerToken(Request)),
            cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("portal.messages.tickets_retrieved", "Support tickets retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Opens a new support ticket for the signed-in customer using a JSON payload.
    /// </summary>
    /// <param name="payload">The ticket payload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created support ticket.</returns>
    /// <remarks>First of the two actions of the route: without a content type both match, and this one answers 415.</remarks>
    [HttpPost(Name = "portal.session.tickets.store", Order = -1)]
    [Consumes("application/json")]
    [ProducesResponseType<ApiResponse<PortalTicketDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] StorePortalTicketPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new CreatePortalSessionTicketCommand(
                PortalHttpRequest.BearerToken(Request),
                payload?.Kind ?? string.Empty,
                payload?.Subject ?? string.Empty,
                payload?.Description ?? string.Empty,
                payload?.InvoiceId,
                payload?.OrderId,
                payload?.DdtId,
                Attachments: null,
                PortalHttpRequest.IpAddress(HttpContext),
                PortalHttpRequest.UserAgent(Request)),
            cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("portal.messages.ticket_created", "Support request submitted successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Opens a new support ticket for the signed-in customer using multipart/form-data with optional attachments.
    /// </summary>
    /// <param name="form">The multipart form payload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created support ticket.</returns>
    [HttpPost(Name = "portal.session.tickets.store.multipart")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<PortalTicketDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> StoreMultipart([FromForm] StorePortalTicketForm form, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(form);
        return StoreMultipartCoreAsync(form, cancellationToken);
    }

    private async Task<IActionResult> StoreMultipartCoreAsync(StorePortalTicketForm form, CancellationToken cancellationToken)
    {
        var attachments = await PortalHttpRequest.ReadAttachmentsAsync(form.Attachments, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(
            new CreatePortalSessionTicketCommand(
                PortalHttpRequest.BearerToken(Request),
                form.Kind ?? string.Empty,
                form.Subject ?? string.Empty,
                form.Description ?? string.Empty,
                form.InvoiceId,
                form.OrderId,
                form.DdtId,
                attachments,
                PortalHttpRequest.IpAddress(HttpContext),
                PortalHttpRequest.UserAgent(Request)),
            cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("portal.messages.ticket_created", "Support request submitted successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}
