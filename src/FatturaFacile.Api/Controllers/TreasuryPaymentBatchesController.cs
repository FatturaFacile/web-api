// <copyright file="TreasuryPaymentBatchesController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.Treasury.PaymentBatches;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The payment batches, module "treasury" (Laravel "PaymentBatchController"): the credit transfers to the suppliers, prepared by one person,
/// approved by another, exported as a pain.001 file for the bank and settled by the outcome the bank gives back.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/treasury/payment-batches")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TreasuryPaymentBatchesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = TreasuryMovementsController.Module;

    /// <summary>Lists the payment batches, the latest execution date first, without their payments.</summary>
    /// <param name="status">The status to keep.</param>
    /// <param name="bankAccountId">The bank account to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of batches, or the distinct values of a column.</returns>
    [HttpGet("", Name = "treasury.payment-batches.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PaymentBatchDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery(Name = "status")] string? status, [FromQuery(Name = "bank_account_id")] string? bankAccountId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPaymentBatchesQuery(GridRequestReader.Read(Request.Query), status, bankAccountId), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("treasury.messages.payment_batches_retrieved", "Payment batches", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Prepares a draft payment batch with its credit transfers. The caller cannot approve it later. Supplier invoices that are waiting for
    /// approval or were rejected cannot be paid. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The batch.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the batch and its payments.</returns>
    [HttpPost("", Name = "treasury.payment-batches.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentBatchDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreatePaymentBatchCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryPayload.CreatePaymentBatchAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var batch = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.payment_batch_created", "Payment batch created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(batch, message));
    }

    /// <summary>Shows a payment batch with its payments.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The batch and its payments.</returns>
    [HttpGet("{id:guid}", Name = "treasury.payment-batches.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PaymentBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var batch = await mediator.Send(new GetPaymentBatchQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.payment_batch_retrieved", "Payment batch", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(batch, message));
    }

    /// <summary>
    /// Downloads the SEPA pain.001 file of a payment batch as an attachment: the frozen file once the batch is exported, a preview before.
    /// </summary>
    /// <param name="id">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The XML file.</returns>
    [HttpGet("{id:guid}/download-xml", Name = "treasury.payment-batches.download-xml")]
    [ModuleAccess(Module)]
    [Produces("application/xml")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DownloadXml(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetPaymentBatchXmlQuery(id), cancellationToken).ConfigureAwait(false);
        return File(Encoding.UTF8.GetBytes(file.Content), "application/xml", file.FileName);
    }

    /// <summary>Submits a draft batch to the approval flow. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The batch, waiting for approval.</returns>
    [HttpPost("{id:guid}/submit-approval", Name = "treasury.payment-batches.submit-approval")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SubmitApproval(Guid id, CancellationToken cancellationToken)
    {
        var batch = await mediator.Send(new SubmitPaymentBatchCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.payment_batch_submitted", "Payment batch submitted for approval", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(batch, message));
    }

    /// <summary>
    /// Records the approval of the authenticated signatory, who cannot be the person who prepared the batch. Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="id">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The batch, approved.</returns>
    [HttpPost("{id:guid}/approve", Name = "treasury.payment-batches.approve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
    {
        var batch = await mediator.Send(new ApprovePaymentBatchCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.payment_batch_approved", "Payment batch approved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(batch, message));
    }

    /// <summary>
    /// Generates and freezes the pain.001 file of an approved batch. Nothing is sent to the bank: the file must be sent, and the outcome
    /// confirmed. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The batch.</param>
    /// <param name="body">The protocol ("sepa_pain001" when left out).</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The record of the export.</returns>
    [HttpPost("{id:guid}/export", Name = "treasury.payment-batches.export")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentBatchExportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Export(Guid id, [FromBody] JsonElement? body, [FromServices] IValidator<ExportPaymentBatchCommand> validator, CancellationToken cancellationToken) =>
        ExportCoreAsync(id, body, validator, cancellationToken);

    /// <summary>Deprecated alias of the export: this route never contacted the bank.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="body">The protocol ("sepa_pain001" when left out).</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The record of the export.</returns>
    [HttpPost("{id:guid}/execute", Name = "treasury.payment-batches.execute")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentBatchExportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Execute(Guid id, [FromBody] JsonElement? body, [FromServices] IValidator<ExportPaymentBatchCommand> validator, CancellationToken cancellationToken) =>
        ExportCoreAsync(id, body, validator, cancellationToken);

    /// <summary>
    /// Records the manual confirmation of the outcome of the bank: every payment still pending is executed. Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="id">The batch.</param>
    /// <param name="body">The bank reference and the value date.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The batch, executed.</returns>
    [HttpPost("{id:guid}/confirm", Name = "treasury.payment-batches.confirm")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Confirm(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ConfirmPaymentBatchCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryPayload.ConfirmPaymentBatchAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var batch = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.payment_batch_confirmed", "Payment batch outcome confirmed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(batch, message));
    }

    /// <summary>
    /// Applies the pain.002 status report of the bank ("xml"): the payments the bank accepted are executed, the ones it rejected are closed
    /// with the reason of the bank. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The batch.</param>
    /// <param name="body">The report.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The batch, as the report left it.</returns>
    [HttpPost("{id:guid}/pain002", Name = "treasury.payment-batches.pain002")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Pain002(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ImportPain002Command> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryPayload.ImportPain002Async(id, body, validator, cancellationToken).ConfigureAwait(false);
        var batch = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.payment_batch_pain002_applied", "Payment status report applied", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(batch, message));
    }

    /// <summary>
    /// Cancels a batch the bank has not executed, recording the reason on its payments. Send an "Idempotency-Key" header to make retries
    /// safe.
    /// </summary>
    /// <param name="id">The batch.</param>
    /// <param name="body">The reason.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The batch, cancelled.</returns>
    [HttpPost("{id:guid}/cancel", Name = "treasury.payment-batches.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] JsonElement? body, [FromServices] IValidator<CancelPaymentBatchCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryPayload.CancelPaymentBatchAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var batch = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.payment_batch_cancelled", "Payment batch cancelled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(batch, message));
    }

    private async Task<IActionResult> ExportCoreAsync(Guid id, JsonElement? body, IValidator<ExportPaymentBatchCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryPayload.ExportPaymentBatchAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var export = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.payment_batch_exported", "pain.001 file generated: it must be sent to the bank, and the outcome confirmed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(export, message));
    }
}
