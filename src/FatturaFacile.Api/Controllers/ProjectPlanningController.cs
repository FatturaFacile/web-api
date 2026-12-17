// <copyright file="ProjectPlanningController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.ProjectManagement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ProjectManagement.Milestones;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.ProjectManagement.Schedule;
using FatturaFacile.Application.ProjectManagement.Tasks;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Task links and assignments, milestones and the task schedule of a project, module "projects".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/projects")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProjectPlanningController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "projects";

    /// <summary>Adds a predecessor to a task; links that would close a cycle are refused.</summary>
    /// <param name="taskId">The task.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("tasks/{taskId:guid}/dependencies", Name = "projects.tasks.dependencies.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaskDependencyDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AddDependency(Guid taskId, [FromBody] JsonElement body, [FromServices] IValidator<AddTaskDependencyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProjectPlanningPayload.DependencyAsync(taskId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.dependency_added", "Dependency added", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Removes a dependency between two tasks.</summary>
    /// <param name="dependencyId">The link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("task-dependencies/{dependencyId:guid}", Name = "projects.task-dependencies.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveDependency(Guid dependencyId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new RemoveTaskDependencyCommand(dependencyId), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Assigns a member of the company to a task; assigning again updates the hours.</summary>
    /// <param name="taskId">The task.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("tasks/{taskId:guid}/assignments", Name = "projects.tasks.assignments.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaskAssignmentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Assign(Guid taskId, [FromBody] JsonElement body, [FromServices] IValidator<AssignTaskCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProjectPlanningPayload.AssignmentAsync(taskId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.assignment_saved", "Assignment saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Removes a person from a task.</summary>
    /// <param name="assignmentId">The assignment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("task-assignments/{assignmentId:guid}", Name = "projects.task-assignments.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Unassign(Guid assignmentId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new UnassignTaskCommand(assignmentId), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists the milestones of a project in date order.</summary>
    /// <param name="id">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/milestones", Name = "projects.milestones.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ProjectMilestoneDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Milestones(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListMilestonesQuery(id, GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("prj.message.milestones", "Milestones", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Adds a milestone.</summary>
    /// <param name="id">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/milestones", Name = "projects.milestones.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProjectMilestoneDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateMilestone(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateMilestoneCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProjectPlanningPayload.MilestoneCreationAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.milestone_saved", "Milestone saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes a milestone that is not billed yet.</summary>
    /// <param name="milestoneId">The milestone.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("milestones/{milestoneId:guid}", Name = "projects.milestones.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProjectMilestoneDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateMilestone(Guid milestoneId, [FromBody] JsonElement body, [FromServices] IValidator<UpdateMilestoneCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProjectPlanningPayload.MilestoneChangeAsync(milestoneId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.milestone_saved", "Milestone saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Marks a milestone as reached.</summary>
    /// <param name="milestoneId">The milestone.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("milestones/{milestoneId:guid}/complete", Name = "projects.milestones.complete")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProjectMilestoneDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CompleteMilestone(Guid milestoneId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CompleteMilestoneCommand(milestoneId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.milestone_completed", "Milestone completed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Builds the Gantt chart of a project: tasks and WBS, optionally against a baseline (query baseline_id).</summary>
    /// <param name="id">The project.</param>
    /// <param name="camel">The baseline to compare with.</param>
    /// <param name="snake">The same, in snake case.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/gantt", Name = "projects.gantt")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<GanttDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Gantt(Guid id, [FromQuery(Name = "baselineId")] string? camel, [FromQuery(Name = "baseline_id")] string? snake, CancellationToken cancellationToken)
    {
        // An identifier that is not a UUID matches no baseline.
        var sent = camel ?? snake;
        Guid? baselineId = null;
        if (!string.IsNullOrEmpty(sent))
        {
            baselineId = Guid.TryParse(sent, out var parsed) ? parsed : Guid.Empty;
        }

        var result = await mediator.Send(new GetGanttQuery(id, baselineId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.gantt", "Gantt chart", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Computes the critical path of the tasks of a project.</summary>
    /// <param name="id">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/critical-path", Name = "projects.critical-path")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CriticalPathDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CriticalPath(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCriticalPathQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.critical_path", "Critical path", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Freezes the planned dates as the schedule baseline.</summary>
    /// <param name="id">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/schedule/baseline", Name = "projects.schedule.baseline")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProjectDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Baseline(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new BaselineScheduleCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.schedule_baselined", "Schedule baseline frozen", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
