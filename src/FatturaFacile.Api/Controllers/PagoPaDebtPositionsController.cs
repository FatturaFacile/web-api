// <copyright file="PagoPaDebtPositionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.PagoPa;
using FatturaFacile.Api.PagoPaEbillHub;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.PagoPa;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The debt positions of PagoPA (Laravel "DebtPositionController", module "pagopa_ebill").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fiscal/pagopa/debt-positions")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PagoPaDebtPositionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = EbillHubBillersController.Module;

    /// <summary>Lists the debt positions, newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "pagopa.debt-positions.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PagoPaDebtPositionDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPagoPaDebtPositionsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "pagopa.message.debt_positions_listed", "Debt positions retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a draft debt position for a debtor, or for an invoice (the debtor, the amount, the due date and the reason are read from
    /// the invoice when not given); with installments, every installment gets its own payment notice. Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("", Name = "pagopa.debt-positions.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PagoPaDebtPositionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreatePagoPaDebtPositionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PagoPaPayload.DebtPositionAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pagopa.message.debt_position_created", "Debt position created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Lists the debt positions of an invoice, newest first.</summary>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("by-invoice/{invoiceId:guid}", Name = "pagopa.debt-positions.by-invoice")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PagoPaDebtPositionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ByInvoice(Guid invoiceId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPagoPaDebtPositionsByInvoiceQuery(invoiceId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pagopa.message.debt_positions_loaded", "Debt positions of the invoice retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads the debt positions as a semicolon separated file.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("export", Name = "pagopa.debt-positions.export")]
    [ModuleAccess(Module)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "text/csv")]
    public async Task<IActionResult> Export(CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportPagoPaDebtPositionsQuery(), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>
    /// Publishes debt positions to GPD: those named in ids, and those of the invoices named in invoice_ids (created from the invoice
    /// when it has none); the debtors are told on the App IO with notify_app_io. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("publish-batch", Name = "pagopa.debt-positions.publish-batch")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PagoPaDebtPositionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PublishBatch([FromBody] JsonElement body, [FromServices] IValidator<PublishPagoPaDebtPositionsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PagoPaPayload.PublishAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pagopa.message.debt_positions_published", "Debt positions published.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Withdraws a debt position: GPD stops accepting its notices. A paid position cannot be withdrawn (409). Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The debt position.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/cancel", Name = "pagopa.debt-positions.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PagoPaDebtPositionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CancelPagoPaDebtPositionCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pagopa.message.debt_position_cancelled", "Debt position cancelled.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads the payment notice of a debt position as a PDF.</summary>
    /// <param name="id">The debt position.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("{id:guid}/notice", Name = "pagopa.debt-positions.notice")]
    [ModuleAccess(Module)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "application/pdf")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Notice(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetPagoPaNoticeQuery(id), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Tells the debtor of a published debt position about its notice on the App IO, once. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The debt position.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/notify-app-io", Name = "pagopa.debt-positions.notify-app-io")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PagoPaDebtPositionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> NotifyAppIo(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new NotifyPagoPaAppIoCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pagopa.message.app_io_notified", "The debtor was told on the App IO.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shows a debt position with its QR code and installments.</summary>
    /// <param name="id">The debt position.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "pagopa.debt-positions.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PagoPaDebtPositionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPagoPaDebtPositionQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pagopa.message.debt_position_loaded", "Debt position retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
