// <copyright file="ProjectControlController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.ProjectManagement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ProjectManagement.Baselines;
using FatturaFacile.Application.ProjectManagement.Wbs;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>WBS links, critical path, Kanban and baselines of a project, module "projects".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/projects")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProjectControlController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "projects";

    /// <summary>Links two leaf nodes of the WBS.</summary>
    /// <param name="id">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/dependencies", Name = "projects.dependencies.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WbsDependencyDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AddDependency(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AddWbsDependencyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProjectDeliveryPayload.LinkAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.dependency_added", "Dependency added", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes type and lag of a WBS link.</summary>
    /// <param name="id">The project.</param>
    /// <param name="dependencyId">The link.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}/dependencies/{dependencyId:guid}", Name = "projects.dependencies.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WbsDependencyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateDependency(Guid id, Guid dependencyId, [FromBody] JsonElement body, [FromServices] IValidator<UpdateWbsDependencyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProjectDeliveryPayload.LinkChangeAsync(id, dependencyId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.dependency_updated", "Dependency updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Removes a WBS link.</summary>
    /// <param name="id">The project.</param>
    /// <param name="dependencyId">The link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}/dependencies/{dependencyId:guid}", Name = "projects.dependencies.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RemoveDependency(Guid id, Guid dependencyId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new RemoveWbsDependencyCommand(id, dependencyId), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Renumbers the WBS and recomputes schedule and roll-up.</summary>
    /// <param name="id">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/cpm/recalculate", Name = "projects.cpm.recalculate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WbsScheduleSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Recalculate(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RecalculateScheduleCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.schedule_recalculated", "Schedule recalculated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Groups the leaf work items by status.</summary>
    /// <param name="id">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/kanban", Name = "projects.kanban")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<KanbanColumnDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Kanban(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetKanbanQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.kanban", "Kanban board", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the WBS baselines.</summary>
    /// <param name="id">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/baselines", Name = "projects.baselines.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WbsBaselineDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Baselines(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListBaselinesQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.baselines", "Baselines", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Captures a WBS baseline.</summary>
    /// <param name="id">The project.</param>
    /// <param name="body">The optional name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/baselines", Name = "projects.baselines.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WbsBaselineDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CaptureBaseline(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(ProjectDeliveryPayload.Baseline(id, body), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.baseline_captured", "Baseline captured", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Compares the current WBS with a baseline.</summary>
    /// <param name="id">The project.</param>
    /// <param name="baselineId">The baseline.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/baselines/{baselineId:guid}/variance", Name = "projects.baselines.variance")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<BaselineVarianceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Variance(Guid id, Guid baselineId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetBaselineVarianceQuery(id, baselineId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.variance", "Baseline variance", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
