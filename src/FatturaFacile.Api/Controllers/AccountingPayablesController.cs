// <copyright file="AccountingPayablesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Payables;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Payables;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The supplier payables: the aging, the open items, their holds and the payment runs (batches) with their approval workflow
/// (modules "ledger", "accounts_payable" and "accounts_payable_approval").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/accounting/payables")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AccountingPayablesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The ledger module that every payables endpoint requires.</summary>
    public const string LedgerModule = "ledger";

    /// <summary>The accounts payable module.</summary>
    public const string PayablesModule = "accounts_payable";

    /// <summary>The module that guards the approval and the rejection of a batch.</summary>
    public const string ApprovalModule = "accounts_payable_approval";

    /// <summary>
    /// The aging report of the open supplier invoices.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The aging buckets and the suppliers.</returns>
    [HttpGet("aging", Name = "accounting.payables.aging")]
    [ModuleAccess(LedgerModule)]
    [ModuleAccess(PayablesModule)]
    [ProducesResponseType<ApiResponse<PayablesAgingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Aging(CancellationToken cancellationToken)
    {
        var report = await mediator.Send(new GetPayablesAgingQuery(PayablesAgingFilterPayload.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.aging_retrieved", "Aging report retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report, message));
    }

    /// <summary>
    /// Downloads the aging report as a spreadsheet or a PDF.
    /// </summary>
    /// <param name="format">The format: xlsx or pdf.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("aging/export/{format:regex(^(xlsx|pdf)$)}", Name = "accounting.payables.aging.export")]
    [ModuleAccess(LedgerModule)]
    [ModuleAccess(PayablesModule)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> ExportAging(string format, CancellationToken cancellationToken)
    {
        var spreadsheet = string.Equals(format, "xlsx", StringComparison.Ordinal);
        var file = await mediator.Send(new ExportPayablesAgingQuery(PayablesAgingFilterPayload.Read(Request.Query), spreadsheet), cancellationToken).ConfigureAwait(false);
        return File(file.Content, file.ContentType, file.FileName);
    }

    /// <summary>
    /// Lists the payment runs.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of batches.</returns>
    [HttpGet("batches", Name = "accounting.payables.batches.index")]
    [ModuleAccess(LedgerModule)]
    [ModuleAccess(PayablesModule)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PayableBatchDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Batches(CancellationToken cancellationToken)
    {
        var query = new ListPayableBatchesQuery(GridRequestReader.Read(Request.Query), PayableBatchesFilterPayload.Read(Request.Query));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("payables.messages.batches_retrieved", "Payment batches retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Proposes a payment run without saving it.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The proposed batch.</returns>
    [HttpPost("batches/preview", Name = "accounting.payables.batches.preview")]
    [ModuleAccess(LedgerModule)]
    [ModuleAccess(PayablesModule)]
    [ProducesResponseType<ApiResponse<PayableBatchPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PreviewBatch([FromBody] JsonElement body, [FromServices] IValidator<PreviewPayableBatchQuery> validator, CancellationToken cancellationToken)
    {
        var payload = PayableBatchCriteriaPayload.Parse(body);
        var preview = await mediator.Send(await payload.EnsurePreviewAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.batch_previewed", "Payment batch previewed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(preview, message));
    }

    /// <summary>
    /// Creates a payment run in draft.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created batch.</returns>
    [HttpPost("batches", Name = "accounting.payables.batches.store")]
    [ModuleAccess(LedgerModule)]
    [ModuleAccess(PayablesModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PayableBatchDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateBatch([FromBody] JsonElement body, [FromServices] IValidator<CreatePayableBatchCommand> validator, CancellationToken cancellationToken)
    {
        var payload = PayableBatchCriteriaPayload.Parse(body);
        var batch = await mediator.Send(await payload.EnsureCreateAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.batch_created", "Payment batch created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(batch, message));
    }

    /// <summary>
    /// Shows a payment run.
    /// </summary>
    /// <param name="id">The batch to show.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payment run with its lines and transfers.</returns>
    [HttpGet("batches/{id:guid}", Name = "accounting.payables.batches.show")]
    [ModuleAccess(LedgerModule)]
    [ModuleAccess(PayablesModule)]
    [ProducesResponseType<ApiResponse<PayableBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ShowBatch(Guid id, CancellationToken cancellationToken)
    {
        var batch = await mediator.Send(new GetPayableBatchQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.batch_retrieved", "Payment batch retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(batch, message));
    }

    /// <summary>
    /// Submits a draft run to the CFO approval.
    /// </summary>
    /// <param name="id">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated batch.</returns>
    [HttpPost("batches/{id:guid}/submit", Name = "accounting.payables.batches.submit")]
    [ModuleAccess(LedgerModule)]
    [ModuleAccess(PayablesModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PayableBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SubmitBatch(Guid id, CancellationToken cancellationToken)
    {
        var batch = await mediator.Send(new SubmitPayableBatchCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.batch_submitted", "Payment batch submitted for approval", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(batch, message));
    }

    /// <summary>
    /// Approves a pending run (not the person who prepared or submitted it).
    /// </summary>
    /// <param name="id">The batch.</param>
    /// <param name="body">The JSON body, which may be empty.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated batch.</returns>
    [HttpPost("batches/{id:guid}/approve", Name = "accounting.payables.batches.approve")]
    [ModuleAccess(LedgerModule)]
    [ModuleAccess(PayablesModule, ModuleAccessLevel.Write)]
    [ModuleAccess(ApprovalModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PayableBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ApproveBatch(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<ApprovePayableBatchCommand> validator,
        CancellationToken cancellationToken)
    {
        var payload = PayableReasonPayload.Parse(JsonBody.OrEmpty(body));
        var batch = await mediator.Send(await payload.EnsureApproveAsync(id, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.batch_approved", "Payment batch approved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(batch, message));
    }

    /// <summary>
    /// Rejects a pending run, which frees its items.
    /// </summary>
    /// <param name="id">The batch.</param>
    /// <param name="body">The JSON body, which may be empty.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated batch.</returns>
    [HttpPost("batches/{id:guid}/reject", Name = "accounting.payables.batches.reject")]
    [ModuleAccess(LedgerModule)]
    [ModuleAccess(PayablesModule, ModuleAccessLevel.Write)]
    [ModuleAccess(ApprovalModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PayableBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RejectBatch(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<RejectPayableBatchCommand> validator,
        CancellationToken cancellationToken)
    {
        var payload = PayableReasonPayload.Parse(JsonBody.OrEmpty(body));
        var batch = await mediator.Send(await payload.EnsureRejectAsync(id, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.batch_rejected", "Payment batch rejected", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(batch, message));
    }

    /// <summary>
    /// Executes an approved run: the payments are recorded and the items closed.
    /// </summary>
    /// <param name="id">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated batch.</returns>
    [HttpPost("batches/{id:guid}/execute", Name = "accounting.payables.batches.execute")]
    [ModuleAccess(LedgerModule)]
    [ModuleAccess(PayablesModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PayableBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ExecuteBatch(Guid id, CancellationToken cancellationToken)
    {
        var batch = await mediator.Send(new ExecutePayableBatchCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.batch_executed", "Payment batch executed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(batch, message));
    }

    /// <summary>
    /// Cancels a run that was not executed.
    /// </summary>
    /// <param name="id">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated batch.</returns>
    [HttpPost("batches/{id:guid}/cancel", Name = "accounting.payables.batches.cancel")]
    [ModuleAccess(LedgerModule)]
    [ModuleAccess(PayablesModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PayableBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CancelBatch(Guid id, CancellationToken cancellationToken)
    {
        var batch = await mediator.Send(new CancelPayableBatchCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.batch_cancelled", "Payment batch cancelled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(batch, message));
    }

    /// <summary>
    /// Lists the open items of the suppliers.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of items.</returns>
    [HttpGet("items", Name = "accounting.payables.items.index")]
    [ModuleAccess(LedgerModule)]
    [ModuleAccess(PayablesModule)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PayableItemDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Items(CancellationToken cancellationToken)
    {
        var query = new ListPayableItemsQuery(GridRequestReader.Read(Request.Query), PayableItemsFilterPayload.Read(Request.Query));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("payables.messages.items_retrieved", "Payables retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// The totals of the open items of a currency.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The summary.</returns>
    [HttpGet("items/summary", Name = "accounting.payables.items.summary")]
    [ModuleAccess(LedgerModule)]
    [ModuleAccess(PayablesModule)]
    [ProducesResponseType<ApiResponse<PayablesSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Summary(CancellationToken cancellationToken)
    {
        var summary = await mediator.Send(new GetPayablesSummaryQuery(PayablesAgingFilterPayload.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.summary_retrieved", "Payables summary retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(summary, message));
    }

    /// <summary>
    /// Shows an open item with its dispute and block history.
    /// </summary>
    /// <param name="id">The item to show.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The open item with its history.</returns>
    [HttpGet("items/{id:guid}", Name = "accounting.payables.items.show")]
    [ModuleAccess(LedgerModule)]
    [ModuleAccess(PayablesModule)]
    [ProducesResponseType<ApiResponse<PayableItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ShowItem(Guid id, CancellationToken cancellationToken)
    {
        var item = await mediator.Send(new GetPayableItemQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.item_retrieved", "Payable retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(item, message));
    }

    /// <summary>
    /// Puts an open item in dispute or on an administrative block.
    /// </summary>
    /// <param name="id">The item.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated item.</returns>
    [HttpPost("items/{id:guid}/block", Name = "accounting.payables.items.block")]
    [ModuleAccess(LedgerModule)]
    [ModuleAccess(PayablesModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PayableItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> BlockItem(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<BlockPayableItemCommand> validator, CancellationToken cancellationToken)
    {
        var payload = PayableBlockPayload.Parse(body);
        var item = await mediator.Send(await payload.EnsureTypesAsync(id, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.item_blocked", "Payable blocked", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(item, message));
    }

    /// <summary>
    /// Lifts the dispute or the block of an open item.
    /// </summary>
    /// <param name="id">The item.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated item.</returns>
    [HttpPost("items/{id:guid}/release", Name = "accounting.payables.items.release")]
    [ModuleAccess(LedgerModule)]
    [ModuleAccess(PayablesModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PayableItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ReleaseItem(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ReleasePayableItemCommand> validator, CancellationToken cancellationToken)
    {
        var payload = PayableReasonPayload.Parse(body);
        var item = await mediator.Send(await payload.EnsureReleaseAsync(id, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("payables.messages.item_released", "Payable released", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(item, message));
    }
}
