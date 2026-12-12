// <copyright file="WmsTasksController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.Wms.Tasks;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The RF task queue of the company, module "wms" (Laravel "TaskController" and "TaskActionController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/tasks")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsTasksController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the tasks, newest first.</summary>
    /// <param name="filters">The filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of tasks, or the distinct values of a column.</returns>
    [HttpGet("", Name = "wms.tasks.index")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TaskDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Index([FromQuery] TaskFilterQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return ListAsync(filters, cancellationToken);
    }

    /// <summary>Creates a task.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("", Name = "wms.tasks.store")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaskDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateTaskCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPayload.CreateTaskAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var task = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.task_created", "Task created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(task, message));
    }

    /// <summary>Shows a task.</summary>
    /// <param name="id">The task.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "wms.tasks.show")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<TaskDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var task = await mediator.Send(new GetTaskQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.task_retrieved", "Task retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(task, message));
    }

    /// <summary>Changes an open or assigned task.</summary>
    /// <param name="id">The task.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}", Name = "wms.tasks.update")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaskDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateTaskCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPayload.UpdateTaskAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var task = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.task_updated", "Task updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(task, message));
    }

    /// <summary>Deletes an open or cancelled task.</summary>
    /// <param name="id">The task.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}", Name = "wms.tasks.destroy")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteTaskCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Gives the calling operator the most urgent task and starts it.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The claimed task, or no data when the queue is empty.</returns>
    [HttpPost("claim-next", Name = "wms.tasks.claim-next")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaskDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ClaimNext([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ClaimNextTaskCommand> validator, CancellationToken cancellationToken)
    {
        var command = body is { ValueKind: JsonValueKind.Object } payload
            ? await WmsPayload.ClaimNextTaskAsync(payload, validator, cancellationToken).ConfigureAwait(false)
            : new ClaimNextTaskCommand();
        var task = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.task_claimed", "Task claimed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(task, message));
    }

    /// <summary>Assigns a task to a member of the company.</summary>
    /// <param name="id">The task.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/assign", Name = "wms.tasks.assign")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaskDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Assign(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AssignTaskCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPayload.AssignTaskAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var task = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.task_assigned", "Task assigned successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(task, message));
    }

    /// <summary>Starts a task.</summary>
    /// <param name="id">The task.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/start", Name = "wms.tasks.start")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaskDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Start(Guid id, CancellationToken cancellationToken)
    {
        var task = await mediator.Send(new StartTaskCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.task_started", "Task started", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(task, message));
    }

    /// <summary>Confirms the whole planned quantity of a task in progress.</summary>
    /// <param name="id">The task.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/confirm", Name = "wms.tasks.confirm")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaskDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Confirm(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ConfirmTaskCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPayload.ConfirmTaskAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var task = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.task_confirmed", "Task confirmed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(task, message));
    }

    /// <summary>Closes a task with less than planned.</summary>
    /// <param name="id">The task.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/short", Name = "wms.tasks.short")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaskDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CloseShort(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ShortTaskCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPayload.ShortTaskAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var task = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.task_shorted", "Task closed short", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(task, message));
    }

    /// <summary>Sends a task back to the queue.</summary>
    /// <param name="id">The task.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/skip", Name = "wms.tasks.skip")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaskDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Skip(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SkipTaskCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPayload.SkipTaskAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var task = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.task_skipped", "Task skipped", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(task, message));
    }

    /// <summary>Cancels a task that is not closed yet.</summary>
    /// <param name="id">The task.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/cancel", Name = "wms.tasks.cancel")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaskDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var task = await mediator.Send(new CancelTaskCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.task_cancelled", "Task cancelled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(task, message));
    }

    private async Task<IActionResult> ListAsync(TaskFilterQuery filters, CancellationToken cancellationToken)
    {
        var query = new ListTasksQuery(
            GridRequestReader.Read(Request.Query),
            filters.WarehouseId,
            filters.TaskType,
            filters.Status,
            filters.AssignedTo,
            filters.WaveId,
            filters.Search);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("wms.messages.tasks_retrieved", "Tasks", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
