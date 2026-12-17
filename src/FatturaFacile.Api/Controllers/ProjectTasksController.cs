// <copyright file="ProjectTasksController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.ProjectManagement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ProjectManagement.Tasks;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The tasks of the WBS of a project, module "projects".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/projects")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProjectTasksController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "projects";
    private const int TasksPerPage = 50;

    /// <summary>Lists the tasks of a project in WBS order.</summary>
    /// <param name="id">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/tasks", Name = "projects.tasks.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TaskDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Index(Guid id, CancellationToken cancellationToken)
    {
        string? Text(string key) => Request.Query[key].ToString() is { Length: > 0 } value ? value : null;
        var result = await mediator.Send(new ListTasksQuery(id, GridRequestReader.Read(Request.Query, TasksPerPage), Text("status")), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("prj.message.tasks", "Tasks", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Adds a task to the WBS.</summary>
    /// <param name="id">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/tasks", Name = "projects.tasks.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaskDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateTaskCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProjectPayload.TaskCreationAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.task_saved", "Task saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes a task (managers, or a person assigned to it).</summary>
    /// <param name="taskId">The task.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("tasks/{taskId:guid}", Name = "projects.tasks.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaskDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid taskId, [FromBody] JsonElement body, [FromServices] IValidator<UpdateTaskCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProjectPayload.TaskChangeAsync(taskId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.task_saved", "Task saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a task without subtasks, with its links and assignments.</summary>
    /// <param name="taskId">The task.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("tasks/{taskId:guid}", Name = "projects.tasks.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Destroy(Guid taskId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteTaskCommand(taskId), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
