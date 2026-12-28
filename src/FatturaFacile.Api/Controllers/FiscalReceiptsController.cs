// <copyright file="FiscalReceiptsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.FiscalPrinters;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.FiscalPrinters;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Fiscal receipts, voids and returns. Printing operations require an "Idempotency-Key" header (8 to 100 characters).</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fiscal-printers/receipts")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
[ModuleAccess(FiscalPrintersModule.Name)]
public sealed class FiscalReceiptsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string KeyHeader = "Idempotency-Key";

    /// <summary>Prepares a receipt without recording or sending it.</summary>
    /// <param name="body">The sale.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("preview", Name = "fiscal-printers.receipts.preview")]
    [ProducesResponseType<ApiResponse<FiscalReceiptPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview([FromBody] PreviewFiscalReceiptCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_printers.receipt_previewed", "Receipt prepared, nothing was sent.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the fiscal documents, newest first.</summary>
    /// <param name="fiscalDeviceId">The device.</param>
    /// <param name="documentType">The kind.</param>
    /// <param name="transmissionStatus">The state.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet(Name = "fiscal-printers.receipts.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<FiscalReceiptDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The bound query of the list.")]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "fiscal_device_id")] Guid? fiscalDeviceId,
        [FromQuery(Name = "document_type")] string? documentType,
        [FromQuery(Name = "transmission_status")] string? transmissionStatus,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListFiscalReceiptsQuery(fiscalDeviceId, documentType, transmissionStatus, from, to, page, perPage), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_printers.listed", "Records retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result, message));
    }

    /// <summary>Prints a sale receipt. A retry with the same key never prints twice.</summary>
    /// <param name="body">The sale.</param>
    /// <param name="idempotencyKey">The client key.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost(Name = "fiscal-printers.receipts.store")]
    [ModuleAccess(FiscalPrintersModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FiscalReceiptDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Store([FromBody] EmitFiscalReceiptCommand body, [FromHeader(Name = KeyHeader)] string? idempotencyKey, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return IssueAsync(body with { IdempotencyKey = idempotencyKey }, "fiscal_printers.receipt_emitted", "Fiscal receipt emitted.", cancellationToken);
    }

    /// <summary>Shows a fiscal document with its lines and raw exchange.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("{id:guid}", Name = "fiscal-printers.receipts.show")]
    [ProducesResponseType<ApiResponse<FiscalReceiptDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetFiscalReceiptQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_printers.receipt_shown", "Fiscal receipt retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Voids (Annullo) a receipt of the open day.</summary>
    /// <param name="id">The receipt.</param>
    /// <param name="body">The reason.</param>
    /// <param name="idempotencyKey">The client key.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/void", Name = "fiscal-printers.receipts.void")]
    [ModuleAccess(FiscalPrintersModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FiscalReceiptDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Void(Guid id, [FromBody] ReverseFiscalReceiptCommand body, [FromHeader(Name = KeyHeader)] string? idempotencyKey, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        var command = body with { OriginalId = id, DocumentType = FiscalDocumentTypes.VoidReceipt, IdempotencyKey = idempotencyKey };
        return IssueAsync(command, "fiscal_printers.receipt_voided", "Receipt voided.", cancellationToken);
    }

    /// <summary>Returns (Reso) all or some lines of a receipt.</summary>
    /// <param name="id">The receipt.</param>
    /// <param name="body">The lines and reason.</param>
    /// <param name="idempotencyKey">The client key.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/return", Name = "fiscal-printers.receipts.return")]
    [ModuleAccess(FiscalPrintersModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FiscalReceiptDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Return(Guid id, [FromBody] ReverseFiscalReceiptCommand body, [FromHeader(Name = KeyHeader)] string? idempotencyKey, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        var command = body with { OriginalId = id, DocumentType = FiscalDocumentTypes.ReturnReceipt, IdempotencyKey = idempotencyKey };
        return IssueAsync(command, "fiscal_printers.receipt_returned", "Return receipt emitted.", cancellationToken);
    }

    /// <summary>Records what the printer answered for a pending receipt.</summary>
    /// <param name="id">The receipt.</param>
    /// <param name="body">The answer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/confirm", Name = "fiscal-printers.receipts.confirm")]
    [ModuleAccess(FiscalPrintersModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FiscalReceiptDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Confirm(Guid id, [FromBody] ConfirmFiscalReceiptCommand body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return ConfirmCoreAsync(body with { Id = id }, cancellationToken);
    }

    private async Task<IActionResult> IssueAsync(IRequest<FiscalReceiptDto> command, string key, string fallback, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(key, fallback, CancellationToken.None).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> ConfirmCoreAsync(ConfirmFiscalReceiptCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_printers.receipt_confirmed", "Receipt confirmed by the local bridge.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
