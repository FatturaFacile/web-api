// <copyright file="DepreciationRunsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AssetManagement;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AssetManagement.Runs;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The depreciation runs of the asset management module: the list, one run, the execution of a period, its simulation, the posting of a run
/// to the general ledger and the year-end batch, module "assets" (Laravel "DepreciationController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/eam/depreciation")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DepreciationRunsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = AssetCatalogController.Module;

    /// <summary>Lists the depreciation runs, latest first: query "ledger_type" and the grid parameters (25 rows by default).</summary>
    /// <param name="ledgerType">The ledger type (or alias) to list.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of runs, or the distinct values of a column.</returns>
    [HttpGet("runs", Name = "eam.depreciation.runs.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DepreciationRunDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Runs([FromQuery(Name = "ledger_type")] string? ledgerType, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListDepreciationRunsQuery(ledgerType, GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("assetApi.message.depreciation_runs", "Depreciation runs", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Depreciates every depreciable asset for a period (2026-03 monthly, 2026-Q1 quarterly, 2026 yearly) and ledger, once per period. Only
    /// the statutory (civil) ledger is posted to the general ledger, dated on the last day of the period; assets locked by a workflow are
    /// skipped and listed in the summary of the run. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The depreciation run.</returns>
    [HttpPost("runs", Name = "eam.depreciation.runs.execute")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DepreciationRunDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Execute([FromBody] JsonElement body, [FromServices] IValidator<ExecuteDepreciationRunCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AssetManagementPayload.RunAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.depreciation_run_executed", "Depreciation run executed", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Reads a depreciation run.</summary>
    /// <param name="id">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The depreciation run.</returns>
    [HttpGet("runs/{id:guid}", Name = "eam.depreciation.runs.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<DepreciationRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetDepreciationRunQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.depreciation_run", "Depreciation run", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Posts all the unposted charges of a statutory (civil) depreciation run to the general ledger, respecting the fiscal periods. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The depreciation run.</returns>
    [HttpPost("runs/{id:guid}/post-to-gl", Name = "eam.depreciation.runs.post_to_gl")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DepreciationRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PostToLedger(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new PostDepreciationRunCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.depreciation_run_posted", "Depreciation run posted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shows what a depreciation run would charge, without writing anything.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The simulation.</returns>
    [HttpPost("simulate", Name = "eam.depreciation.simulate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DepreciationSimulationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Simulate([FromBody] JsonElement body, [FromServices] IValidator<SimulateDepreciationQuery> validator, CancellationToken cancellationToken)
    {
        var query = await AssetManagementPayload.SimulationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.depreciation_simulation", "Depreciation simulation", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Runs the year-end depreciation of both books: the statutory run (posted to the general ledger unless "auto_post_to_gl" is false) and the
    /// tax run. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The two runs with the totals and the difference.</returns>
    [HttpPost("year-end-batch", Name = "eam.depreciation.year_end_batch")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<YearEndBatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> YearEndBatch([FromBody] JsonElement body, [FromServices] IValidator<YearEndBatchCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AssetManagementPayload.YearEndAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.year_end_batch", "Year-end depreciation executed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
