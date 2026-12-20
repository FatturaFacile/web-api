// <copyright file="PortalDocumentController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Portal;
using FatturaFacile.Application.Portal;
using FatturaFacile.Application.Portal.Documents;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Session-authenticated document endpoints for the customer portal (Laravel "PortalDocumentController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/portal")]
[Produces("application/json")]
[AllowAnonymous]
public sealed class PortalDocumentController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists delivery notes belonging to the signed-in customer.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The paginated delivery notes or grid column values.</returns>
    [HttpGet("delivery-notes", Name = "portal.session.delivery-notes.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PortalDeliveryNoteDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> DeliveryNotes(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new ListPortalDeliveryNotesQuery(PortalHttpRequest.BearerToken(Request), GridRequestReader.Read(Request.Query)),
            cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("portal.messages.delivery_notes_retrieved", "Delivery notes retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Downloads the PDF of a delivery note belonging to the signed-in customer.
    /// </summary>
    /// <param name="id">The delivery note identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF file.</returns>
    [HttpGet("delivery-notes/{id:guid}/pdf", Name = "portal.session.delivery-notes.pdf")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeliveryNotePdf(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(
            new DownloadPortalDeliveryNotePdfQuery(
                PortalHttpRequest.BearerToken(Request),
                id,
                PortalHttpRequest.IpAddress(HttpContext),
                PortalHttpRequest.UserAgent(Request)),
            cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>
    /// Lists invoices belonging to the signed-in customer (proformas excluded).
    /// </summary>
    /// <param name="paymentStatus">Optional payment status filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The paginated invoices or grid column values.</returns>
    [HttpGet("invoices", Name = "portal.session.invoices.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PortalInvoiceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Invoices([FromQuery(Name = "payment_status")] string? paymentStatus, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new ListPortalInvoicesQuery(PortalHttpRequest.BearerToken(Request), GridRequestReader.Read(Request.Query), paymentStatus),
            cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("portal.messages.invoices_retrieved", "Invoices retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Gets a single invoice belonging to the signed-in customer.
    /// </summary>
    /// <param name="id">The invoice identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invoice.</returns>
    [HttpGet("invoices/{id:guid}", Name = "portal.session.invoices.show")]
    [ProducesResponseType<ApiResponse<PortalInvoiceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ShowInvoice(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await mediator.Send(
            new GetPortalInvoiceQuery(PortalHttpRequest.BearerToken(Request), id),
            cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("portal.messages.invoice_retrieved", "Invoice retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(invoice, message));
    }
}
