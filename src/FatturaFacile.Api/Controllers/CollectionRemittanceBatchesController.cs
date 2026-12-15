// <copyright file="CollectionRemittanceBatchesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CollectionRemittances;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.CollectionRemittances.Remittances;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The collection remittances, their bank files, settlement and recall, module "collection_remittances".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/collection-remittances")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CollectionRemittanceBatchesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = CollectionRemittancesController.Module;

    /// <summary>Lists the remittances. Query filters: batch_type, accounting_mode, status, bank_account_id, from and to.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of remittances, or the distinct values of a column.</returns>
    [HttpGet("remittances", Name = "collections.remittances.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RemittanceBatchDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = Request.Query;
        var request = new ListRemittancesQuery(GridRequestReader.Read(query))
        {
            BatchType = query["batch_type"],
            AccountingMode = query["accounting_mode"],
            Status = query["status"],
            BankAccountId = query["bank_account_id"],
            From = query["from"],
            To = query["to"],
        };
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("collection_remittances.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a remittance. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resulting remittance.</returns>
    [HttpPost("remittances", Name = "collections.remittances.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RemittanceBatchDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateRemittanceCommand(CollectionRemittanceBatchesPayload.Remittance(body)), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("collection_remittances.messages.batch_created", "The remittance was created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Computes a remittance without writing it.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The simulation.</returns>
    [HttpPost("remittances/simulate", Name = "collections.remittances.simulate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RemittanceSimulationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Simulate([FromBody] JsonElement body, CancellationToken cancellationToken) =>
        SendAsync(new SimulateRemittanceQuery(CollectionRemittanceBatchesPayload.Remittance(body)), "simulated", "The remittance was simulated.", cancellationToken);

    /// <summary>Creates an invoice advance or factoring remittance. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resulting remittance.</returns>
    [HttpPost("remittances/advance-factoring", Name = "collections.remittances.financing")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RemittanceBatchDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreFinancing([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateFinancingBatchCommand(CollectionRemittanceBatchesPayload.Remittance(body)), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("collection_remittances.messages.batch_created", "The remittance was created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Settles the matured receivables. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body: optional as_of and batch_id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The summary.</returns>
    [HttpPost("remittances/settle-matured", Name = "collections.remittances.settle")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SettlementSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> SettleMatured([FromBody] JsonElement body, CancellationToken cancellationToken) =>
        SendAsync(CollectionRemittanceBatchesPayload.Settlement(body), "settled", "The matured receivables were settled.", cancellationToken);

    /// <summary>Gets a remittance with its receivables and returns.</summary>
    /// <param name="id">The remittance.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resulting remittance.</returns>
    [HttpGet("remittances/{id:guid}", Name = "collections.remittances.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<RemittanceBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        SendAsync(new GetRemittanceQuery(id), "loaded", "Data retrieved successfully.", cancellationToken);

    /// <summary>Generates the files of a remittance again.</summary>
    /// <param name="id">The remittance.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resulting remittance.</returns>
    [HttpPost("remittances/{id:guid}/generate-file", Name = "collections.remittances.generate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RemittanceBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> GenerateFile(Guid id, CancellationToken cancellationToken) =>
        SendAsync(new GenerateRemittanceFileCommand(id), "file_generated", "The bank file was generated.", cancellationToken);

    /// <summary>Marks a remittance as sent to the bank. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The remittance.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resulting remittance.</returns>
    [HttpPost("remittances/{id:guid}/submit", Name = "collections.remittances.submit")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RemittanceBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Submit(Guid id, CancellationToken cancellationToken) =>
        SendAsync(new SubmitRemittanceCommand(id), "batch_submitted", "The remittance was submitted.", cancellationToken);

    /// <summary>Downloads a file of a remittance.</summary>
    /// <param name="id">The remittance.</param>
    /// <param name="kind">The kind: main (default), assifact, fatturapa_cession or cession_bordereau.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("remittances/{id:guid}/download", Name = "collections.remittances.download")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid id, [FromQuery] string? kind, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadRemittanceFileQuery(id, kind), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Recalls a receivable before the bank collects it. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The receivable.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resulting receivable.</returns>
    [HttpPost("remittance-items/{id:guid}/recall", Name = "collections.items.recall")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RemittanceItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Recall(Guid id, CancellationToken cancellationToken) =>
        SendAsync(new RecallRemittanceItemCommand(id), "item_recalled", "The receivable was recalled.", cancellationToken);

    private async Task<IActionResult> SendAsync<T>(IRequest<T> request, string key, string fallback, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("collection_remittances.messages." + key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
