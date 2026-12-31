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
using FatturaFacile.Application.Portal.ServiceReports;
using FatturaFacile.Application.Portal.Tickets;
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

    /// <summary>
    /// Gets a quote via a customer portal magic-link token.
    /// </summary>
    /// <param name="token">The customer portal magic-link token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quote details.</returns>
    [HttpGet("quotes/{token}", Name = "portal.quotes.show")]
    [ProducesResponseType<ApiResponse<PortalQuoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    public async Task<IActionResult> ShowQuote(string token, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new GetMagicLinkQuoteQuery(token, PortalHttpRequest.IpAddress(HttpContext), PortalHttpRequest.UserAgent(Request)),
            cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("portal.messages.quote_retrieved", "Quote retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Approves and signs a quote via a customer portal magic-link token.
    /// </summary>
    /// <param name="token">The customer portal magic-link token.</param>
    /// <param name="payload">The approval payload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated quote.</returns>
    [HttpPost("quotes/{token}/approve", Name = "portal.quotes.approve")]
    [ProducesResponseType<ApiResponse<PortalQuoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ApproveQuote(string token, [FromBody] ApprovePortalQuotePayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new ApproveMagicLinkQuoteCommand(
                token,
                payload?.SignerName ?? string.Empty,
                payload?.SignatureData,
                payload?.Notes,
                PortalHttpRequest.IpAddress(HttpContext),
                PortalHttpRequest.UserAgent(Request)),
            cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("portal.messages.quote_accepted", "Quote accepted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Downloads a quote PDF via a customer portal magic-link token.
    /// </summary>
    /// <param name="token">The customer portal magic-link token.</param>
    /// <param name="inline">Whether to use inline content disposition instead of attachment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quote PDF file.</returns>
    [HttpGet("quotes/{token}/pdf", Name = "portal.quotes.pdf")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    public async Task<IActionResult> DownloadQuotePdf(
        string token,
        [FromQuery] bool inline = false,
        CancellationToken cancellationToken = default)
    {
        var file = await mediator.Send(
            new DownloadMagicLinkQuotePdfQuery(token, PortalHttpRequest.IpAddress(HttpContext), PortalHttpRequest.UserAgent(Request)),
            cancellationToken).ConfigureAwait(false);
        return PdfFileResult(file, inline);
    }

    /// <summary>
    /// Rejects a quote via a customer portal magic-link token.
    /// </summary>
    /// <param name="token">The customer portal magic-link token.</param>
    /// <param name="payload">The optional rejection reason payload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated quote.</returns>
    [HttpPost("quotes/{token}/reject", Name = "portal.quotes.reject")]
    [ProducesResponseType<ApiResponse<PortalQuoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RejectQuote(string token, [FromBody] RejectPortalQuotePayload? payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new RejectMagicLinkQuoteCommand(
                token,
                payload?.Reason,
                PortalHttpRequest.IpAddress(HttpContext),
                PortalHttpRequest.UserAgent(Request)),
            cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("portal.messages.quote_rejected", "Quote rejected successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Lists customer service reports visible on the portal.
    /// </summary>
    /// <param name="token">The customer portal magic-link token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The paginated service reports or grid column values.</returns>
    [HttpGet("service-reports/{token}", Name = "portal.service-reports.list")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PortalServiceReportDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    public async Task<IActionResult> ListServiceReports(string token, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new ListPortalServiceReportsQuery(token, GridRequestReader.Read(Request.Query)),
            cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("portal.messages.service_reports_retrieved", "Service reports retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Downloads a service report PDF via a customer portal magic-link token.
    /// </summary>
    /// <param name="token">The customer portal magic-link token.</param>
    /// <param name="id">The service report identifier.</param>
    /// <param name="inline">Whether to use inline content disposition instead of attachment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The service report PDF file.</returns>
    [HttpGet("service-reports/{token}/{id:guid}/pdf", Name = "portal.service-reports.pdf")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    public async Task<IActionResult> DownloadServiceReportPdf(
        string token,
        Guid id,
        [FromQuery] bool inline = false,
        CancellationToken cancellationToken = default)
    {
        var file = await mediator.Send(
            new DownloadPortalServiceReportPdfQuery(token, id, PortalHttpRequest.IpAddress(HttpContext), PortalHttpRequest.UserAgent(Request)),
            cancellationToken).ConfigureAwait(false);
        return PdfFileResult(file, inline);
    }

    /// <summary>
    /// Lists customer support tickets accessible via a magic-link token.
    /// </summary>
    /// <param name="token">The customer portal magic-link token.</param>
    /// <param name="page">The 1-based page number.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The paginated support tickets.</returns>
    [HttpGet("tickets/{token}", Name = "portal.tickets.list")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PortalTicketDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    public async Task<IActionResult> ListTickets(string token, [FromQuery] int page = 1, CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(new ListMagicLinkTicketsQuery(token, page), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("portal.messages.tickets_retrieved", "Support tickets retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result, message));
    }

    /// <summary>
    /// Posts a customer reply to a support ticket via a magic-link token using a JSON payload.
    /// </summary>
    /// <param name="token">The customer portal magic-link token.</param>
    /// <param name="ticketId">The target ticket identifier.</param>
    /// <param name="payload">The reply payload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created reply metadata.</returns>
    /// <remarks>First of the two actions of the route: without a content type both match, and this one answers 415.</remarks>
    [HttpPost("tickets/{token}/reply/{ticketId:guid}", Name = "portal.tickets.reply", Order = -1)]
    [Consumes("application/json")]
    [ProducesResponseType<ApiResponse<PortalTicketReplyDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ReplyTicket(
        string token,
        Guid ticketId,
        [FromBody] ReplyPortalTicketPayload payload,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new ReplyMagicLinkTicketCommand(
                token,
                ticketId,
                payload?.Message ?? string.Empty,
                payload?.AuthorName,
                Attachments: null,
                PortalHttpRequest.IpAddress(HttpContext),
                PortalHttpRequest.UserAgent(Request)),
            cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("portal.messages.ticket_replied", "Reply posted successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Posts a customer reply to a support ticket via a magic-link token using multipart/form-data with optional attachments.
    /// </summary>
    /// <param name="token">The customer portal magic-link token.</param>
    /// <param name="ticketId">The target ticket identifier.</param>
    /// <param name="form">The multipart form payload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created reply metadata.</returns>
    [HttpPost("tickets/{token}/reply/{ticketId:guid}", Name = "portal.tickets.reply.multipart")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<PortalTicketReplyDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> ReplyTicketMultipart(
        string token,
        Guid ticketId,
        [FromForm] ReplyPortalTicketForm form,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(form);
        return ReplyTicketMultipartCoreAsync(token, ticketId, form, cancellationToken);
    }

    private async Task<IActionResult> ReplyTicketMultipartCoreAsync(
        string token,
        Guid ticketId,
        ReplyPortalTicketForm form,
        CancellationToken cancellationToken)
    {
        var attachments = await PortalHttpRequest.ReadAttachmentsAsync(form.Attachments, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(
            new ReplyMagicLinkTicketCommand(
                token,
                ticketId,
                form.Message ?? string.Empty,
                form.AuthorName,
                attachments,
                PortalHttpRequest.IpAddress(HttpContext),
                PortalHttpRequest.UserAgent(Request)),
            cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("portal.messages.ticket_replied", "Reply posted successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private FileContentResult PdfFileResult(PortalPdfFileDto file, bool inline)
    {
        Response.Headers.XContentTypeOptions = "nosniff";
        if (inline)
        {
            Response.Headers.ContentDisposition = $"inline; filename=\"{file.FileName}\"";
            return File(file.Content.ToArray(), file.ContentType);
        }

        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
