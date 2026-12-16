// <copyright file="WmsPickingTasksController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Wms;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Wms.PickingTasks;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The pick tasks of the floor, module "wms" (Laravel "PickingTaskController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/picking/tasks")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsPickingTasksController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the pick tasks.</summary>
    /// <param name="filters">The filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of tasks, or the distinct values of a column.</returns>
    [HttpGet("", Name = "wms.picking.tasks.index")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PickingTaskDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Index([FromQuery] PickingTaskFilterQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return IndexCoreAsync(filters, cancellationToken);
    }

    /// <summary>Shows a pick task with its stops.</summary>
    /// <param name="id">The task.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "wms.picking.tasks.show")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<PickingTaskDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        RespondAsync(new GetPickingTaskQuery(id), "picking_task_retrieved", "Pick task retrieved", cancellationToken);

    /// <summary>Takes a pick task and starts it.</summary>
    /// <param name="id">The task.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/start", Name = "wms.picking.tasks.start")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PickingTaskDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> Start(Guid id, CancellationToken cancellationToken) =>
        RespondAsync(new StartPickingTaskCommand(id), "picking_task_started", "Pick task started", cancellationToken);

    /// <summary>Confirms several stops of a task at their requested quantity.</summary>
    /// <param name="id">The task.</param>
    /// <param name="body">The stops.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/confirm-batch", Name = "wms.picking.tasks.confirm-batch")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PickingTaskDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ConfirmBatch(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ConfirmPickingTaskBatchCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPickingTaskPayload.ConfirmBatchAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(command, "picking_task_batch_confirmed", "Pick lines confirmed", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> IndexCoreAsync(PickingTaskFilterQuery filters, CancellationToken cancellationToken)
    {
        var query = new ListPickingTasksQuery(GridRequestReader.Read(Request.Query))
        {
            WaveId = filters.WaveId,
            Status = filters.Status,
            AssignedUserId = filters.AssignedUserId,
            Mine = filters.Mine,
        };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("wms.messages.picking_tasks_retrieved", "Pick tasks", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    private async Task<IActionResult> RespondAsync(IRequest<PickingTaskDto> request, string key, string fallback, CancellationToken cancellationToken)
    {
        var task = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages." + key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(task, message));
    }
}
