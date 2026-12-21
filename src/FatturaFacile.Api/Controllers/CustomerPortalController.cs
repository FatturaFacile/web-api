// <copyright file="CustomerPortalController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Portal;
using FatturaFacile.Application.Portal;
using FatturaFacile.Application.Portal.Access;
using FatturaFacile.Application.Portal.Appointments;
using FatturaFacile.Application.Portal.Attachments;
using FatturaFacile.Application.Portal.Documents;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Magic-link customer portal endpoints (Laravel "CustomerPortalController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/portal")]
[Produces("application/json")]
[AllowAnonymous]
public sealed class CustomerPortalController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Authenticates a magic-link token and returns the customer dashboard summary.
    /// </summary>
    /// <param name="token">The customer portal magic-link token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The portal access summary.</returns>
    [HttpGet("access/{token}", Name = "portal.access")]
    [ProducesResponseType<ApiResponse<PortalAccessDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    public async Task<IActionResult> Access(string token, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new GetPortalAccessQuery(token, PortalHttpRequest.IpAddress(HttpContext), PortalHttpRequest.UserAgent(Request)),
            cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("portal.messages.access_initialized", "Portal session initialized successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Lists customer appointments visible on the portal.
    /// </summary>
    /// <param name="token">The customer portal magic-link token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The portal-visible appointments.</returns>
    [HttpGet("appointments/{token}", Name = "portal.appointments.list")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PortalAppointmentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    public async Task<IActionResult> ListAppointments(string token, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new ListPortalAppointmentsQuery(token, PortalHttpRequest.IpAddress(HttpContext), PortalHttpRequest.UserAgent(Request)),
            cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("portal.messages.appointments_retrieved", "Appointments retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Securely downloads an attachment via a customer portal magic-link token.
    /// </summary>
    /// <param name="token">The customer portal magic-link token.</param>
    /// <param name="attachment">The attachment identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The attachment file stream.</returns>
    [HttpGet("attachments/{token}/{attachment:guid}", Name = "portal.attachments.download")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    public async Task<IActionResult> DownloadAttachment(string token, Guid attachment, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(
            new DownloadPortalAttachmentQuery(token, attachment, PortalHttpRequest.IpAddress(HttpContext), PortalHttpRequest.UserAgent(Request)),
            cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>
    /// Lists customer invoices accessible via a magic-link token.
    /// </summary>
    /// <param name="token">The customer portal magic-link token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The paginated invoices or grid column values.</returns>
    [HttpGet("invoices/{token}", Name = "portal.invoices.list")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PortalInvoiceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    public async Task<IActionResult> ListInvoices(string token, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new ListMagicLinkInvoicesQuery(token, GridRequestReader.Read(Request.Query)),
            cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("portal.messages.invoices_retrieved", "Invoices retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Downloads an invoice PDF via a customer portal magic-link token.
    /// </summary>
    /// <param name="token">The customer portal magic-link token.</param>
    /// <param name="id">The invoice identifier.</param>
    /// <param name="inline">Whether to use inline content disposition instead of attachment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invoice PDF file.</returns>
    [HttpGet("invoices/{token}/{id:guid}/pdf", Name = "portal.invoices.pdf")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    public async Task<IActionResult> DownloadInvoicePdf(
        string token,
        Guid id,
        [FromQuery] bool inline = false,
        CancellationToken cancellationToken = default)
    {
        var file = await mediator.Send(
            new DownloadMagicLinkInvoicePdfQuery(token, id, PortalHttpRequest.IpAddress(HttpContext), PortalHttpRequest.UserAgent(Request)),
            cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        if (inline)
        {
            Response.Headers.ContentDisposition = $"inline; filename=\"{file.FileName}\"";
            return File(file.Content.ToArray(), file.ContentType);
        }

        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
