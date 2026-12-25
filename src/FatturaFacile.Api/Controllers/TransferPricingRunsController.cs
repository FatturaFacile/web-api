// <copyright file="TransferPricingRunsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.TransferPricing;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The recharge runs of the cost plus engine (module "transfer_pricing").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(TransferPricingRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TransferPricingRunsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that approves and reverses runs: owners, administrators and the grant "tp_runs.approve".</summary>
    public const string ApprovalModule = "transfer_pricing_approval";

    /// <summary>Lists the runs; "status", "fiscal_year" and "run_type" filter them.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("runs", Name = "transfer-pricing.runs.index")]
    [ModuleAccess(TransferPricingRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RunDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var list = new ListRunsQuery(GridRequestReader.Read(Request.Query), query.ReadText("status"), query.ReadInt("fiscal_year"), query.ReadText("run_type"));
        return await PageAsync(await mediator.Send(list, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Simulates a recharge without storing it.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("runs/preview", Name = "transfer-pricing.runs.preview")]
    [ModuleAccess(TransferPricingRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RunPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Preview([FromBody] JsonElement body, [FromServices] IValidator<PreviewRunQuery> validator, CancellationToken cancellationToken)
    {
        var query = await TransferPricingRunPayload.PreviewAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("simulated", "The simulation was computed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Stores a simulation. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("runs", Name = "transfer-pricing.runs.store")]
    [ModuleAccess(TransferPricingRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RunDetailDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateRunCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TransferPricingRunPayload.CreateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("run_created", "The allocation run was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>A run with its distribution, invoices and cost sources.</summary>
    /// <param name="id">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("runs/{id:guid}", Name = "transfer-pricing.runs.show")]
    [ModuleAccess(TransferPricingRoutes.Module)]
    [ProducesResponseType<ApiResponse<RunDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRunQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The audit lines of a run; "agreement_id", "cost_classification" and "q" filter them.</summary>
    /// <param name="id">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("runs/{id:guid}/lines", Name = "transfer-pricing.runs.lines")]
    [ModuleAccess(TransferPricingRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RunLineDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Lines(Guid id, CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var list = new ListRunLinesQuery(
            id, GridRequestReader.Read(Request.Query), query.ReadGuid("agreement_id"), query.ReadText("cost_classification"), query.ReadText("q"));
        return await PageAsync(await mediator.Send(list, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes the treatment of one cost and recomputes the run.</summary>
    /// <param name="id">The run.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("runs/{id:guid}/lines/reclassify", Name = "transfer-pricing.runs.reclassify")]
    [ModuleAccess(TransferPricingRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RunDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Reclassify(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ReclassifyRunLineCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TransferPricingRunPayload.ReclassifyAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("run_recalculated", "The allocation run was recalculated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Rebuilds a simulated run from the ledger.</summary>
    /// <param name="id">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("runs/{id:guid}/recalculate", Name = "transfer-pricing.runs.recalculate")]
    [ModuleAccess(TransferPricingRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RunDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Recalculate(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RecalculateRunCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("run_recalculated", "The allocation run was recalculated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Approves a run and raises the intercompany invoices. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("runs/{id:guid}/approve", Name = "transfer-pricing.runs.approve")]
    [ModuleAccess(TransferPricingRoutes.Module, ModuleAccessLevel.Write)]
    [ModuleAccess(ApprovalModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RunDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ApproveRunCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("run_approved", "The run was approved and the intercompany invoices were issued.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reverses a run, crediting its invoices. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The run.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("runs/{id:guid}/reverse", Name = "transfer-pricing.runs.reverse")]
    [ModuleAccess(TransferPricingRoutes.Module, ModuleAccessLevel.Write)]
    [ModuleAccess(ApprovalModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RunDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Reverse(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ReverseRunCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TransferPricingRunPayload.ReverseAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("run_reversed", "The allocation run was reversed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("transferPricing.message." + key, fallback, cancellationToken);

    private async Task<IActionResult> PageAsync<T>(GridResult<T> result, CancellationToken cancellationToken)
    {
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await MessageAsync("listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
