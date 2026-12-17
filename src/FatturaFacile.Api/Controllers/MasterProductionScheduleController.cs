// <copyright file="MasterProductionScheduleController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.MasterSchedule;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.MasterSchedule.Buckets;
using FatturaFacile.Application.MasterSchedule.Common;
using FatturaFacile.Application.MasterSchedule.Horizons;
using FatturaFacile.Application.MasterSchedule.Plan;
using FatturaFacile.Application.MasterSchedule.Queries;
using FatturaFacile.Application.MasterSchedule.Schedules;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>Master production schedule, modules "mps_planning" and "mps_release".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/mps")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class MasterProductionScheduleController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Planning = "mps_planning";

    private const string Release = "mps_release";

    /// <summary>Lists the planning horizons.</summary>
    /// <param name="activeOnly">Whether to list the active ones only.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("horizons", Name = "mps.horizons.index")]
    [ModuleAccess(Planning)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MpsHorizonDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Horizons([FromQuery(Name = "active_only")] string? activeOnly, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListMpsHorizonsQuery(string.Equals(activeOnly, "1", StringComparison.Ordinal) || string.Equals(activeOnly, "true", StringComparison.Ordinal)), cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "mpsApi.message.horizons", "Planning horizons", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a planning horizon.</summary>
    /// <param name="body">The values of the horizon.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("horizons", Name = "mps.horizons.store")]
    [ModuleAccess(Planning, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MpsHorizonDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreHorizon([FromBody] JsonElement body, [FromServices] IValidator<SaveMpsHorizonCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MpsPayload.HorizonAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "mpsApi.message.horizon_saved", "Planning horizon saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes a planning horizon and recalculates it.</summary>
    /// <param name="id">The horizon.</param>
    /// <param name="body">The values of the horizon.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("horizons/{id:guid}", Name = "mps.horizons.update")]
    [ModuleAccess(Planning, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MpsHorizonDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateHorizon(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveMpsHorizonCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MpsPayload.HorizonAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "mpsApi.message.horizon_saved", "Planning horizon saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads the matrix of a horizon.</summary>
    /// <param name="id">The horizon.</param>
    /// <param name="warehouseId">The warehouse filter.</param>
    /// <param name="search">The item filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("horizons/{id:guid}/matrix", Name = "mps.horizons.matrix")]
    [ModuleAccess(Planning)]
    [ProducesResponseType<ApiResponse<MpsMatrixDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Matrix(Guid id, [FromQuery(Name = "warehouse_id")] string? warehouseId, [FromQuery] string? search, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetMpsMatrixQuery(id, warehouseId, search), cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "mpsApi.message.matrix", "Schedule matrix", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads the rough-cut capacity load.</summary>
    /// <param name="id">The horizon.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("horizons/{id:guid}/rccp", Name = "mps.horizons.rccp")]
    [ModuleAccess(Planning)]
    [ProducesResponseType<ApiResponse<MpsRccpDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Rccp(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetMpsRccpQuery(id), cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "mpsApi.message.rccp", "Capacity load", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Checks a horizon before its release.</summary>
    /// <param name="id">The horizon.</param>
    /// <param name="scheduleIds">The schedules, bracket form.</param>
    /// <param name="plainIds">The schedules.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("horizons/{id:guid}/release-validation", Name = "mps.horizons.release-validation")]
    [ModuleAccess(Planning)]
    [ProducesResponseType<ApiResponse<MpsReleaseValidationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ReleaseValidation(Guid id, [FromQuery(Name = "schedule_ids[]")] string[]? scheduleIds, [FromQuery(Name = "schedule_ids")] string[]? plainIds, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetMpsReleaseValidationQuery(id, [.. scheduleIds ?? [], .. plainIds ?? []]), cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "mpsApi.message.validation", "Release check", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Imports forecasts and confirmed orders.</summary>
    /// <param name="id">The horizon.</param>
    /// <param name="body">The options.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("horizons/{id:guid}/import", Name = "mps.horizons.import")]
    [ModuleAccess(Planning, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MpsImportResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Import(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ImportMpsDemandCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MpsPayload.ImportAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "mpsApi.message.imported", "Demand imported", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Recalculates netting, balances, available to promise and capacity.</summary>
    /// <param name="id">The horizon.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("horizons/{id:guid}/recalculate", Name = "mps.horizons.recalculate")]
    [ModuleAccess(Planning, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MpsRecalculationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Recalculate(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RecalculateMpsCommand(id), cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "mpsApi.message.recalculated", "Plan recalculated", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Releases the plan to MRP.</summary>
    /// <param name="id">The horizon.</param>
    /// <param name="body">The options.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("horizons/{id:guid}/release", Name = "mps.horizons.release")]
    [ModuleAccess(Release, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MpsReleaseResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ReleasePlan(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ReleaseMpsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MpsPayload.ReleaseAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "mpsApi.message.released", "Plan released to MRP", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Adds an item to a horizon.</summary>
    /// <param name="id">The horizon.</param>
    /// <param name="body">The values of the schedule.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("horizons/{id:guid}/schedules", Name = "mps.schedules.store")]
    [ModuleAccess(Planning, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MpsScheduleDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreSchedule(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveMpsScheduleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MpsPayload.ScheduleAsync(id, id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "mpsApi.message.schedule_saved", "Item schedule saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes the parameters of an item.</summary>
    /// <param name="id">The item schedule.</param>
    /// <param name="body">The values of the schedule.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("schedules/{id:guid}", Name = "mps.schedules.update")]
    [ModuleAccess(Planning, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MpsScheduleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateSchedule(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveMpsScheduleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MpsPayload.ScheduleAsync(horizonId: null, id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "mpsApi.message.schedule_saved", "Item schedule saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Removes an item from a horizon.</summary>
    /// <param name="id">The item schedule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("schedules/{id:guid}", Name = "mps.schedules.destroy")]
    [ModuleAccess(Planning, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DestroySchedule(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteMpsScheduleCommand(id), cancellationToken).ConfigureAwait(false);
        return await SuccessAsync<object?>(result: null, "mpsApi.message.schedule_removed", "Item schedule removed", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Edits a cell outside the frozen zone.</summary>
    /// <param name="id">The bucket.</param>
    /// <param name="body">The edit.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPatch("buckets/{id:guid}", Name = "mps.buckets.update")]
    [ModuleAccess(Planning, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MpsCellResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> UpdateCell(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateMpsBucketCommand> validator, CancellationToken cancellationToken) =>
        EditAsync(id, managementOverride: false, body, validator, cancellationToken);

    /// <summary>Changes a frozen cell with an audit note.</summary>
    /// <param name="id">The bucket.</param>
    /// <param name="body">The edit.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPatch("buckets/{id:guid}/override", Name = "mps.buckets.override")]
    [ModuleAccess(Release, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MpsCellResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> OverrideCell(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateMpsBucketCommand> validator, CancellationToken cancellationToken) =>
        EditAsync(id, managementOverride: true, body, validator, cancellationToken);

    private async Task<IActionResult> EditAsync(Guid id, bool managementOverride, JsonElement body, IValidator<UpdateMpsBucketCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MpsPayload.CellAsync(id, managementOverride, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SuccessAsync(result, "mpsApi.message.cell_saved", "Cell saved", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> SuccessAsync<T>(T result, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> CreatedAsync<T>(T result, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}
