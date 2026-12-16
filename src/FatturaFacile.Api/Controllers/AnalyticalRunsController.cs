// <copyright file="AnalyticalRunsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AnalyticalAccounting;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AnalyticalAccounting.Runs;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The step-down cycle console of the analytical accounting (Mod 018): preview with the full allocation trace, consolidate, reverse and inspect the runs, module "analytical_accounting".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/analytical/runs")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AnalyticalRunsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = AnalyticalCentersController.Module;

    /// <summary>Lists the runs, the latest period first, a page at a time, without their trace; filters "status", "period_key" and "apportionment_schedule_id".</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page of runs.</returns>
    [HttpGet(Name = "analytical.runs.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RunDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRunsQuery(GridRequestReader.Read(Request.Query), AnalyticalRunPayload.Filter(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("analyticalApi.message.runs", "Apportionment runs", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Previews the step-down cycle of a schedule for a month: a stored snapshot with the full allocation trace that writes nothing to
    /// the ledger. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The preview run with its trace.</returns>
    [HttpPost("preview", Name = "analytical.runs.preview")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RunDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview([FromBody] JsonElement body, [FromServices] IValidator<PreviewRunCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AnalyticalRunPayload.PreviewAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("analyticalApi.message.run_previewed", "Apportionment preview", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Gets one run with the trace of its steps and allocations.</summary>
    /// <param name="id">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run with its trace.</returns>
    [HttpGet("{id:guid}", Name = "analytical.runs.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<RunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRunQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("analyticalApi.message.run", "Apportionment run", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Consolidates a preview run: the cycle is recomputed on the current ledger and posted as one entry per allocation; the period is
    /// then locked against manual adjustments. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The preview run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The consolidated run with its trace.</returns>
    [HttpPost("{id:guid}/consolidate", Name = "analytical.runs.consolidate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Consolidate(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ConsolidateRunCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("analyticalApi.message.run_consolidated", "Apportionment run consolidated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Reverses a consolidated run with compensating entries and unlocks its period; the optional body field "reason" becomes their
    /// description. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The consolidated run.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reversed run with its trace.</returns>
    [HttpPost("{id:guid}/reverse", Name = "analytical.runs.reverse")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reverse(Guid id, [FromServices] IValidator<ReverseRunCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AnalyticalRunPayload.ReverseAsync(id, Request, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("analyticalApi.message.run_reversed", "Apportionment run reversed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
