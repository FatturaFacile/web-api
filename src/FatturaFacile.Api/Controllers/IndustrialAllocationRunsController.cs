// <copyright file="IndustrialAllocationRunsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.IndustrialCosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.IndustrialCosting.Runs;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The BAB allocation runs, their sheet and analytical journal, module "industrial_costing".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/industrial-accounting/allocation-runs")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class IndustrialAllocationRunsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "industrial_costing";

    /// <summary>Lists the runs, filtered by period_year, period_month and status.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "industrial.runs.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AllocationRunDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var grid = GridRequestReader.Read(Request.Query);
        var filters = Request.Query;
        var query = new ListAllocationRunsQuery(grid, Number("period_year"), Number("period_month"), filters["status"]);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("industrialCostingApi.message.listed", "Records retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Simulates the run of a period; it replaces the previous simulation.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("simulate", Name = "industrial.runs.simulate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AllocationRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Simulate([FromBody] JsonElement body, [FromServices] IValidator<ExecuteAllocationRunCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IndustrialCostingPayload.RunAsync(close: false, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("industrialCostingApi.message.simulated", "Allocation simulated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Closes the period and stores the analytical entries. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("close", Name = "industrial.runs.close")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AllocationRunDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Close([FromBody] JsonElement body, [FromServices] IValidator<ExecuteAllocationRunCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IndustrialCostingPayload.RunAsync(close: true, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("industrialCostingApi.message.closed", "Period closed", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Gets a run with the result of every cost center.</summary>
    /// <param name="id">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "industrial.runs.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<AllocationRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAllocationRunQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("industrialCostingApi.message.loaded", "Record retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Gets the BAB sheet of a run.</summary>
    /// <param name="id">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/matrix", Name = "industrial.runs.matrix")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<BabMatrixDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Matrix(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetBabMatrixQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("industrialCostingApi.message.loaded", "Record retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Gets the analytical (extra-accounting) journal entries of a run.</summary>
    /// <param name="id">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/journal", Name = "industrial.runs.journal")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AnalyticalPostingDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Journal(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAnalyticalJournalQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("industrialCostingApi.message.loaded", "Record retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private int? Number(string name) => int.TryParse(Request.Query[name], NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? value : null;
}
