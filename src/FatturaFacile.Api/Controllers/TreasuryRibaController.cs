// <copyright file="TreasuryRibaController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Treasury;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Treasury.Riba;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The Ri.Ba. collections, module "treasury" (Laravel "RibaController" and "RibaPortfolioController"): customer invoices collected through
/// a batch of receipts that follows the approval of the payment batches, is exported as a CBI flat file for the bank, and ends receipt by
/// receipt paid or unpaid (insoluto).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/treasury/riba")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TreasuryRibaController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = TreasuryMovementsController.Module;

    /// <summary>Lists the Ri.Ba. collection batches, newest first, optionally by status or bank account.</summary>
    /// <param name="status">The status to keep.</param>
    /// <param name="bankAccountId">The bank account to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of batches, or the distinct values of a column.</returns>
    [HttpGet("batches", Name = "treasury.riba.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RibaBatchListItemDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Batches([FromQuery(Name = "status")] string? status, [FromQuery(Name = "bank_account_id")] string? bankAccountId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRibaBatchesQuery(GridRequestReader.Read(Request.Query), status, bankAccountId), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("treasury.messages.riba_batches_retrieved", "Ri.Ba. batches", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// The Ri.Ba. portfolio: count and amount of the receipts by status, and the open receipts (pending or presented) by due date, a presented
    /// receipt past its due date without an outcome being flagged overdue.
    /// </summary>
    /// <param name="bankAccountId">The bank account to keep.</param>
    /// <param name="dueFrom">The first due date to keep (yyyy-MM-dd).</param>
    /// <param name="dueTo">The last due date to keep (yyyy-MM-dd).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The portfolio.</returns>
    [HttpGet("portfolio", Name = "treasury.riba.portfolio")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<RibaPortfolioDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Portfolio(
        [FromQuery(Name = "bank_account_id")] string? bankAccountId,
        [FromQuery(Name = "due_from")] string? dueFrom,
        [FromQuery(Name = "due_to")] string? dueTo,
        CancellationToken cancellationToken)
    {
        var portfolio = await mediator.Send(new GetRibaPortfolioQuery(bankAccountId, dueFrom, dueTo), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.riba_portfolio_retrieved", "Ri.Ba. portfolio", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(portfolio, message));
    }

    /// <summary>
    /// Prepares a draft Ri.Ba. batch, a payment batch with method "riba", from open customer invoices. It then follows the submit-approval and
    /// approve routes of the payment batches. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The batch.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the batch and its receipts.</returns>
    [HttpPost("batches", Name = "treasury.riba.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RibaPresentationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateRibaBatchCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryCollectionsPayload.CreateRibaBatchAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var batch = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.riba_batch_created", "Operation successful", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(batch, message));
    }

    /// <summary>Shows a Ri.Ba. batch with its receipts and their status.</summary>
    /// <param name="id">The payment batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The batch.</returns>
    [HttpGet("batches/{id:guid}", Name = "treasury.riba.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<RibaPresentationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var batch = await mediator.Send(new GetRibaBatchQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.riba_batch_retrieved", "Ri.Ba. batch retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(batch, message));
    }

    /// <summary>
    /// Writes and freezes the CBI flat file of an approved batch. Nothing is sent to the bank. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="id">The payment batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The batch, with its receipts presented.</returns>
    [HttpPost("batches/{id:guid}/export", Name = "treasury.riba.export")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RibaPresentationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Export(Guid id, CancellationToken cancellationToken)
    {
        var batch = await mediator.Send(new ExportRibaBatchCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.riba_batch_exported", "Operation successful", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(batch, message));
    }

    /// <summary>Downloads the frozen CBI flat file of an exported batch.</summary>
    /// <param name="id">The payment batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The flat file.</returns>
    [HttpGet("batches/{id:guid}/file", Name = "treasury.riba.file")]
    [ModuleAccess(Module)]
    [Produces("text/plain")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DownloadFile(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetRibaFileQuery(id), cancellationToken).ConfigureAwait(false);
        return File(Encoding.ASCII.GetBytes(file.Content), "text/plain; charset=US-ASCII", file.FileName);
    }

    /// <summary>
    /// Registers the collection of a presented receipt through the ordinary invoice payment flow: the amount is booked on the ledger account
    /// of the bank of the batch and added to its balance. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The receipt.</param>
    /// <param name="body">The day the money was collected.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receipt, paid.</returns>
    [HttpPost("receipts/{id:guid}/paid", Name = "treasury.riba.paid")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RibaReceiptDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Paid(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<MarkRibaReceiptPaidCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryCollectionsPayload.MarkRibaReceiptPaidAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var receipt = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.riba_receipt_paid", "Operation successful", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(receipt, message));
    }

    /// <summary>
    /// Records an insoluto. A collection already registered is undone, the invoice is open again and the balance of the bank gives the amount
    /// back; the commission of the bank is posted to the ledger and taken off the balance. Send an "Idempotency-Key" header to make retries
    /// safe.
    /// </summary>
    /// <param name="id">The receipt.</param>
    /// <param name="body">The reason, the day and the commission of the bank.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receipt, unpaid.</returns>
    [HttpPost("receipts/{id:guid}/unpaid", Name = "treasury.riba.unpaid")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RibaReceiptDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Unpaid(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<MarkRibaReceiptUnpaidCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryCollectionsPayload.MarkRibaReceiptUnpaidAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var receipt = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.riba_receipt_unpaid", "Operation successful", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(receipt, message));
    }
}
