// <copyright file="SalesDocumentsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Communication;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Communication;
using FatturaFacile.Application.LocalizationAdmin;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The PDF of invoices, quotes and delivery notes, and the e-mails sent with it.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/documents/{type:regex(^(invoice|quote|delivery_note)$)}/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SalesDocumentsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "invoicing";

    /// <summary>Downloads the PDF of a sales document.</summary>
    /// <param name="type">The document type.</param>
    /// <param name="id">The document.</param>
    /// <param name="inline">Whether the browser shows the file instead of saving it.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet("pdf", Name = "documents.pdf")]
    [ModuleAccess(Module, ModuleAccessLevel.Read)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "application/pdf")]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DocumentPdf(string type, Guid id, [FromQuery] bool inline = false, CancellationToken cancellationToken = default)
    {
        var file = await mediator.Send(new DownloadDocumentPdfQuery(type, id), cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        if (inline)
        {
            Response.Headers.ContentDisposition = $"inline; filename=\"{file.FileName}\"";
            return File(file.Content.ToArray(), file.ContentType);
        }

        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>
    /// Sends the document by e-mail through the channel of the company; the attempt is logged. Send an "Idempotency-Key" header to
    /// make retries safe.
    /// </summary>
    /// <param name="type">The document type.</param>
    /// <param name="id">The document.</param>
    /// <param name="input">The recipient and the note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the logged attempt, or 502 when the provider failed.</returns>
    [HttpPost("email", Name = "documents.email.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DeliveryLogDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType<ApiResponse<DeliveryLogDto>>(StatusCodes.Status502BadGateway)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> SendEmail(string type, Guid id, [FromBody] DocumentEmailInput input, CancellationToken cancellationToken)
    {
        var send = new DocumentSendInput
        {
            DocumentType = type,
            DocumentId = id,
            Channel = CommunicationChannelCodes.Email,
            Recipient = input?.To,
            Message = input?.Message,
        };
        var log = await mediator.Send(new SendDocumentCommand(send), cancellationToken).ConfigureAwait(false);
        return await DeliveryResponses.CreateAsync(log, messages, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the e-mails sent with the document, newest first.</summary>
    /// <param name="type">The document type.</param>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of attempts.</returns>
    [HttpGet("emails", Name = "documents.email.index")]
    [ModuleAccess(Module, ModuleAccessLevel.Read)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DeliveryLogDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Emails(string type, Guid id, CancellationToken cancellationToken)
    {
        var grid = GridRequestReader.Read(Request.Query);
        var query = new ListDeliveriesQuery(grid, id, CommunicationChannelCodes.Email, Status: null, DeliveryMessageTypes.Document, From: null, To: null) { DocumentType = type };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("communication.messages.deliveries_listed", "Deliveries loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
