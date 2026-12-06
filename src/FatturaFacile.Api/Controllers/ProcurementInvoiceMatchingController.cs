// <copyright file="ProcurementInvoiceMatchingController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Procurement.InvoiceMatching;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The three-way matching of supplier invoices against orders and receipts: runs, batch, summary, history and the GR/IR view
/// (Laravel "InvoiceMatchingController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ProcurementModule.Route + "/invoice-matching")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProcurementInvoiceMatchingController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the current matching runs.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page of runs.</returns>
    [HttpGet("runs", Name = "procurement.invoice-matching.runs")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Runs(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(InvoiceMatchingHttp.ReadRuns(Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.invoice_match_runs_retrieved", "Invoice matching runs retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ProcurementHttp.Envelope(result, message));
    }

    /// <summary>
    /// Shows one matching run with its lines.
    /// </summary>
    /// <param name="id">The run of the route.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run.</returns>
    [HttpGet("runs/{id:guid}", Name = "procurement.invoice-matching.show")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<InvoiceMatchRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var run = await mediator.Send(new GetInvoiceMatchRunQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.invoice_match_run_retrieved", "Invoice matching run retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(run, message));
    }

    /// <summary>
    /// Matches one invoice now (a new current run). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run.</returns>
    [HttpPost("run", Name = "procurement.invoice-matching.run")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceMatchRunDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Run([FromBody] JsonElement body, [FromServices] IValidator<RunInvoiceMatchCommand> validator, CancellationToken cancellationToken)
    {
        var command = await InvoiceMatchRunPayload.Parse(body).EnsureAsync(validator, cancellationToken).ConfigureAwait(false);
        var run = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.invoice_match_completed", "Invoice matching completed successfully", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("procurement.invoice-matching.show", new { id = run.Id, version = "1" }, ApiResponse.Success(run, message));
    }

    /// <summary>
    /// Matches the invoices that have no current run. The body is optional. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="body">The optional JSON body.</param>
    /// <returns>The summary of the batch.</returns>
    [HttpPost("batch-run", Name = "procurement.invoice-matching.batch-run")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceMatchBatchSummary>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> BatchRun([FromServices] IValidator<RunInvoiceMatchBatchCommand> validator, CancellationToken cancellationToken, [FromBody] JsonElement? body = null)
    {
        var command = await InvoiceMatchBatchPayload.Parse(body).EnsureAsync(validator, cancellationToken).ConfigureAwait(false);
        var summary = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.invoice_match_batch_completed", "Invoice matching batch completed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(summary, message));
    }

    /// <summary>
    /// Gets the counters of the current runs per status.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The summary.</returns>
    [HttpGet("summary", Name = "procurement.invoice-matching.summary")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<InvoiceMatchSummaryDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Summary(CancellationToken cancellationToken)
    {
        var summary = await mediator.Send(new SummarizeInvoiceMatchingQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.invoice_match_summary_retrieved", "Invoice matching summary retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(summary, message));
    }

    /// <summary>
    /// Lists every run of an invoice, the newest first.
    /// </summary>
    /// <param name="id">The supplier invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The runs.</returns>
    [HttpGet("invoices/{id:guid}/history", Name = "procurement.invoice-matching.history")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InvoiceMatchRunDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> History(Guid id, CancellationToken cancellationToken)
    {
        var runs = await mediator.Send(new ListInvoiceMatchHistoryQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.invoice_match_history_retrieved", "Invoice matching history retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(runs, message));
    }

    /// <summary>
    /// Gets the GR/IR view of a run: the goods received not invoiced behind its order.
    /// </summary>
    /// <param name="id">The run of the route.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The GR/IR view.</returns>
    [HttpGet("runs/{id:guid}/gr-ir", Name = "procurement.invoice-matching.gr-ir")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<InvoiceMatchGrIrDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GrIr(Guid id, CancellationToken cancellationToken)
    {
        var view = await mediator.Send(new GetInvoiceMatchGrIrQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.invoice_match_gr_ir_retrieved", "Invoice matching GR/IR retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(view, message));
    }
}
